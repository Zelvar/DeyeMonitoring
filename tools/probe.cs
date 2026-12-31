#:property PublishAot=false
// First-contact check: reads a few registers and prints them next to their meaning.
// Uses Modbus function 3 (read) only. No packages, independent of the app's own code.
//
//   dotnet run tools/probe.cs -- 192.168.1.50 [port=502] [unitId=1]

using System.Buffers.Binary;
using System.Globalization;
using System.Net.Sockets;

if (args.Length == 0)
{
    Console.WriteLine("Usage: dotnet run tools/probe.cs -- <ip> [port=502] [unitId=1]");
    return 2;
}

var port = args.Length > 1 ? int.Parse(args[1], CultureInfo.InvariantCulture) : 502;
var unitId = args.Length > 2 ? byte.Parse(args[2], CultureInfo.InvariantCulture) : (byte)1;
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));

try
{
    using var tcp = new TcpClient();
    await tcp.ConnectAsync(args[0], port, timeout.Token);
    var stream = tcp.GetStream();
    var raw = new Dictionary<int, ushort>();
    foreach (var (start, count) in new[] { (0, 23), (500, 59), (586, 24), (625, 70) })
    {
        await ReadAsync(stream, start, count, raw);
    }

    var type = raw[0];
    var supported = type is 0x0006 or 0x0007 or 0x0008 or 0x0600 or 0x0601;
    Console.WriteLine($"Device type     0x{type:X4}  {(supported ? "high-voltage three-phase: OK" : "NOT the expected family: do not trust the values below")}");
    Console.WriteLine($"Serial number   {string.Concat(Enumerable.Range(3, 5).Select(r => $"{Printable(raw[r] >> 8)}{Printable(raw[r] & 0xFF)}"))}");
    Console.WriteLine($"Rated power     {Pair(raw, 20, 21) / 10} W");
    Console.WriteLine($"Firmware words  {string.Join(" ", Enumerable.Range(10, 9).Select(r => $"{raw[r]:X4}"))}  (registers 10-18)");
    Console.WriteLine();
    Console.WriteLine("Compare with the inverter display right now:");
    Print("Solar 1/2/3", $"{raw[672] * 10} / {raw[673] * 10} / {raw[674] * 10} W");
    Print("Battery", $"{(short)raw[590] * 10} W (plus = discharging), {raw[588]} %, {raw[587] * 0.1m} V, {(raw[586] - 1000) * 0.1m} C");
    Print("Grid", $"{Pair(raw, 625, 690)} W (plus = importing), {raw[609] * 0.01m} Hz");
    Print("Load", $"{Pair(raw, 653, 659)} W");
    Console.WriteLine();
    Console.WriteLine("Energy today: which column matches the display? That is your EnergyScale.");
    Console.WriteLine($"  {"",-18}{"scale 1",12}{"scale 0.1",12}");
    foreach (var (name, register) in new[]
             {
                 ("Solar", 529), ("Load", 526), ("Grid import", 520), ("Grid export", 521),
                 ("Battery charge", 514), ("Battery discharge", 515),
             })
    {
        Console.WriteLine($"  {name,-18}{raw[register],8} kWh{raw[register] * 0.1m,8} kWh");
    }

    return supported ? 0 : 1;
}
catch (OperationCanceledException)
{
    Console.WriteLine("Connected or connecting, but no Modbus answer within 20 s. Is Modbus TCP enabled? Is the unit ID right?");
    return 1;
}
catch (Exception e) when (e is SocketException or IOException or InvalidDataException)
{
    Console.WriteLine($"Failed: {e.Message}");
    return 1;
}

static void Print(string name, string value) => Console.WriteLine($"  {name,-18}{value}");

static char Printable(int value) => value is >= 32 and < 127 ? (char)value : '.';

static int Pair(Dictionary<int, ushort> raw, int low, int high) => (raw[high] << 16) | raw[low];

async Task ReadAsync(NetworkStream stream, int start, int count, Dictionary<int, ushort> into)
{
    var request = new byte[12];
    BinaryPrimitives.WriteUInt16BigEndian(request, 1);
    request[5] = 6;
    request[6] = unitId;
    request[7] = 3;
    BinaryPrimitives.WriteUInt16BigEndian(request.AsSpan(8), (ushort)start);
    BinaryPrimitives.WriteUInt16BigEndian(request.AsSpan(10), (ushort)count);
    await stream.WriteAsync(request, timeout.Token);

    var header = new byte[9];
    await stream.ReadExactlyAsync(header, timeout.Token);
    if (header[2] != 0 || header[3] != 0)
    {
        throw new InvalidDataException("The answer is not Modbus TCP. Port 8899 on a Solarman stick speaks another protocol; see docs/deye-modbus.md.");
    }

    if (header[7] == 0x83)
    {
        throw new InvalidDataException($"The inverter rejected registers {start}-{start + count - 1} with Modbus exception {header[8]}.");
    }

    if (header[7] != 3 || header[8] != count * 2)
    {
        throw new InvalidDataException($"Unexpected answer for registers {start}-{start + count - 1}.");
    }

    var body = new byte[count * 2];
    await stream.ReadExactlyAsync(body, timeout.Token);
    for (var i = 0; i < count; i++)
    {
        into[start + i] = BinaryPrimitives.ReadUInt16BigEndian(body.AsSpan(2 * i));
    }
}
