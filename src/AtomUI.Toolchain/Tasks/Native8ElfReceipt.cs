using System.Buffers.Binary;
using System.Text;

namespace AtomUI.Build.Tasks;

/// <summary>
/// Verifies the invocation's exported data in a little-endian ELF64 executable, including stripped PIE images.
/// </summary>
internal sealed class Native8ElfReceipt
{
    private const int ProgramHeaderSize = 56;
    private const int SectionHeaderSize = 64;
    private const int SymbolSize = 24;
    private const uint Load = 1;
    private const uint Dynamic = 2;
    private const uint DynamicSymbols = 11;

    private readonly byte[] _image;
    private readonly List<(ulong Address, int Offset, int Size)> _segments = [];

    private Native8ElfReceipt(byte[] image)
    {
        _image = image;
    }

    internal static void Verify(byte[] image, Native8Platform target, string symbol)
    {
        var machine = target.Architecture == "arm64" ? 183 : 62;
        var elf = new Native8ElfReceipt(image);
        if (image.Length < 64 || !image.AsSpan().StartsWith("\u007fELF\u0002\u0001\u0001"u8))
        {
            throw new InvalidDataException("Invalid ELF header.");
        }
        if (elf.UInt16(16) is not (2 or 3) || elf.UInt16(18) != machine || elf.UInt32(20) != 1 ||
            elf.UInt16(52) != 64 || elf.UInt16(54) != ProgramHeaderSize || elf.UInt16(58) != SectionHeaderSize)
        {
            throw new InvalidDataException($"Expected a 64-bit ELF executable for {target.Architecture}.");
        }
        var dynamic = elf.ReadSegments();
        elf.VerifyExport(dynamic, Encoding.ASCII.GetBytes(symbol));
    }

    private (int Offset, int Size) ReadSegments()
    {
        var start = checked((int)UInt64(32));
        var count = UInt16(56);
        var entry = UInt64(24);
        var executableEntry = false;
        (int Offset, int Size) dynamic = default;
        Slice(start, count * ProgramHeaderSize);
        for (int i = 0; i < count; i++)
        {
            var header = start + i * ProgramHeaderSize;
            var type = UInt32(header);
            if (type is not (Load or Dynamic))
            {
                continue;
            }
            var offset = checked((int)UInt64(header + 8));
            var address = UInt64(header + 16);
            var size = checked((int)UInt64(header + 32));
            Slice(offset, size);
            if (type == Load)
            {
                if ((ulong)size > UInt64(header + 40))
                {
                    throw new InvalidDataException("Invalid ELF load segment size.");
                }
                _segments.Add((address, offset, size));
                executableEntry |= (UInt32(header + 4) & 1) != 0 && entry >= address && entry - address < (ulong)size;
            }
            else
            {
                if (dynamic.Size != 0 || size == 0 || size % 16 != 0)
                {
                    throw new InvalidDataException("Invalid ELF dynamic segment.");
                }
                dynamic = (offset, size);
            }
        }
        if (!executableEntry || dynamic.Size == 0)
        {
            throw new InvalidDataException("Missing ELF executable entry point or dynamic segment.");
        }
        return dynamic;
    }

    private void VerifyExport((int Offset, int Size) dynamic, byte[] payload)
    {
        // Match the loader's symbol and string tables. A name in a debug section or a static symbol does not prove export.
        const ulong stringTable = 5, symbolTable = 6, stringSize = 10, symbolSize = 11;
        var tags = new Dictionary<ulong, ulong>();
        for (int position = dynamic.Offset; position < dynamic.Offset + dynamic.Size; position += 16)
        {
            var tag = UInt64(position);
            if (tag == 0)
            {
                break;
            }
            if (tag is stringTable or symbolTable or stringSize or symbolSize && !tags.TryAdd(tag, UInt64(position + 8)))
            {
                throw new InvalidDataException("Duplicate ELF dynamic table entry.");
            }
        }
        if (tags.GetValueOrDefault(symbolSize) != SymbolSize || !tags.TryGetValue(symbolTable, out var symbols) ||
            !tags.TryGetValue(stringTable, out var strings) || !tags.TryGetValue(stringSize, out var length))
        {
            throw new InvalidDataException("Incomplete ELF dynamic symbol table.");
        }
        var names = MappedBytes(strings, checked((int)length));
        var count = UInt16(60);
        int start = checked((int)UInt64(40));
        Slice(start, count * SectionHeaderSize);
        var found = false;
        for (int i = 0; i < count; i++)
        {
            var section = start + i * SectionHeaderSize;
            if (UInt32(section + 4) != DynamicSymbols || UInt64(section + 16) != symbols)
            {
                continue;
            }
            var size = checked((int)UInt64(section + 32));
            if (size % SymbolSize != 0 || UInt64(section + 56) != SymbolSize)
            {
                throw new InvalidDataException("Invalid ELF symbol table size.");
            }
            var table = MappedBytes(symbols, size);
            for (int offset = 0; offset < size; offset += SymbolSize)
            {
                var item = table.Slice(offset, SymbolSize);
                var name = BinaryPrimitives.ReadUInt32LittleEndian(item);
                if (name >= names.Length || !names[(int)name..].StartsWith(payload) ||
                    names.Length - name <= payload.Length || names[(int)name + payload.Length] != 0)
                {
                    continue;
                }
                // Only a defined, global, default-visible data symbol can be the compiler's receipt.
                var index = BinaryPrimitives.ReadUInt16LittleEndian(item[6..]);
                var value = BinaryPrimitives.ReadUInt64LittleEndian(item[8..]);
                if (found || item[4] is not (0x10 or 0x11) || (item[5] & 3) != 0 || index == 0 || index >= count ||
                    !MappedBytes(value, payload.Length).SequenceEqual(payload))
                {
                    throw new InvalidDataException("Invalid or duplicate ELF compilation receipt.");
                }
                found = true;
            }
        }
        if (!found)
        {
            throw new InvalidDataException("ELF executable did not export this invocation's compilation receipt.");
        }
    }

    private ReadOnlySpan<byte> MappedBytes(ulong address, int size)
    {
        foreach (var segment in _segments)
        {
            if (address >= segment.Address && size <= segment.Size && address - segment.Address <= (ulong)(segment.Size - size))
            {
                return Slice(segment.Offset + (int)(address - segment.Address), size);
            }
        }
        throw new InvalidDataException("ELF address is outside the file-backed load segments.");
    }

    private ReadOnlySpan<byte> Slice(int offset, int size)
    {
        if (offset < 0 || size < 0 || offset > _image.Length - size)
        {
            throw new InvalidDataException("ELF data extends past the end of the file.");
        }
        return _image.AsSpan(offset, size);
    }

    private ushort UInt16(int offset) => BinaryPrimitives.ReadUInt16LittleEndian(Slice(offset, 2));
    private uint UInt32(int offset) => BinaryPrimitives.ReadUInt32LittleEndian(Slice(offset, 4));
    private ulong UInt64(int offset) => BinaryPrimitives.ReadUInt64LittleEndian(Slice(offset, 8));
}
