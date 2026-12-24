using System.Buffers.Binary;

namespace Carola.BusinessLayer.Concrete;

public static class DriverLicenseImageValidator
{
    public const int MaxBytes = 5 * 1024 * 1024;
    private const long MaxPixels = 24_000_000;

    public static void Validate(byte[] data)
    {
        if (data.Length < 24 || data.Length > MaxBytes) throw Invalid();
        var dimensions = ReadPng(data) ?? ReadJpeg(data);
        if (dimensions is not { } d || d.Width < 100 || d.Height < 100 ||
            d.Width > 8000 || d.Height > 8000 || (long)d.Width * d.Height > MaxPixels)
            throw Invalid();
    }

    private static (int Width, int Height)? ReadPng(byte[] b)
    {
        ReadOnlySpan<byte> signature = stackalloc byte[] { 137, 80, 78, 71, 13, 10, 26, 10 };
        if (!b.AsSpan(0, 8).SequenceEqual(signature) ||
            BinaryPrimitives.ReadUInt32BigEndian(b.AsSpan(8, 4)) != 13 ||
            !b.AsSpan(12, 4).SequenceEqual("IHDR"u8)) return null;
        int w = BinaryPrimitives.ReadInt32BigEndian(b.AsSpan(16, 4));
        int h = BinaryPrimitives.ReadInt32BigEndian(b.AsSpan(20, 4));
        return (w, h);
    }

    private static (int Width, int Height)? ReadJpeg(byte[] b)
    {
        if (b[0] != 0xff || b[1] != 0xd8) return null;
        int p = 2;
        while (p + 3 < b.Length)
        {
            if (b[p++] != 0xff) return null;
            while (p < b.Length && b[p] == 0xff) p++;
            if (p >= b.Length) return null;
            byte marker = b[p++];
            if (marker == 0xda || marker == 0xd9) return null;
            if (marker == 0x01 || marker is >= 0xd0 and <= 0xd7) continue;
            if (p + 2 > b.Length) return null;
            int len = BinaryPrimitives.ReadUInt16BigEndian(b.AsSpan(p, 2));
            if (len < 2 || p + len > b.Length) return null;
            if (marker is 0xc0 or 0xc1 or 0xc2 or 0xc3 or 0xc5 or 0xc6 or 0xc7 or
                0xc9 or 0xca or 0xcb or 0xcd or 0xce or 0xcf)
            {
                if (len < 8) return null;
                int h = BinaryPrimitives.ReadUInt16BigEndian(b.AsSpan(p + 3, 2));
                int w = BinaryPrimitives.ReadUInt16BigEndian(b.AsSpan(p + 5, 2));
                return (w, h);
            }
            p += len;
        }
        return null;
    }

    private static InvalidOperationException Invalid() =>
        new("Upload a valid PNG or JPEG image (up to 5 MB and 24 megapixels).");
}
