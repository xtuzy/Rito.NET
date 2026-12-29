using System.Buffers.Binary;
using System.Text;

namespace Rito.NET.Protocol;

/// <summary>
/// 严格的小端二进制读取器，对应 packages/rito_flutter/lib/src/protocol/binary_reader.dart。
/// </summary>
public sealed class RitoBinaryReader
{
    public const int MaxWireBytes = 256 * 1024 * 1024;
    public const int MaxStringBytes = 16 * 1024 * 1024;
    public const int MaxCollectionItems = 1_000_000;

    private readonly byte[] _bytes;
    private readonly int _start;
    private readonly int _end;
    private int _offset;

    public RitoBinaryReader(byte[] bytes, int start = 0, int? end = null)
    {
        _bytes = bytes;
        _start = start;
        _end = end ?? bytes.Length;
        _offset = start;
        if (_start < 0 || _end < _start || _end > bytes.Length)
            throw new ArgumentOutOfRangeException(nameof(start), "Invalid Rito binary reader range.");
    }

    public int Offset => _offset - _start;
    public int Remaining => _end - _offset;
    public bool IsFinished => _offset == _end;

    public RitoBinaryReader ReadRecord(string field)
    {
        var len = ReadUInt64($"{field} length");
        if (len > MaxWireBytes || len > (ulong)Remaining)
            throw new FormatException($"{field} length is invalid (offset {Offset})");
        var sub = new RitoBinaryReader(_bytes, _offset, _offset + (int)len);
        _offset += (int)len;
        return sub;
    }

    public void SkipRecord(string field)
    {
        var len = ReadUInt64($"{field} length");
        if (len > (ulong)Remaining)
            throw new FormatException($"{field} is truncated (offset {Offset})");
        _offset += (int)len;
    }

    public uint Count(string field)
    {
        var value = ReadUInt32(field);
        if (value > MaxCollectionItems)
            throw new FormatException($"{field} exceeds item limit (offset {Offset})");
        return value;
    }

    public string ReadString(string field)
    {
        var len = ReadUInt32($"{field} length");
        if (len > MaxStringBytes)
            throw new FormatException($"{field} exceeds string limit (offset {Offset})");
        return Encoding.UTF8.GetString(Take((int)len, field));
    }

    public T? ReadOption<T>(string field, Func<T> read) where T : class => ReadUInt8($"{field} tag") switch
    {
        0 => null,
        1 => read(),
        var t => throw new FormatException($"unknown {field} option tag: {t} (offset {Offset})")
    };

    public T? ReadOptionValue<T>(string field, Func<T> read) where T : struct => ReadUInt8($"{field} tag") switch
    {
        0 => null,
        1 => read(),
        var t => throw new FormatException($"unknown {field} option tag: {t} (offset {Offset})")
    };

    public byte ReadUInt8(string field) => _bytes[Advance(1, field)];
    public ushort ReadUInt16(string field) => BinaryPrimitives.ReadUInt16LittleEndian(_bytes.AsSpan(Advance(2, field), 2));
    public uint ReadUInt32(string field) => BinaryPrimitives.ReadUInt32LittleEndian(_bytes.AsSpan(Advance(4, field), 4));
    public ulong ReadUInt64(string field) => BinaryPrimitives.ReadUInt64LittleEndian(_bytes.AsSpan(Advance(8, field), 8));
    public float ReadFloat32(string field) => BinaryPrimitives.ReadSingleLittleEndian(_bytes.AsSpan(Advance(4, field), 4));

    public double ReadFloat64(string field)
    {
        var value = BinaryPrimitives.ReadDoubleLittleEndian(_bytes.AsSpan(Advance(8, field), 8));
        if (!double.IsFinite(value))
            throw new FormatException($"{field} must be finite (offset {Offset})");
        return value;
    }

    public ReadOnlySpan<byte> Take(int length, string field)
    {
        var at = Advance(length, field);
        return _bytes.AsSpan(at, length);
    }

    public void ExpectMagic(string magic, string field)
    {
        byte[] expected = Encoding.ASCII.GetBytes(magic);
        if (!Take(expected.Length, field).SequenceEqual(expected))
            throw new FormatException($"{field} magic mismatch, expected {magic}");
    }

    public void Finish(string field)
    {
        if (!IsFinished)
            throw new FormatException($"{field} contains trailing bytes (remaining {Remaining})");
    }

    private int Advance(int length, string field)
    {
        if (length < 0 || length > Remaining)
            throw new FormatException($"{field} is truncated (offset {Offset})");
        var at = _offset;
        _offset += length;
        return at;
    }
}
