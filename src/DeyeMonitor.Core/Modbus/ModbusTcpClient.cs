using System.Buffers.Binary;
using System.Net.Sockets;

namespace DeyeMonitor.Core.Modbus;

/// <summary>
/// Minimal Modbus TCP client. Function code 3 (read holding registers) only:
/// the app cannot change inverter settings because no write code exists.
/// One request at a time; after any failure the connection is dropped and the next read opens a new one.
/// </summary>
public sealed class ModbusTcpClient(string host, int port, byte unitId, TimeSpan timeout) : IDisposable
{
    private const byte ReadHoldingRegisters = 3;

    private TcpClient? _connection;
    private ushort _transactionId;

    /// <exception cref="ModbusException">Any connection, timeout or protocol failure.</exception>
    public async Task<ushort[]> ReadHoldingRegistersAsync(ushort start, ushort count, CancellationToken cancellationToken = default)
    {
        try
        {
            _connection ??= await ConnectAsync(cancellationToken);
            return await RequestAsync(_connection.GetStream(), start, count, cancellationToken);
        }
        catch
        {
            // A late answer must never be taken for the answer to the next request.
            Dispose();
            throw;
        }
    }

    public void Dispose()
    {
        _connection?.Dispose();
        _connection = null;
    }

    private async Task<TcpClient> ConnectAsync(CancellationToken cancellationToken)
    {
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        limit.CancelAfter(timeout);
        var connection = new TcpClient { NoDelay = true };
        try
        {
            await connection.ConnectAsync(host, port, limit.Token);
            return connection;
        }
        catch (Exception e)
        {
            connection.Dispose();
            if (e is SocketException or ArgumentException || IsTimeout(e, cancellationToken))
            {
                throw new ModbusException($"Cannot connect to {host}:{port}", e);
            }

            throw;
        }
    }

    private async Task<ushort[]> RequestAsync(NetworkStream stream, ushort start, ushort count, CancellationToken cancellationToken)
    {
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        limit.CancelAfter(timeout);
        try
        {
            // Transaction, protocol (0), length, unit, function, start, count.
            var request = new byte[12];
            BinaryPrimitives.WriteUInt16BigEndian(request, ++_transactionId);
            request[5] = 6;
            request[6] = unitId;
            request[7] = ReadHoldingRegisters;
            BinaryPrimitives.WriteUInt16BigEndian(request.AsSpan(8), start);
            BinaryPrimitives.WriteUInt16BigEndian(request.AsSpan(10), count);
            await stream.WriteAsync(request, limit.Token);

            // The shortest answer, a rejection, is exactly this long; its last byte is the exception code.
            var header = new byte[9];
            await stream.ReadExactlyAsync(header, limit.Token);
            if (!header.AsSpan(0, 4).SequenceEqual(request.AsSpan(0, 4)) || header[6] != unitId)
            {
                throw UnexpectedAnswer();
            }

            if (header[7] == (ReadHoldingRegisters | 0x80))
            {
                throw new ModbusException($"The inverter rejected registers {start}-{start + count - 1} with Modbus exception {header[8]}");
            }

            if (header[7] != ReadHoldingRegisters || header[8] != count * 2)
            {
                throw UnexpectedAnswer();
            }

            var body = new byte[count * 2];
            await stream.ReadExactlyAsync(body, limit.Token);
            var values = new ushort[count];
            for (var i = 0; i < count; i++)
            {
                values[i] = BinaryPrimitives.ReadUInt16BigEndian(body.AsSpan(2 * i));
            }

            return values;
        }
        catch (IOException e)
        {
            throw new ModbusException($"The connection to {host}:{port} was lost", e);
        }
        catch (OperationCanceledException e) when (IsTimeout(e, cancellationToken))
        {
            throw new ModbusException($"{host}:{port} did not respond", e);
        }
    }

    private static bool IsTimeout(Exception e, CancellationToken cancellationToken)
        => e is OperationCanceledException && !cancellationToken.IsCancellationRequested;

    private ModbusException UnexpectedAnswer() => new($"{host}:{port} sent an unexpected answer. Is it a Modbus TCP endpoint?");
}
