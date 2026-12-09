# Calypso

> [!IMPORTANT]
> Due to the nature of ETC2 compression used by the game, the decryption result will lost a lot of data.
> You may use this tool to try recover the pixels data on the RAW game files: https://github.com/oedon81/Echocalypse-Texture-Cleaner

A C# console application for decrypting Echocalypse: The Scarlet Covenant Spine texture files and converting them to
editable PNG images and vice versa.

## Requirements

- .NET 10.0 Runtime (or SDK for building)

## Usage

### Decrypt UF PNG → Editable PNG

```bash
Calypso file.png --decrypt
# Output: file.png (editable PNG)
```

### Encrypt PNG → UF-encrypted PNG

```bash
Calypso file.png --encrypt
# Output: file.png (UF-encrypted with zlib+PNG)
```

### Overwrite Original File

```bash
# Decrypt and overwrite
Calypso file.png --decrypt --overwrite

# Encrypt and overwrite
Calypso file.png --encrypt --overwrite
```

### Custom Output Directory

```bash
# Decrypt to specific directory
Calypso dir/ --batch --decrypt --output-dir ./output

# Encrypt to specific directory
Calypso textures/ --batch --encrypt --output-dir ./encrypted
```

### Batch Processing (Entire Directory)

```bash
# Process all .png files in directory recursively
Calypso dir/ --batch --decrypt -r

# With verbose output
Calypso dir/ --batch --encrypt -r -v
```

### Command Line Options

| Option         | Short | Description                                          |
|----------------|-------|------------------------------------------------------|
| `--batch`      | `-b`  | Batch process multiple files                         |
| `--recursive`  | `-r`  | Recurse into subdirectories (with --batch)           |
| `--verbose`    | `-v`  | Verbose output                                       |
| `--decrypt`    | `-d`  | Decrypt UF/CCZ file to editable PNG                  |
| `--encrypt`    | `-e`  | Encrypt PNG to UF-encrypted PNG                      |
| `--overwrite`  | `-f`  | Force overwrite (default: backup then overwrite)     |
| `--no-backup`  |       | Don't create .bak file when overwriting              |
| `--output-dir` | `-o`  | Output directory (with --batch)                      |
| `--help`       | `-h`  | Show help message                                    |

## Additional Tools

### [VGMToolbox](https://sourceforge.net/projects/vgmtoolbox/)

- Convert unencrypted `.usm` file to playable media:  
  VGMToolbox → Misc. Tools → Stream Tools → Video Demultiplexer → Format: USM (CRI Movie 2)

### [vgmstream](https://github.com/vgmstream/vgmstream)

- Convert unencrypted `.wem` file to playable audio:
  
  ```bash
  vgmstream-cli -o output.wav input.wem
  ```

## License

This project is licensed under the **GNU General Public License v3.0** (GPL-3.0).  
Full license text: [LICENSE](LICENSE) or <https://www.gnu.org/licenses/gpl-3.0.txt>

## Credits

- **[TextureCompressor](https://github.com/YingFengTingYu/TextureCompressor)**
  by [YingFengTingYu](https://github.com/YingFengTingYu) — PVR decoding and PNG encoding (MIT License)
- **Echocalypse research** — live2dhub.com Community [topic/2984](https://live2dhub.com/t/topic/2984)
