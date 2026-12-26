using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text;

namespace AtomUI.Build.Tasks;

/// <summary>
/// Resolves the compiler's data export in a linked Windows executable. A forwarded export cannot prove that
/// the linker consumed the object from this invocation.
/// </summary>
internal static class Native8PeReceipt
{
    internal static void Verify(byte[] image, Native8Platform target, string symbol)
    {
        using var stream = new MemoryStream(image, writable: false);
        using var pe = new PEReader(stream);
        var headers = pe.PEHeaders;
        var machine = target.Architecture == "arm64" ? Machine.Arm64 : Machine.Amd64;
        if (headers.CoffHeader.Machine != machine || headers.IsDll || !headers.IsExe ||
            headers.PEHeader is not { Magic: PEMagic.PE32Plus } header || header.AddressOfEntryPoint == 0)
        {
            throw new InvalidDataException($"Expected a Windows executable for {target.Architecture}.");
        }

        var directory = header.ExportTableDirectory;
        if (directory.Size < 40)
        {
            throw new InvalidDataException("Missing PE export directory.");
        }
        var exports = Read(pe, directory.RelativeVirtualAddress, 40);
        exports.Offset = 20;
        var functionCount = exports.ReadInt32();
        var nameCount = exports.ReadInt32();
        var functions = Read(pe, exports.ReadInt32(), checked(functionCount * 4));
        var names = Read(pe, exports.ReadInt32(), checked(nameCount * 4));
        var ordinals = Read(pe, exports.ReadInt32(), checked(nameCount * 2));
        var payload = Encoding.ASCII.GetBytes(symbol);
        var found = false;
        for (int i = 0; i < nameCount; i++)
        {
            var name = Read(pe, names.ReadInt32(), 1);
            var ordinal = ordinals.ReadUInt16();
            if (name.Length <= payload.Length || !name.ReadBytes(payload.Length).AsSpan().SequenceEqual(payload) || name.ReadByte() != 0)
            {
                continue;
            }
            if (found || ordinal >= functionCount)
            {
                throw new InvalidDataException("Invalid or duplicate PE compilation receipt.");
            }
            functions.Offset = ordinal * 4;
            var address = functions.ReadInt32();
            if (address >= directory.RelativeVirtualAddress && address - directory.RelativeVirtualAddress < directory.Size)
            {
                throw new InvalidDataException("The PE compilation receipt is a forwarded export.");
            }
            var data = Read(pe, address, payload.Length);
            if (!data.ReadBytes(payload.Length).AsSpan().SequenceEqual(payload))
            {
                throw new InvalidDataException("The PE export does not contain the compilation receipt.");
            }
            found = true;
        }
        if (!found)
        {
            throw new InvalidDataException("PE executable did not export this invocation's compilation receipt.");
        }
    }

    private static BlobReader Read(PEReader pe, int address, int size)
    {
        if (address <= 0 || size <= 0)
        {
            throw new InvalidDataException("Invalid PE export address or size.");
        }
        var data = pe.GetSectionData(address);
        if (data.Length < size)
        {
            throw new InvalidDataException("PE export extends past its section.");
        }
        return data.GetReader();
    }
}
