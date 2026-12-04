# MD Reader

A small native Windows reader for the Markdown files in this repo: about 1.4 MB, opens in about a second.
It is a plain WPF desktop app with no browser engine inside. Web links open in the system's default browser;
online images are not downloaded (local images are shown).

## What it shows
- GitHub-style Markdown: headings, tables (with alignment), task lists, footnotes, block quotes,
  `> [!NOTE]`/`[!TIP]`/`[!WARNING]` alerts, strikethrough, `==marked==` text, local images.
- Maths: `$…$` inline and `$$…$$` display, drawn natively with WpfMath. KaTeX-only commands are rewritten to
  the nearest form it draws (`\dfrac`, `\text` in subscripts, `\mathbb{R}`, `bmatrix`/`vmatrix`/`cases`/`aligned`, `\quad`,
  `\ `, `\implies` and others). All 405 formulas in this repo render. A formula it cannot draw is shown as red TeX source;
  right-click any formula to copy its TeX.
- Highlighted code for C, shell, Python, PowerShell and JSON, with a copy link on every block.

## Using it
| Do this | How |
|---|---|
| Open a file or folder | `Ctrl+O` / `Ctrl+Shift+O`, drag it onto the window, or `MdReader.exe <path>` |
| Files, contents, search | the three sidebar tabs; `Ctrl+B` hides the sidebar |
| Find in page | `Ctrl+F`, then `Enter` / `Shift+Enter` (or `F3` / `Shift+F3`), `Esc` closes |
| Search every `.md` in the folder | `Ctrl+Shift+F`; click a result (or `Down`, then `Enter`) to jump to it |
| Back / forward | `Alt+Left` / `Alt+Right`, or the mouse side buttons |
| Zoom | `Ctrl+=`, `Ctrl+-`, `Ctrl+0`, `Ctrl` + wheel |
| Light / dark | `Ctrl+D` |
| Print or save as PDF | `Ctrl+P` (choose "Microsoft Print to PDF") |
| Edit the file | `Ctrl+E` |

Links between files work (`../SYLLABUS.md#3-course-content`), including heading anchors. The page reloads by itself when
the file changes, keeping your place, so it can sit beside an editor. Opening a file inside a Git repo shows the whole
repo in the Files tab. Window size, theme, zoom and the last file are remembered in `%APPDATA%\MdReader\settings.ini`.

## Build and install
```powershell
powershell -ExecutionPolicy Bypass -File tools\md-reader\build.ps1     # -> tools\md-reader\bin\MdReader.exe
powershell -ExecutionPolicy Bypass -File tools\md-reader\install.ps1   # Start Menu + "Open with" (current user only)
powershell -ExecutionPolicy Bypass -File tools\md-reader\uninstall.ps1 # undo install.ps1
```
The build uses the C# compiler that ships with Windows (.NET Framework 4.8), so no SDK is needed. Packages are downloaded
once from nuget.org into `packages\` and checked against pinned SHA-256 hashes. `bin\` and `packages\` are not committed.

Developer checks: `MdReader.exe --tex-check in.txt out.txt` tests one formula per line;
`MdReader.exe --snapshot file.md out.png [light|dark] [width height] [anchor] [find]` renders the window to a PNG.

## Third-party libraries
| Library | Version | Licence |
|---|---|---|
| [Markdig](https://github.com/xoofx/markdig) | 1.6.0 | BSD-2-Clause |
| [WpfMath](https://github.com/ForNeVeR/xaml-math) + XamlMath.Shared | 2.1.0 | MIT (fonts OFL-1.1) |
| System.Memory, System.Buffers, System.Numerics.Vectors, System.Runtime.CompilerServices.Unsafe | 4.6.x / 6.1.2 | MIT |

Diagrams (Mermaid) are shown as source, not drawn.
