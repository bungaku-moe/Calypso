using System.IO.Compression;
using TextureCompressor.FileFormats.Png;
using TextureCompressor.FileFormats.Pvr;

namespace Calypso;

internal static class Program
{
    private const int MainKeySize = 0x21;
    private const int MaxDecryptLen = 0x64;

    private static readonly byte[] KeyArray =
    [
        0x13, 0x5B, 0x0C, 0x0D, 0x66, 0x16, 0x22, 0x2B, 0x11, 0x19, 0x58, 0x40, 0x24, 0x10, 0x0E, 0x42,
        0x31, 0x57, 0x38, 0x2C, 0x35, 0x1C, 0x0B, 0x05, 0x74, 0x25, 0x3A, 0x69, 0x14, 0x0F, 0x4D, 0x07, 0x1D,
        0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
        0x13, 0x5B, 0x0C, 0x0D, 0x66, 0x16, 0x22, 0x2B, 0x11, 0x19, 0x58, 0x40, 0x24, 0x10, 0x0E, 0x42,
        0x31, 0x57, 0x38, 0x2C, 0x35, 0x1C, 0x0B, 0x05, 0x74, 0x25, 0x3A, 0x69, 0x14, 0x0F, 0x4D, 0x07, 0x1D,
        0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
        0x65, 0x6E, 0x71, 0x75, 0x65, 0x75, 0x65, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
        0x2A, 0x53, 0x74, 0x32, 0x32, 0x5F, 0x4D, 0x61, 0x79, 0x62, 0x65, 0x5F, 0x67, 0x65, 0x74, 0x5F,
        0x72, 0x65, 0x73, 0x75, 0x6C, 0x74, 0x5F, 0x74, 0x79, 0x70, 0x65, 0x49, 0x4C, 0x62, 0x30, 0x45,
        0x5A, 0x4E, 0x37, 0x63, 0x6F, 0x63, 0x6F, 0x73, 0x32, 0x64, 0x39, 0x46, 0x69, 0x6C, 0x65, 0x55,
        0x74, 0x69, 0x6C, 0x73, 0x32, 0x35, 0x70, 0x65, 0x72, 0x66, 0x6F, 0x72, 0x6D, 0x4F, 0x70, 0x65,
        0x72, 0x61, 0x74, 0x69, 0x6F, 0x6E, 0x4F, 0x66, 0x66, 0x73, 0x65, 0x74, 0x49, 0x5A, 0x4E, 0x4B,
        0x53, 0x31, 0x5F, 0x32, 0x35, 0x6C, 0x69, 0x73, 0x74, 0x46, 0x69, 0x6C, 0x65, 0x73, 0x52, 0x65,
        0x63, 0x75, 0x72, 0x73, 0x69, 0x76, 0x65, 0x6C, 0x6C, 0x79, 0x41, 0x73, 0x79, 0x6E, 0x63, 0x45,
        0x52, 0x4B, 0x53, 0x73, 0x74, 0x38, 0x66, 0x75, 0x6E, 0x63, 0x74, 0x69, 0x6F, 0x6E, 0x49,
        0x46, 0x76, 0x53, 0x74, 0x36, 0x76, 0x65, 0x63, 0x74, 0x6F, 0x72, 0x49, 0x53, 0x73, 0x53, 0x61,
        0x49, 0x53, 0x73, 0x45, 0x45, 0x45, 0x45, 0x45, 0x55, 0x6C, 0x76, 0x45, 0x5F, 0x53, 0x41, 0x5F,
        0x4A, 0x45, 0x45, 0x45, 0x76, 0x4F, 0x54, 0x5F, 0x4F, 0x54, 0x30, 0x5F, 0x44, 0x70, 0x4F, 0x54,
        0x31, 0x5F, 0x45, 0x55, 0x6C, 0x52, 0x4B, 0x53, 0x42, 0x5F, 0x52, 0x4B, 0x53, 0x41, 0x5F, 0x45,
        0x5F, 0x45, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x2A,
        0x53, 0x74, 0x32, 0x32, 0x5F, 0x4D, 0x61, 0x79, 0x62, 0x65
    ];

    private static readonly byte[] PngHeader = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static readonly byte[] CczHeader = [0x43, 0x43, 0x5A, 0x21, 0x00, 0x00, 0x00, 0x00];

    private static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            PrintUsage();
            return 1;
        }

        string inputPath = null!;
        string? outputPath = null;
        var batch = false;
        var recursive = false;
        var verbose = false;
        var forcePng = false;
        var forceCcz = false;
        var decompress = false;
        var toPng = false;
        var keepIntermediate = false;

        foreach (var arg in args)
        {
            switch (arg)
            {
                case "--batch":
                case "-b": batch = true; break;
                case "--recursive":
                case "-r": recursive = true; break;
                case "--verbose":
                case "-v": verbose = true; break;
                case "--force-png": forcePng = true; break;
                case "--force-ccz": forceCcz = true; break;
                case "--decompress":
                case "-d": decompress = true; break;
                case "--to-png": toPng = true; break;
                case "--keep-intermediate": keepIntermediate = true; break;
                case "--help":
                case "-h":
                    PrintUsage();
                    return 0;
                default:
                    if (!arg.StartsWith("-"))
                    {
                        if (string.IsNullOrEmpty(inputPath)) inputPath = arg;
                        else if (outputPath == null) outputPath = arg;
                    }

                    break;
            }
        }

        if (string.IsNullOrEmpty(inputPath))
        {
            Console.Error.WriteLine("Error: No input file or directory specified");
            PrintUsage();
            return 1;
        }

        if (decompress) return DecompressCczFile(inputPath, outputPath, verbose);
        if (batch)
            return BatchProcess(inputPath, outputPath, recursive, verbose, toPng, keepIntermediate, forcePng, forceCcz);
        if (toPng) return ConvertToPngPipeline(inputPath, outputPath, verbose, keepIntermediate, forcePng, forceCcz);

        try
        {
            var outFile = outputPath ?? GetOutputPath(inputPath);
            return ProcessFile(inputPath, outFile, verbose, forcePng, forceCcz) ? 0 : 1;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            if (verbose) Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }

    private static int BatchProcess(string inputPath, string? outputPath, bool recursive, bool verbose, bool toPng,
        bool keepIntermediate, bool forcePng, bool forceCcz)
    {
        var directory = Directory.Exists(inputPath) ? inputPath : Path.GetDirectoryName(inputPath) ?? ".";
        var pattern = Directory.Exists(inputPath) ? "*.png" : Path.GetFileName(inputPath);

        var files = Directory.GetFiles(directory, pattern,
            recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly);
        Console.WriteLine($"Found {files.Length} file(s) to process...");

        int success = 0, failed = 0, skipped = 0;

        foreach (var file in files)
            try
            {
                if (toPng)
                {
                    var result = ConvertToPngPipeline(file, null, verbose, keepIntermediate, forcePng, forceCcz);
                    if (result == 0)
                    {
                        success++;
                        if (verbose) Console.WriteLine($"  ✓ {Path.GetFileName(file)} -> PNG");
                        else failed++;
                    }
                }
                else
                {
                    var outFile = outputPath ?? GetOutputPath(file);
                    if (ProcessFile(file, outFile, verbose, forcePng, forceCcz))
                    {
                        success++;
                        if (verbose) Console.WriteLine($"  ✓ {Path.GetFileName(file)} -> {Path.GetFileName(outFile)}");
                    }
                    else
                    {
                        skipped++;
                        if (verbose)
                            Console.WriteLine($"  - {Path.GetFileName(file)} (not encrypted or already processed)");
                    }
                }
            }
            catch (Exception ex)
            {
                failed++;
                Console.Error.WriteLine($"  ✗ {Path.GetFileName(file)}: {ex.Message}");
            }

        Console.WriteLine($"\nDone: {success} decrypted, {skipped} skipped, {failed} failed");
        return failed > 0 ? 1 : 0;
    }

    private static int DecompressCczFile(string inputPath, string? outputPath, bool verbose)
    {
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Error: File not found: {inputPath}");
            return 1;
        }

        var cczData = File.ReadAllBytes(inputPath);
        if (cczData.Length < 16 || cczData[0] != 0x43 || cczData[1] != 0x43 || cczData[2] != 0x5A || cczData[3] != 0x21)
        {
            Console.Error.WriteLine($"Error: Not a valid CCZ file: {inputPath}");
            return 1;
        }

        var outFile = outputPath ?? Path.ChangeExtension(inputPath, ".pvr");
        try
        {
            var pvrData = DecompressCcz(cczData);
            File.WriteAllBytes(outFile, pvrData);

            if (verbose)
            {
                Console.WriteLine($"Decompressed: {inputPath} -> {outFile}");
                Console.WriteLine($"  CCZ size: {cczData.Length} bytes, PVR size: {pvrData.Length} bytes");
                if (pvrData.Length >= 52 && BitConverter.ToUInt32(pvrData, 0) == 0x03525650)
                {
                    var width = BitConverter.ToUInt32(pvrData, 28);
                    var height = BitConverter.ToUInt32(pvrData, 24);
                    var format = BitConverter.ToUInt64(pvrData, 8);
                    Console.WriteLine($"  PVR v3: {width}x{height}, format: 0x{format:X16}");
                }
            }
            else
            {
                Console.WriteLine($"Decompressed: {inputPath} -> {outFile}");
            }

            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Decompression failed: {ex.Message}");
            if (verbose) Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }

    private static string GetOutputPath(string inputPath)
    {
        return Path.Combine(Path.GetDirectoryName(inputPath) ?? ".",
            Path.GetFileNameWithoutExtension(inputPath) + "_decrypted" + Path.GetExtension(inputPath));
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Calypso - Echocalypse: The Scarlet Covenant Spine Texture Decryptor");
        Console.WriteLine("=============================================");
        Console.WriteLine();
        Console.WriteLine("Decrypts encrypted Spine .png files and converts to editable PNG.");
        Console.WriteLine();
        Console.WriteLine("Usage:");
        Console.WriteLine("  Calypso <input.png> [output.png] [options]        Decrypt UF-encrypted PNG");
        Console.WriteLine("  Calypso <directory> --batch [-r] [-v] [options]   Batch process .png files");
        Console.WriteLine("  Calypso <file_pattern> --batch [-r] [-v] [options] Batch process matching files");
        Console.WriteLine("  Calypso <input.ccz> --decompress [output.pvr]     Decompress CCZ to PVR");
        Console.WriteLine();
        Console.WriteLine("Options:");
        Console.WriteLine("  -b, --batch              Batch process multiple files");
        Console.WriteLine("  -r, --recursive          Recurse into subdirectories (with --batch)");
        Console.WriteLine("  -v, --verbose            Verbose output");
        Console.WriteLine("  -d, --decompress         Decompress CCZ file to PVR");
        Console.WriteLine("  --to-png                 Full pipeline: Decrypt UF -> Decompress CCZ -> Convert to PNG");
        Console.WriteLine("  --keep-intermediate      Keep intermediate .decrypted.png and .pvr files");
        Console.WriteLine("  --force-png              Force PNG header output (default: auto-detect)");
        Console.WriteLine("  --force-ccz              Force CCZ header output (default: auto-detect)");
        Console.WriteLine("  -h, --help               Show this help");
        Console.WriteLine();
        Console.WriteLine("Examples:");
        Console.WriteLine("  Calypso 210005.png");
        Console.WriteLine("  Calypso knight_spine --batch -r -v");
        Console.WriteLine("  Calypso \"*.png\" --batch --force-ccz");
        Console.WriteLine("  Calypso 210005_decrypted.png --decompress");
        Console.WriteLine("  Calypso 210005.png --to-png --verbose");
    }

    private static bool ProcessFile(string inputPath, string outputPath, bool verbose, bool forcePng, bool forceCcz)
    {
        var data = File.ReadAllBytes(inputPath);
        if (data.Length < 8 || data[0] != 0x55 || data[1] != 0x46)
        {
            if (verbose) Console.WriteLine($"  No UF signature: {inputPath}");
            return false;
        }

        var decrypted = DecryptUF(data, forcePng, forceCcz);
        if (decrypted == null || decrypted.Length == 0)
        {
            if (verbose) Console.WriteLine($"  Decryption produced empty result: {inputPath}");
            return false;
        }

        File.WriteAllBytes(outputPath, decrypted);
        return true;
    }

    // UF decryption: XOR bytes 5-100 with key[(i + byte[4]) % 33], write PNG/CCZ header at start
    private static byte[]? DecryptUF(byte[] data, bool forcePng, bool forceCcz)
    {
        var size = data.Length;
        if (size < 8) return null;

        var result = new byte[size];
        Array.Copy(data, result, size);

        var b = data[4];
        var isPng = !forceCcz && (forcePng || (size >= 13 && data[size - 13] == 0x49 && data[size - 12] == 0x45));

        Array.Copy(isPng ? PngHeader : CczHeader, result, 8);

        for (var i = 5; i < Math.Min(MaxDecryptLen, size); i++)
            result[i] ^= KeyArray[(i + b) % MainKeySize];

        return result;
    }

    private static byte[] DecompressCcz(byte[] cczData)
    {
        if (cczData.Length < 16 || cczData[0] != 0x43 || cczData[1] != 0x43 || cczData[2] != 0x5A || cczData[3] != 0x21)
            throw new ArgumentException("Invalid CCZ data");

        var zlibData = new byte[cczData.Length - 16];
        Array.Copy(cczData, 16, zlibData, 0, zlibData.Length);
        return ZlibDecompress(zlibData);
    }

    // zlib (RFC 1950) -> raw deflate (RFC 1951) for .NET DeflateStream
    private static byte[] ZlibDecompress(byte[] zlibData)
    {
        if (zlibData.Length < 6) throw new ArgumentException("Data too small for zlib");

        var cmf = zlibData[0];
        var flg = zlibData[1];
        if (((cmf << 8) | flg) % 31 != 0 || (cmf & 0x0F) != 8 || cmf >> 4 > 7)
            return RawDeflateDecompress(zlibData);

        var dataStart = 2;
        var dataLength = zlibData.Length - 6; // skip 2-byte header + 4-byte Adler32
        if (dataLength <= 0) throw new ArgumentException("Invalid zlib data length");

        using var ms = new MemoryStream(zlibData, dataStart, dataLength);
        using var deflate = new DeflateStream(ms, CompressionMode.Decompress);
        using var output = new MemoryStream();
        deflate.CopyTo(output);
        return output.ToArray();
    }

    private static byte[] RawDeflateDecompress(byte[] data)
    {
        using var ms = new MemoryStream(data);
        using var deflate = new DeflateStream(ms, CompressionMode.Decompress);
        using var output = new MemoryStream();
        deflate.CopyTo(output);
        return output.ToArray();
    }

    private static int ConvertPvrToPng(byte[] pvrData, string outputPath, bool verbose)
    {
        try
        {
            if (verbose) Console.WriteLine("Converting PVR to PNG using TextureCompressor...");

            // TextureCompressor doesn't support PVR flags (e.g., premultiplied alpha 0x2).
            // Clear flags at offset 4 (uint32).
            var fixedData = (byte[])pvrData.Clone();
            if (fixedData.Length >= 8) Array.Clear(fixedData, 4, 4);

            var texture = PvrCodec.Read(fixedData);
            if (texture == null)
            {
                Console.Error.WriteLine("Failed to read PVR texture");
                return 1;
            }

            if (verbose)
            {
                var h = texture.Texture;
                Console.WriteLine($"  Texture: {h.Width}x{h.Height}, Format: {h.Format}, Mips: {h.MipLevelCount}");
            }

            var bitmap = PvrCodec.Decode(fixedData);
            if (bitmap == null)
            {
                Console.Error.WriteLine("Failed to decode PVR texture");
                return 1;
            }

            PngCodec.Encode(bitmap, outputPath);
            if (verbose) Console.WriteLine($"  Saved: {outputPath}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"PVR->PNG failed: {ex.Message}");
            if (verbose) Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }

    private static int ConvertToPngPipeline(string inputPath, string? outputPath, bool verbose, bool keepIntermediate,
        bool forcePng, bool forceCcz)
    {
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Error: File not found: {inputPath}");
            return 1;
        }

        var baseName = Path.GetFileNameWithoutExtension(inputPath);
        var dir = Path.GetDirectoryName(inputPath) ?? ".";
        var decryptedPath = Path.Combine(dir, baseName + "_decrypted.png");
        var pvrPath = Path.ChangeExtension(decryptedPath, ".pvr");
        var pngPath = outputPath ?? Path.Combine(dir, baseName + ".png");

        try
        {
            if (verbose) Console.WriteLine($"Step 1/3: Decrypting {inputPath}...");
            var data = File.ReadAllBytes(inputPath);
            if (data.Length < 8 || data[0] != 0x55 || data[1] != 0x46)
            {
                Console.Error.WriteLine($"Error: Not a UF-encrypted file: {inputPath}");
                return 1;
            }

            var decrypted = DecryptUF(data, forcePng, forceCcz);
            if (decrypted == null || decrypted.Length == 0)
            {
                Console.Error.WriteLine("Decryption failed");
                return 1;
            }

            File.WriteAllBytes(decryptedPath, decrypted);
            if (verbose) Console.WriteLine($"  -> {decryptedPath}");

            if (verbose) Console.WriteLine("Step 2/3: Decompressing CCZ to PVR...");
            var pvrData = DecompressCcz(decrypted);
            File.WriteAllBytes(pvrPath, pvrData);
            if (verbose) Console.WriteLine($"  -> {pvrPath} ({pvrData.Length} bytes)");

            if (verbose) Console.WriteLine("Step 3/3: Converting PVR to PNG...");
            var result = ConvertPvrToPng(pvrData, pngPath, verbose);
            if (result != 0) return result;

            if (!keepIntermediate)
            {
                File.Delete(decryptedPath);
                File.Delete(pvrPath);
            }

            Console.WriteLine($"Success: {inputPath} -> {pngPath} (editable PNG)");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Pipeline failed: {ex.Message}");
            if (verbose) Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }
}
