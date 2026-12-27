<p align="center">
  <img src="assets/readme/hero.svg" width="100%" alt="FFT Save Editor: edit your Final Fantasy Tactics party inside your PlayStation memory card.">
</p>

<p align="center">
  <a href="https://github.com/aldirafa/FFTSaveEditNET/actions/workflows/ci.yml"><img src="https://github.com/aldirafa/FFTSaveEditNET/actions/workflows/ci.yml/badge.svg" alt="CI status"></a>
  <a href="https://github.com/aldirafa/FFTSaveEditNET/wiki"><img src="https://img.shields.io/badge/docs-wiki-3E67AA" alt="Wiki"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-GPL--3.0-9A352A" alt="License: GPL-3.0"></a>
  <a href="https://ko-fi.com/Y0F020WAJC"><img src="https://img.shields.io/badge/Ko--fi-support-ff5e5b?logo=ko-fi&logoColor=white" alt="Support on Ko-fi"></a>
</p>

A desktop editor for Final Fantasy Tactics saves (PlayStation, 1997). Open a memory card image, change your party, and see
the stats the game will show while you edit.

<p align="center">
  <img src="assets/readme/party.png" width="100%" alt="The Party tab: a roster on the left; name, job, level, stats, equipment and abilities of Ramza on the right.">
</p>

## Get it

Download the package for your computer from the [latest release](https://github.com/aldirafa/FFTSaveEditNET/releases/latest) and unpack it. Nothing else has to be
installed.

| Package ends in | For |
| --- | --- |
| `osx-arm64.zip` | Mac with Apple Silicon (M1 or later) |
| `osx-x64.zip` | Mac with an Intel processor |
| `win-x64.zip` | Windows |
| `linux-x64.tar.gz` | Linux |

The apps are not signed with a paid developer account, so macOS and Windows warn the first time. The wiki shows
[how to open it anyway](https://github.com/aldirafa/FFTSaveEditNET/wiki/Getting-Started#download-the-app).

### Run it from the source

With the [.NET 10 SDK](https://dotnet.microsoft.com/download) or later:

```bash
git clone https://github.com/aldirafa/FFTSaveEditNET.git
```

```bash
cd FFTSaveEditNET
```

```bash
dotnet run --project src/FFTSaveEdit
```

`./build.sh` makes the same packages as the release in `artifacts/`; [more about it](https://github.com/aldirafa/FFTSaveEditNET/wiki/Getting-Started#build-an-app).

No card at hand? Open `tests/FFTSaveEdit.Tests/Data/sample.mcd`.

## What you can change

- **Party:** name, job, zodiac, level, experience, Brave, Faith, stats, equipment and abilities, plus JP, level and
  unlock flag of every job.
- **Inventory:** how many of each item the party owns and the fur shop holds.
- **Save details:** war funds (gil), world map location, date and play time.

<details>
<summary><b>See the Inventory tab</b></summary>
<br>
<img src="assets/readme/inventory.png" width="100%" alt="The Inventory tab: a searchable list of items with party and fur shop amounts.">
</details>

## Your save is safe

- Every save over a card first keeps the version it replaces next to it, as `<card>.<date>-<time>.bak`.
- Bytes the editor does not know are written back exactly as they were.
- The game refuses a save whose parity bits are wrong. They are updated with every edit.
- A save with edited gil, date, location, Brave and Faith loads in the game. Other edits have not been tried there, and the
  editor allows combinations the game never would, such as equipment a job cannot wear. Try yours in an emulator first.

It opens raw 128 KB card images (`.mcd`, `.mcr`, `.mc`) and lists every FFT save on the card. More in the
[wiki](https://github.com/aldirafa/FFTSaveEditNET/wiki).

## VB.NET on top of F#

The app is written in VB.NET with [Avalonia](https://avaloniaui.net). All save handling comes from
[PSXMCL](https://github.com/aldirafa/PSXMCL), an F# library, and this project started as a test of how that feels from VB.
Short answer: comfortable. The long answer is in [the notes](docs/fsharp-from-vb.md).

Run the tests with `dotnet test`.

## License and credits

[GPL-3.0](LICENSE). Item, job and stat data come from PSXMCL. Ability, skillset and location names were checked against the
tables in [FFTPatcher](https://github.com/Glain/FFTPatcher), also GPL-3.0.

Final Fantasy Tactics is a trademark of Square Enix. This is a fan project without any connection to Square Enix, and it
does not include the game.
