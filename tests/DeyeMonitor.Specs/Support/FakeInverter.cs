using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;

namespace DeyeMonitor.Specs.Support;

/// <summary>
/// In-process Modbus TCP server that stands in for the inverter.
/// Registers that were not set read as 0.
/// </summary>
public sealed class FakeInverter : IDisposable
{
    private readonly Lock _gate = new();
    private readonly Dictionary<int, ushort> _registers = [];
    private readonly List<byte> _functionCodes = [];
    private readonly List<TcpClient> _clients = [];
    private TcpListener? _listener;
    private int _connections;

    public FakeInverter() => Start();

    public int Port { get; private set; }
    public int Connections => Volatile.Read(ref _connections);
    public bool SendByteByByte { get; set; }
    public byte? RejectWith { get; set; }
    public bool Silent { get; set; }
    public TimeSpan DelayNextAnswer { get; set; }

    /// <summary>Runs after each answered request, e.g. to change registers between requests.</summary>
    public Action? AfterRequest { get; set; }

    public IReadOnlyList<byte> FunctionCodes
    {
        get
        {
            lock (_gate)
            {
                return [.. _functionCodes];
            }
        }
    }

    public void Set(int register, int raw)
    {
        lock (_gate)
        {
            _registers[register] = checked((ushort)raw);
        }
    }

    /// <summary>Stores a signed 32-bit value as two registers.</summary>
    public void SetPair(int lowRegister, int highRegister, int value)
    {
        lock (_gate)
        {
            _registers[lowRegister] = unchecked((ushort)value);
            _registers[highRegister] = unchecked((ushort)(value >> 16));
        }
    }

    public void SetIdentity(ushort type, string serialNumber, int ratedPowerW)
    {
        Set(0, type);
        for (var i = 0; i < 5; i++)
        {
            Set(3 + i, (serialNumber[2 * i] << 8) | serialNumber[(2 * i) + 1]);
        }

        SetPair(20, 21, ratedPowerW * 10);
    }

    public void Start()
    {
        // Port 0 picks a free port; after a restart the same port is used again.
        var listener = new TcpListener(IPAddress.Loopback, Port);
        listener.Start();
        _listener = listener;
        Port = ((IPEndPoint)listener.LocalEndpoint).Port;
        _ = AcceptAsync(listener);
    }

    public void Stop()
    {
        _listener?.Stop();
        _listener = null;
        lock (_gate)
        {
            _clients.ForEach(client => client.Dispose());
            _clients.Clear();
        }
    }

    public void Dispose() => Stop();

    private async Task AcceptAsync(TcpListener listener)
    {
        try
        {
            while (true)
            {
                var client = await listener.AcceptTcpClientAsync();
                client.NoDelay = true;
                Interlocked.Increment(ref _connections);
                lock (_gate)
                {
                    _clients.Add(client);
                }

                _ = ServeAsync(client);
            }
        }
        catch (Exception e) when (e is SocketException or ObjectDisposedException or InvalidOperationException)
        {
            // Stopped.
        }
    }

    private async Task ServeAsync(TcpClient client)
    {
        try
        {
            var stream = client.GetStream();
            var header = new byte[7];
            while (true)
            {
                await stream.ReadExactlyAsync(header);
                var pdu = new byte[BinaryPrimitives.ReadUInt16BigEndian(header.AsSpan(4)) - 1];
                await stream.ReadExactlyAsync(pdu);
                lock (_gate)
                {
                    _functionCodes.Add(pdu[0]);
                }

                if (Silent)
                {
                    continue;
                }

                var answer = Answer(header, pdu);
                AfterRequest?.Invoke();

                var delay = DelayNextAnswer;
                DelayNextAnswer = TimeSpan.Zero;
                await Task.Delay(delay);
                await SendAsync(stream, answer);
            }
        }
        catch (Exception e) when (e is IOException or ObjectDisposedException or InvalidOperationException)
        {
            // Client went away or the inverter was stopped.
        }
    }

    private async Task SendAsync(NetworkStream stream, byte[] answer)
    {
        if (!SendByteByByte)
        {
            await stream.WriteAsync(answer);
            return;
        }

        foreach (var b in answer)
        {
            await stream.WriteAsync(new[] { b });
            await Task.Delay(5);
        }
    }

    private byte[] Answer(byte[] header, byte[] pdu)
    {
        var start = BinaryPrimitives.ReadUInt16BigEndian(pdu.AsSpan(1));
        var count = BinaryPrimitives.ReadUInt16BigEndian(pdu.AsSpan(3));

        byte? error = RejectWith ?? (pdu[0] != 3 ? (byte)1 : count is 0 or > 125 ? (byte)3 : null);
        byte[] body = error is { } code ? [(byte)(pdu[0] | 0x80), code] : ReadAnswer(start, count);

        var answer = new byte[7 + body.Length];
        header.AsSpan(0, 4).CopyTo(answer);
        BinaryPrimitives.WriteUInt16BigEndian(answer.AsSpan(4), (ushort)(body.Length + 1));
        answer[6] = header[6];
        body.CopyTo(answer, 7);
        return answer;
    }

    private byte[] ReadAnswer(int start, int count)
    {
        var body = new byte[2 + (2 * count)];
        body[0] = 3;
        body[1] = (byte)(2 * count);
        lock (_gate)
        {
            for (var i = 0; i < count; i++)
            {
                BinaryPrimitives.WriteUInt16BigEndian(body.AsSpan(2 + (2 * i)), _registers.GetValueOrDefault(start + i));
            }
        }

        return body;
    }
}
