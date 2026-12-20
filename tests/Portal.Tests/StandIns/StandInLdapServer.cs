using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Portal.Tests.StandIns;

/// <summary>
/// One entry of the CON-017 stand-in directory: a DN and the attribute values AD holds for
/// it. An attribute the entry does not carry is absent from the wire — no value, no default
/// (R001).
/// </summary>
public sealed record StandInLdapEntry(string Dn, IReadOnlyDictionary<string, string[]> Attributes)
{
    public static StandInLdapEntry User(string account, params (string Attribute, string? Value)[] attributes)
    {
        var map = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
        foreach (var (attribute, value) in attributes)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                map[attribute] = new[] { value! };
            }
        }

        return new StandInLdapEntry($"cn={account},dc=cubacorp,dc=example", map);
    }
}

/// <summary>
/// CON-017 stand-in directory: a minimal LDAP v3 server the team controls, listening on a
/// loopback TCP port. CLS-026 LdapDirectoryGateway binds to it over the wire — the stand-in
/// is a service the gateway connects to, never an object implementing the gateway's interface
/// (R001, Implementation Model#F3). It decodes the SearchRequest filter and records it so a
/// test can assert the criteria reached the directory over the wire; it returns every entry
/// of its fixture, because evaluating the filter is the real directory's job.
/// </summary>
public sealed class StandInLdapServer : IDisposable
{
    private readonly TcpListener _listener;
    private readonly CancellationTokenSource _cts = new();
    private readonly Task _acceptLoop;
    private readonly IReadOnlyList<StandInLdapEntry> _entries;
    private readonly object _gate = new();

    public StandInLdapServer(IEnumerable<StandInLdapEntry> entries)
    {
        _entries = entries.ToList();
        _listener = new TcpListener(IPAddress.Loopback, 0);
        _listener.Start();
        Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
        _acceptLoop = Task.Run(() => AcceptLoopAsync(_cts.Token));
    }

    public string Host => "127.0.0.1";

    public int Port { get; }

    public int BindCount { get; private set; }

    public int SearchCount { get; private set; }

    public string? LastBindAccount { get; private set; }

    public string? LastBindPassword { get; private set; }

    public string LastBaseDn { get; private set; } = string.Empty;

    public string LastFilter { get; private set; } = string.Empty;

    public IReadOnlyList<string> LastAttributes { get; private set; } = Array.Empty<string>();

    private async Task AcceptLoopAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            TcpClient client;
            try
            {
                client = await _listener.AcceptTcpClientAsync(ct).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (ObjectDisposedException)
            {
                return;
            }
            catch (SocketException)
            {
                return;
            }

            _ = Task.Run(() => ServeAsync(client, ct), ct);
        }
    }

    private async Task ServeAsync(TcpClient client, CancellationToken ct)
    {
        using (client)
        {
            var stream = client.GetStream();
            try
            {
                while (!ct.IsCancellationRequested)
                {
                    var message = await Ber.ReadMessageAsync(stream, ct).ConfigureAwait(false);
                    if (message is null)
                    {
                        return;
                    }

                    if (!await HandleAsync(message, stream, ct).ConfigureAwait(false))
                    {
                        return;
                    }
                }
            }
            catch (IOException)
            {
                // The gateway closed the connection.
            }
            catch (SocketException)
            {
            }
            catch (OperationCanceledException)
            {
            }
        }
    }

    private async Task<bool> HandleAsync(byte[] message, NetworkStream stream, CancellationToken ct)
    {
        var idTlv = Ber.ReadTlv(message, 0);
        var messageId = Ber.ReadInt(idTlv.Value);
        var op = Ber.ReadTlv(message, idTlv.TotalLength);

        switch (op.Tag)
        {
            case 0x60:
                HandleBind(op.Value);
                await Ber.WriteMessageAsync(stream, messageId, Ber.Encode(0x61,
                    Ber.Concat(Ber.Enumerated(0), Ber.OctetString(string.Empty), Ber.OctetString(string.Empty))), ct).ConfigureAwait(false);
                return true;

            case 0x63:
                await HandleSearchAsync(op.Value, messageId, stream, ct).ConfigureAwait(false);
                return true;

            case 0x42:
                return false;

            default:
                return false;
        }
    }

    private void HandleBind(byte[] content)
    {
        var offset = 0;
        var version = Ber.ReadTlv(content, offset);
        offset += version.TotalLength;
        var name = Ber.ReadTlv(content, offset);
        offset += name.TotalLength;
        var auth = Ber.ReadTlv(content, offset);

        lock (_gate)
        {
            BindCount++;
            LastBindAccount = Encoding.UTF8.GetString(name.Value);
            LastBindPassword = auth.Tag == 0x80 ? Encoding.UTF8.GetString(auth.Value) : null;
        }
    }

    private async Task HandleSearchAsync(byte[] content, int messageId, NetworkStream stream, CancellationToken ct)
    {
        var offset = 0;
        var baseObject = Ber.ReadTlv(content, offset);
        offset += baseObject.TotalLength;
        var scope = Ber.ReadTlv(content, offset);
        offset += scope.TotalLength;
        var deref = Ber.ReadTlv(content, offset);
        offset += deref.TotalLength;
        var sizeLimit = Ber.ReadTlv(content, offset);
        offset += sizeLimit.TotalLength;
        var timeLimit = Ber.ReadTlv(content, offset);
        offset += timeLimit.TotalLength;
        var typesOnly = Ber.ReadTlv(content, offset);
        offset += typesOnly.TotalLength;
        var filter = Ber.DecodeFilter(content, ref offset);

        var attributes = new List<string>();
        if (offset < content.Length)
        {
            var attributeList = Ber.ReadTlv(content, offset);
            var p = 0;
            while (p < attributeList.Value.Length)
            {
                var attribute = Ber.ReadTlv(attributeList.Value, p);
                p += attribute.TotalLength;
                attributes.Add(Encoding.UTF8.GetString(attribute.Value));
            }
        }

        lock (_gate)
        {
            SearchCount++;
            LastBaseDn = Encoding.UTF8.GetString(baseObject.Value);
            LastFilter = filter;
            LastAttributes = attributes;
        }

        foreach (var entry in _entries)
        {
            var partials = new List<byte[]>();
            foreach (var pair in entry.Attributes)
            {
                if (attributes.Count > 0 && !attributes.Contains(pair.Key, StringComparer.OrdinalIgnoreCase))
                {
                    continue;
                }

                var values = pair.Value.Select(Ber.OctetString).ToArray();
                partials.Add(Ber.Encode(0x30, Ber.Concat(Ber.OctetString(pair.Key), Ber.Encode(0x31, Ber.Concat(values)))));
            }

            var body = Ber.Concat(Ber.OctetString(entry.Dn), Ber.Encode(0x30, Ber.Concat(partials.ToArray())));
            await Ber.WriteMessageAsync(stream, messageId, Ber.Encode(0x64, body), ct).ConfigureAwait(false);
        }

        await Ber.WriteMessageAsync(stream, messageId, Ber.Encode(0x65,
            Ber.Concat(Ber.Enumerated(0), Ber.OctetString(string.Empty), Ber.OctetString(string.Empty))), ct).ConfigureAwait(false);
    }

    public void Dispose()
    {
        _cts.Cancel();
        _listener.Stop();
        _cts.Dispose();
    }
}

/// <summary>The LDAP messages of the stand-in: BER tags, lengths and the filter decoder.</summary>
internal static class Ber
{
    public readonly struct Tlv
    {
        public byte Tag { get; init; }

        public byte[] Value { get; init; }

        public int TotalLength { get; init; }
    }

    public static byte[] Concat(params byte[][] parts)
    {
        var length = parts.Sum(part => part.Length);
        var result = new byte[length];
        var offset = 0;
        foreach (var part in parts)
        {
            Array.Copy(part, 0, result, offset, part.Length);
            offset += part.Length;
        }

        return result;
    }

    public static byte[] Encode(int tag, byte[] content)
    {
        var length = EncodeLength(content.Length);
        var result = new byte[1 + length.Length + content.Length];
        result[0] = (byte)tag;
        Array.Copy(length, 0, result, 1, length.Length);
        Array.Copy(content, 0, result, 1 + length.Length, content.Length);
        return result;
    }

    public static byte[] OctetString(string value) => Encode(0x04, Encoding.UTF8.GetBytes(value));

    public static byte[] Enumerated(byte value) => Encode(0x0A, new[] { value });

    public static byte[] Integer(int value)
    {
        if (value is >= 0 and < 0x80)
        {
            return Encode(0x02, new[] { (byte)value });
        }

        var bytes = new List<byte>();
        var remaining = value;
        while (remaining > 0)
        {
            bytes.Insert(0, (byte)(remaining & 0xFF));
            remaining >>= 8;
        }

        if ((bytes[0] & 0x80) != 0)
        {
            bytes.Insert(0, 0);
        }

        return Encode(0x02, bytes.ToArray());
    }

    private static byte[] EncodeLength(int length)
    {
        if (length < 0x80)
        {
            return new[] { (byte)length };
        }

        var bytes = new List<byte>();
        var remaining = length;
        while (remaining > 0)
        {
            bytes.Insert(0, (byte)(remaining & 0xFF));
            remaining >>= 8;
        }

        bytes.Insert(0, (byte)(0x80 | bytes.Count));
        return bytes.ToArray();
    }

    public static Tlv ReadTlv(byte[] buffer, int offset)
    {
        var tag = buffer[offset];
        var length = buffer[offset + 1];
        var headerLength = 2;
        if ((length & 0x80) != 0)
        {
            var count = length & 0x7F;
            length = 0;
            for (var i = 0; i < count; i++)
            {
                length = (length << 8) | buffer[offset + 2 + i];
            }

            headerLength = 2 + count;
        }

        var value = new byte[length];
        Array.Copy(buffer, offset + headerLength, value, 0, length);
        return new Tlv { Tag = tag, Value = value, TotalLength = headerLength + length };
    }

    public static int ReadInt(byte[] value)
    {
        var result = 0;
        foreach (var b in value)
        {
            result = (result << 8) | b;
        }

        return result;
    }

    /// <summary>Turn a parsed LDAP filter back into its RFC 4515 string, as it arrived over the wire.</summary>
    public static string DecodeFilter(byte[] buffer, ref int offset)
    {
        var tlv = ReadTlv(buffer, offset);
        offset += tlv.TotalLength;

        switch (tlv.Tag)
        {
            case 0xA0:
            case 0xA1:
            {
                var parts = new StringBuilder();
                var inner = 0;
                while (inner < tlv.Value.Length)
                {
                    parts.Append(DecodeFilter(tlv.Value, ref inner));
                }

                return "(" + (tlv.Tag == 0xA0 ? "&" : "|") + parts + ")";
            }

            case 0xA2:
            {
                var inner = 0;
                return "(!" + DecodeFilter(tlv.Value, ref inner) + ")";
            }

            case 0xA3:
            {
                var inner = 0;
                var attribute = ReadTlv(tlv.Value, inner);
                inner += attribute.TotalLength;
                var assertion = ReadTlv(tlv.Value, inner);
                return "(" + Text(attribute.Value) + "=" + Text(assertion.Value) + ")";
            }

            case 0x87:
                return "(" + Text(tlv.Value) + "=*)";

            case 0xA4:
            {
                var inner = 0;
                var attribute = ReadTlv(tlv.Value, inner);
                inner += attribute.TotalLength;
                var substrings = ReadTlv(tlv.Value, inner);

                string? initial = null;
                string? final = null;
                var anys = new List<string>();
                var s = 0;
                while (s < substrings.Value.Length)
                {
                    var part = ReadTlv(substrings.Value, s);
                    s += part.TotalLength;
                    if (part.Tag == 0x80)
                    {
                        initial = Text(part.Value);
                    }
                    else if (part.Tag == 0x81)
                    {
                        anys.Add(Text(part.Value));
                    }
                    else if (part.Tag == 0x82)
                    {
                        final = Text(part.Value);
                    }
                }

                var text = new StringBuilder("(").Append(Text(attribute.Value)).Append('=');
                if (initial is null)
                {
                    text.Append('*');
                }
                else
                {
                    text.Append(initial);
                    if (anys.Count > 0 || final is not null)
                    {
                        text.Append('*');
                    }
                }

                foreach (var any in anys)
                {
                    text.Append(any).Append('*');
                }

                if (final is not null)
                {
                    text.Append(final);
                }
                else if (anys.Count == 0 && initial is not null)
                {
                    text.Append('*');
                }

                return text.Append(')').ToString();
            }

            default:
                return "(?" + tlv.Tag.ToString("x2") + ")";
        }
    }

    public static async Task<byte[]?> ReadMessageAsync(NetworkStream stream, CancellationToken ct)
    {
        var header = new byte[2];
        if (!await ReadExactAsync(stream, header, ct).ConfigureAwait(false) || header[0] != 0x30)
        {
            return null;
        }

        var length = (int)header[1];
        if ((length & 0x80) != 0)
        {
            var count = length & 0x7F;
            var lengthBytes = new byte[count];
            if (!await ReadExactAsync(stream, lengthBytes, ct).ConfigureAwait(false))
            {
                return null;
            }

            length = 0;
            for (var i = 0; i < count; i++)
            {
                length = (length << 8) | lengthBytes[i];
            }
        }

        var content = new byte[length];
        return await ReadExactAsync(stream, content, ct).ConfigureAwait(false) ? content : null;
    }

    public static async Task WriteMessageAsync(NetworkStream stream, int messageId, byte[] protocolOp, CancellationToken ct)
    {
        var message = Encode(0x30, Concat(Integer(messageId), protocolOp));
        await stream.WriteAsync(message, ct).ConfigureAwait(false);
        await stream.FlushAsync(ct).ConfigureAwait(false);
    }

    private static async Task<bool> ReadExactAsync(NetworkStream stream, byte[] buffer, CancellationToken ct)
    {
        var read = 0;
        while (read < buffer.Length)
        {
            var n = await stream.ReadAsync(buffer.AsMemory(read, buffer.Length - read), ct).ConfigureAwait(false);
            if (n == 0)
            {
                return false;
            }

            read += n;
        }

        return true;
    }

    private static string Text(byte[] value) => Encoding.UTF8.GetString(value);
}
