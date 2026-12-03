# Calypso

A C# console application for decrypting Echocalypse: The Scarlet Covenant Spine texture files and converting them to editable PNG images and vice versa.

## Requirements

- .NET 10.0 Runtime (or SDK for building)

## Usage

### Encrypted PNG → Editable PNG
```bash
Calypso 210005.png --to-png
# Output: 210005.png (editable PNG)
```

### Single File Decryption (UF → CCZ/PNG)
```bash
Calypso 210005.png
# Output: 210005_decrypted.png (CCZ or PNG depending on content)
```

### CCZ Decompression (CCZ → PVR)
```bash
Calypso 210005_decrypted.png --decompress
# Output: 210005_decrypted.pvr
```

### Batch Processing (Entire Directory)
```bash
# Process all .png files in directory recursively
Calypso knight_spine --batch -r --to-png

# With verbose output
Calypso knight_spine --batch -r -v --to-png

# Keep intermediate files (.decrypted.png and .pvr)
Calypso knight_spine --batch -r --to-png --keep-intermediate
```

### Command Line Options

| Option                | Short | Description                                         |
|-----------------------|-------|-----------------------------------------------------|
| `--batch`             | `-b`  | Batch process multiple files                        |
| `--recursive`         | `-r`  | Recurse into subdirectories (with --batch)          |
| `--verbose`           | `-v`  | Verbose output                                      |
| `--decompress`        | `-d`  | Decompress CCZ file to PVR                          |
| `--to-png`            |       | Decrypt UF → Decompress CCZ → Convert to PNG        |
| `--keep-intermediate` |       | Keep intermediate `.decrypted.png` and `.pvr` files |
| `--force-png`         |       | Force PNG header output during decryption           |
| `--force-ccz`         |       | Force CCZ header output during decryption           |
| `--help`              | `-h`  | Show help message                                   |

## Output

- **Decrypted files**: Saved with `_decrypted` suffix (e.g., `texture_decrypted.png`)
- **PVR files**: Saved with `.pvr` extension (when using `--decompress` or `--keep-intermediate`)
- **Final PNG**: Standard RGBA PNG, fully editable in any image editor

## License

This project is licensed under the **GNU General Public License v3.0** (GPL-3.0).  
Full license text: [LICENSE](LICENSE) or <https://www.gnu.org/licenses/gpl-3.0.txt>

## Credits

- **[TextureCompressor](https://github.com/YingFengTingYu/TextureCompressor)** by [YingFengTingYu](https://github.com/YingFengTingYu) — PVR decoding and PNG encoding (MIT License)
- **live2dhub.com Community** — Discussion and analysis at [topic/2984](https://live2dhub.com/t/topic/2984)
