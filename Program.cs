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
        0x72, 0x61, 0x74, 0x69, 0x4F, 0x66, 0x66, 0x73, 0x65, 0x74, 0x49, 0x5A, 0x4E, 0x4B,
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
        var decrypt = false;
        var encrypt = false;
        var overwrite = false;
        var noBackup = false;
        string? outputDir = null;

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            switch (arg)
            {
                case "--batch":
                case "-b": batch = true; break;
                case "--recursive":
                case "-r": recursive = true; break;
                case "--verbose":
                case "-v": verbose = true; break;
                case "--decrypt":
                case "-d": decrypt = true; break;
                case "--encrypt":
                case "-e": encrypt = true; break;
                case "--overwrite":
                case "-f": overwrite = true; break;
            case "--no-backup":
                noBackup = true; break;
                case "--output-dir":
                case "-o":
                    if (i + 1 < args.Length) outputDir = args[++i];
                    break;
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

        if (batch)
            return BatchProcess(inputPath, outputPath, outputDir, recursive, verbose, decrypt, encrypt, overwrite, noBackup);

        if (decrypt)
            return DecryptFile(inputPath, ResolveOutputPath(inputPath, outputPath, outputDir, overwrite, noBackup), verbose,
                overwrite, noBackup);
        if (encrypt)
            return EncryptFile(inputPath, ResolveOutputPath(inputPath, outputPath, outputDir, overwrite, noBackup), verbose,
                overwrite, noBackup);

        PrintUsage();
        return 1;
    }

    private static int BatchProcess(string inputPath, string? outputPath, string? outputDir, bool recursive,
        bool verbose, bool decrypt, bool encrypt, bool overwrite, bool noBackup)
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
                var outFile = ResolveOutputPath(file, outputPath, outputDir, overwrite, noBackup);

                int result;
                if (decrypt)
                {
                    result = DecryptFile(file, outFile, verbose, overwrite, noBackup);
                }
                else if (encrypt)
                {
                    result = EncryptFile(file, outFile, verbose, overwrite, noBackup);
                }
                else
                {
                    skipped++;
                    continue;
                }

                if (result == 0)
                {
                    success++;
                    if (verbose) Console.WriteLine($"  ✓ {Path.GetFileName(file)}");
                }
                else if (result == 2)
                {
                    skipped++;
                }
                else
                {
                    failed++;
                }
            }
            catch (Exception ex)
            {
                failed++;
                Console.Error.WriteLine($"  ✗ {Path.GetFileName(file)}: {ex.Message}");
            }

        var action = encrypt ? "encrypted" : "decrypted";
        Console.WriteLine($"\nDone: {success} {action}, {skipped} skipped, {failed} failed");
        return failed > 0 ? 1 : 0;
    }

    private static string ResolveOutputPath(string inputPath, string? outputPath, string? outputDir, bool overwrite, bool noBackup)
    {
        if (outputPath != null) return outputPath;
        if (outputDir != null)
        {
            var name = Path.GetFileName(inputPath);
            return Path.Combine(outputDir, name);
        }
        // Default: backup original, then overwrite
        if (!noBackup && !overwrite && File.Exists(inputPath + ".bak"))
        {
            // Both input and backup exist, skip
            return inputPath + ".skip";
        }
        return inputPath;
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Calypso - Echocalypse: The Scarlet Covenant Spine Texture Decryptor/Encryptor");
        Console.WriteLine("=====================================================");
        Console.WriteLine();
        Console.WriteLine("Usage:");
        Console.WriteLine("  Calypso <file.png> --decrypt [-o dir] [-f]     Decrypt UF PNG -> editable PNG");
        Console.WriteLine("  Calypso <file.png> --encrypt [-o dir] [-f]     Encrypt edited PNG -> UF PNG");
        Console.WriteLine("  Calypso <dir> --batch --decrypt [-r] [-o dir]  Batch decrypt");
        Console.WriteLine("  Calypso <dir> --batch --encrypt [-r] [-o dir]  Batch encrypt");
        Console.WriteLine();
        Console.WriteLine("Options:");
        Console.WriteLine("  -b, --batch              Batch process multiple files");
        Console.WriteLine("  -r, --recursive          Recurse into subdirectories (with --batch)");
        Console.WriteLine("  -v, --verbose            Verbose output");
        Console.WriteLine("  -d, --decrypt            Decrypt UF PNG file to PNG");
        Console.WriteLine("  -e, --encrypt            Encrypt PNG to UF PNG file");
        Console.WriteLine(
            "  -f, --overwrite          Overwrite input file (default: backup then overwrite)");
        Console.WriteLine("  --no-backup              Don't create .bak file when overwriting");
        Console.WriteLine("  -o, --output-dir <dir>   Output directory (with --batch)");
        Console.WriteLine("  -h, --help               Show this help");
    }

    // Lossless decryption: UF -> zlib -> PNG
    private static int DecryptFile(string inputPath, string outputPath, bool verbose, bool overwrite, bool noBackup)
    {
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Error: File not found: {inputPath}");
            return 1;
        }

        // Handle skip case from ResolveOutputPath (only when not overwriting)
        if (outputPath.EndsWith(".skip") && !overwrite)
        {
            Console.Error.WriteLine($"Warning: Backup exists, skipping (use --overwrite to replace): {inputPath}");
            return 2;
        }

        // Create backup before overwriting (default behavior, unless --no-backup or --overwrite)
        if (!noBackup && !overwrite && outputPath == inputPath && !File.Exists(inputPath + ".bak"))
        {
            File.Copy(inputPath, inputPath + ".bak", true);
            if (verbose) Console.WriteLine($"  Created backup: {inputPath}.bak");
        }

        try
        {
            var data = File.ReadAllBytes(inputPath);
            if (data.Length < 8 || data[0] != 0x55 || data[1] != 0x46)
            {
                Console.Error.WriteLine($"Error: Not a UF-encrypted file: {inputPath}");
                return 1;
            }

            if (verbose) Console.WriteLine($"Decrypting: {inputPath}");

            // XOR decrypt bytes 5-100
            var result = new byte[data.Length];
            Array.Copy(data, result, data.Length);
            var b = data[4];
            for (var i = 5; i < Math.Min(MaxDecryptLen, data.Length); i++)
                result[i] ^= KeyArray[(i + b) % MainKeySize];

            if (verbose)
                Console.WriteLine(
                    $"  Key: {b:X2}, zlib header bytes: {result[2]:X2} {result[3]:X2}, last 4: {data[^4]:X2} {data[^3]:X2} {data[^2]:X2} {data[^1]:X2}");

            // Try lossless format first: zlib -> PNG
            for (var missingByte = 0; missingByte < 256; missingByte++)
            {
                var zlibData = new byte[data.Length];
                zlibData[0] = 0x78;
                zlibData[1] = 0x01;
                zlibData[2] = result[2];
                zlibData[3] = result[3];
                zlibData[4] = (byte)missingByte;
                Array.Copy(result, 5, zlibData, 5, data.Length - 5);

                try
                {
                    var pngData = ZlibDecompress(zlibData);
                    if (pngData.Length >= 8 && pngData[0] == 0x89 && pngData[1] == 0x50 && pngData[2] == 0x4E &&
                        pngData[3] == 0x47)
                    {
                        var outDir = Path.GetDirectoryName(outputPath);
                        if (!string.IsNullOrEmpty(outDir) && !Directory.Exists(outDir))
                            Directory.CreateDirectory(outDir);
                        File.WriteAllBytes(outputPath, pngData);
                        Console.WriteLine(verbose
                            ? $"  -> {outputPath} ({pngData.Length} bytes) [lossless]"
                            : $"Decrypted: {inputPath} -> {outputPath}");
                        return 0;
                    }
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Failed to decrypt: {inputPath}. {ex.Message}");
                    if (verbose) Console.Error.WriteLine(ex.StackTrace);
                    return 1;
                }
            }

            // Fallback: legacy CCZ format - zlib stream at offset 16 after 16-byte CCZ header, ends with STc1 footer
            // The decrypted data has: [16-byte CCZ header][zlib compressed data][4-byte STc1 footer]
            if (data.Length > 20)
            {
                // Check for STc1 footer at the end
                var footer = new byte[4];
                Array.Copy(data, data.Length - 4, footer, 0, 4);
                if (footer[0] == 0x53 && footer[1] == 0x54 && footer[2] == 0x63 && footer[3] == 0x31) // "STc1"
                {
                    if (verbose) Console.WriteLine("  Found STc1 footer, extracting zlib at offset 16");

                    // zlib data is from offset 16 to (length - 4 - 16) = length - 20
                    var zlibStart = 16;
                    var zlibLen = data.Length - zlibStart - 4;

                    // Verify zlib header at offset 16
                    if (result[zlibStart] == 0x78 && (result[zlibStart + 1] == 0x01 || result[zlibStart + 1] == 0x9C ||
                                                      result[zlibStart + 1] == 0xDA))
                    {
                        var zlibData = new byte[zlibLen];
                        Array.Copy(result, zlibStart, zlibData, 0, zlibLen);

                        if (verbose)
                            Console.WriteLine(
                                $"  zlib header: {zlibData[0]:X2} {zlibData[1]:X2}, len: {zlibData.Length}");

                        try
                        {
                            var decompressed = ZlibDecompress(zlibData);
                            if (verbose) Console.WriteLine($"  Decompressed: {decompressed.Length} bytes");

                            // Check if decompressed data is PVR
                            if (decompressed.Length >= 8)
                                try
                                {
                                    var pngData = ConvertPvrToPng(decompressed);
                                    var outDir = Path.GetDirectoryName(outputPath);
                                    if (!string.IsNullOrEmpty(outDir) && !Directory.Exists(outDir))
                                        Directory.CreateDirectory(outDir);
                                    File.WriteAllBytes(outputPath, pngData);
                                    Console.WriteLine(verbose
                                        ? $"  -> {outputPath} ({pngData.Length} bytes) [legacy CCZ]"
                                        : $"Decrypted: {inputPath} -> {outputPath}");
                                    return 0;
                                }
                                catch (Exception ex)
                                {
                                    if (verbose) Console.WriteLine($"  PVR decode failed: {ex.Message}");
                                }
                        }
                        catch (Exception ex)
                        {
                            if (verbose) Console.WriteLine($"  zlib decompress failed: {ex.Message}");
                        }
                    }
                }
            }

            // Fallback: legacy format with brute-forced FLG byte (original approach)
            // The original zlib header bytes are preserved at result[2], result[3]
            // Byte 4 (FLG) was overwritten with key, so we brute force it
            for (var missingByte = 0; missingByte < 256; missingByte++)
            {
                var zlibData = new byte[data.Length];
                zlibData[0] = 0x78;
                zlibData[1] = 0x01;
                zlibData[2] = result[2];
                zlibData[3] = result[3];
                zlibData[4] = (byte)missingByte;
                Array.Copy(result, 5, zlibData, 5, data.Length - 5);

                if (verbose && missingByte < 4)
                    Console.WriteLine(
                        $"  Legacy try {missingByte}: zlib[{zlibData[0]:X2} {zlibData[1]:X2} {zlibData[2]:X2} {zlibData[3]:X2} {zlibData[4]:X2} {zlibData[5]:X2}]");

                try
                {
                    var decompressed = ZlibDecompress(zlibData);
                    if (verbose) Console.WriteLine($"  Decompressed: {decompressed.Length} bytes");

                    // Check if decompressed data is PNG
                    if (decompressed.Length >= 8 && decompressed[0] == 0x89 && decompressed[1] == 0x50 &&
                        decompressed[2] == 0x4E && decompressed[3] == 0x47)
                    {
                        var outDir = Path.GetDirectoryName(outputPath);
                        if (!string.IsNullOrEmpty(outDir) && !Directory.Exists(outDir))
                            Directory.CreateDirectory(outDir);
                        File.WriteAllBytes(outputPath, decompressed);
                        Console.WriteLine(verbose
                            ? $"  -> {outputPath} ({decompressed.Length} bytes) [legacy PNG]"
                            : $"Decrypted: {inputPath} -> {outputPath}");
                        return 0;
                    }

                    // Check if decompressed data is PVR (with or without CCZ wrapper)
                    // CCZ wrapper: 16 bytes header, then PVR data, then 4 bytes STc1 footer
                    if (decompressed.Length >= 20)
                    {
                        var cczSig = new byte[4];
                        Array.Copy(decompressed, decompressed.Length - 4, cczSig, 0, 4);
                        byte[] pvrData;
                        if (cczSig[0] == 0x53 && cczSig[1] == 0x54 && cczSig[2] == 0x63 && cczSig[3] == 0x31) // "STc1"
                        {
                            // CCZ format: skip 16-byte header, remove 4-byte footer
                            if (decompressed.Length < 20) continue;
                            pvrData = new byte[decompressed.Length - 20];
                            Array.Copy(decompressed, 16, pvrData, 0, pvrData.Length);
                            if (verbose) Console.WriteLine($"  Found CCZ wrapper, PVR size: {pvrData.Length}");
                        }
                        else
                        {
                            // Raw PVR data
                            pvrData = decompressed;
                            if (verbose) Console.WriteLine($"  Raw PVR data size: {pvrData.Length}");
                        }

                        try
                        {
                            var pngData = ConvertPvrToPng(pvrData);
                            var outDir = Path.GetDirectoryName(outputPath);
                            if (!string.IsNullOrEmpty(outDir) && !Directory.Exists(outDir))
                                Directory.CreateDirectory(outDir);
                            File.WriteAllBytes(outputPath, pngData);
                            Console.WriteLine(verbose
                                ? $"  -> {outputPath} ({pngData.Length} bytes) [legacy PVR]"
                                : $"Decrypted: {inputPath} -> {outputPath}");
                            return 0;
                        }
                        catch (Exception ex)
                        {
                            if (verbose) Console.WriteLine($"  PVR decode failed: {ex.Message}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Failed to decrypt: {inputPath}. {ex.Message}");
                    if (verbose) Console.Error.WriteLine(ex.StackTrace);
                    return 1;
                }
            }

            Console.Error.WriteLine("Failed to reconstruct PNG (not a UF/CCZ file)");
            return 1;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Decryption failed: {ex.Message}");
            if (verbose) Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }

    // Lossless encryption: PNG -> zlib -> UF
    private static int EncryptFile(string inputPath, string outputPath, bool verbose, bool overwrite, bool noBackup)
    {
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Error: File not found: {inputPath}");
            return 1;
        }

        // Handle skip case from ResolveOutputPath (only when not overwriting)
        if (outputPath.EndsWith(".skip") && !overwrite)
        {
            Console.Error.WriteLine($"Warning: Backup exists, skipping (use --overwrite to replace): {inputPath}");
            return 2;
        }

        // Create backup before overwriting (default behavior, unless --no-backup or --overwrite)
        if (!noBackup && !overwrite && outputPath == inputPath && !File.Exists(inputPath + ".bak"))
        {
            File.Copy(inputPath, inputPath + ".bak", true);
            if (verbose) Console.WriteLine($"  Created backup: {inputPath}.bak");
        }

        try
        {
            var pngData = File.ReadAllBytes(inputPath);
            if (pngData.Length < 8 || pngData[0] != 0x89 || pngData[1] != 0x50 || pngData[2] != 0x4E ||
                pngData[3] != 0x47)
            {
                Console.Error.WriteLine("Input is not a valid PNG file");
                return 1;
            }

            if (verbose) Console.WriteLine($"Encrypting: {inputPath} ({pngData.Length} bytes)");

            var zlibData = CompressToZlib(pngData);
            var encrypted = EncryptUf(zlibData);

            var outDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(outDir) && !Directory.Exists(outDir))
                Directory.CreateDirectory(outDir);

            File.WriteAllBytes(outputPath, encrypted);
            Console.WriteLine(verbose
                ? $"  -> {outputPath} ({encrypted.Length} bytes, key: {encrypted[4]})"
                : $"Encrypted: {inputPath} -> {outputPath}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Encryption failed: {ex.Message}");
            if (verbose) Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }

    private static byte[] CompressToZlib(byte[] data)
    {
        using var ms = new MemoryStream();
        using (var deflate = new DeflateStream(ms, CompressionMode.Compress, true))
        {
            deflate.Write(data, 0, data.Length);
        }

        var deflateData = ms.ToArray();

        var zlibData = new byte[2 + deflateData.Length + 4];
        zlibData[0] = 0x78;
        zlibData[1] = 0x01;
        Array.Copy(deflateData, 0, zlibData, 2, deflateData.Length);
        var adler = ComputeAdler32(data);
        zlibData[^4] = (byte)(adler >> 24);
        zlibData[^3] = (byte)(adler >> 16);
        zlibData[^2] = (byte)(adler >> 8);
        zlibData[^1] = (byte)adler;
        return zlibData;
    }

    private static uint ComputeAdler32(byte[] data)
    {
        uint a = 1, b = 0;
        foreach (var v in data)
        {
            a = (a + v) % 65521;
            b = (b + a) % 65521;
        }

        return (b << 16) | a;
    }

    // UF encryption: XOR bytes 5-100 with key[(i + byte[4]) % 33]
    // Preserves zlib header bytes 0,1 at result[2],3; byte 4 = key
    private static byte[] EncryptUf(byte[] data)
    {
        var result = new byte[data.Length];
        Array.Copy(data, result, data.Length);
        var b = (byte)new Random().Next(0, MainKeySize);
        result[4] = b;
        result[0] = 0x55;
        result[1] = 0x46; // "UF" signature
        for (var i = 5; i < Math.Min(MaxDecryptLen, data.Length); i++)
            result[i] ^= KeyArray[(i + b) % MainKeySize];
        return result;
    }

    // zlib (RFC 1950) decompression for .NET DeflateStream
    private static byte[] ZlibDecompress(byte[] zlibData)
    {
        var cmf = zlibData[0];
        var flg = zlibData[1];
        if (((cmf << 8) | flg) % 31 != 0 || (cmf & 0x0F) != 8 || cmf >> 4 > 7)
            return RawDeflateDecompress(zlibData);

        var dataStart = 2;
        var dataLength = zlibData.Length - 6;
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

    private static byte[] ConvertPvrToPng(byte[] pvrData)
    {
        try
        {
            // TextureCompressor doesn't support PVR flags (e.g., premultiplied alpha 0x2).
            // Clear flags at offset 4 (uint32).
            var fixedData = (byte[])pvrData.Clone();
            if (fixedData.Length >= 8) Array.Clear(fixedData, 4, 4);

            var texture = PvrCodec.Read(fixedData);
            if (texture == null) throw new Exception("Failed to read PVR texture");

            var bitmap = PvrCodec.Decode(fixedData);
            if (bitmap == null) throw new Exception("Failed to decode PVR texture");

            using var pngMs = new MemoryStream();
            PngCodec.Encode(bitmap, pngMs);
            return pngMs.ToArray();
        }
        catch (Exception ex)
        {
            throw new Exception($"PVR->PNG failed: {ex.Message}", ex);
        }
    }
}
