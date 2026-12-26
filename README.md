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

## Run it

There is no ready-made download yet. With the [.NET 10 SDK](https://dotnet.microsoft.com/download) or later:

```bash
git clone https://github.com/aldirafa/FFTSaveEditNET.git
```

```bash
cd FFTSaveEditNET
```

```bash
dotnet run --project src/FFTSaveEdit
```

To get an app you can keep and start with a double-click, run `./build.sh`. It makes packages for macOS, Windows and Linux
in `artifacts/`; [more about it](https://github.com/aldirafa/FFTSaveEditNET/wiki/Getting-Started#build-an-app).

No card at hand? Open `tests/FFTSaveEdit.Tests/Data/sample.mcd`.

## What you can change

- **Party:** name, job, zodiac, level, experience, Brave, Faith, stats, equipment and abilities, plus JP, level and
  unlock flag of every job.
- **Inventory:** how many of each item the party owns and the fur shop holds.
- **Save details:** world map location, date and play time.

War funds (gil) cannot be edited yet: where the save stores them is still being worked out.

<details>
<summary><b>See the Inventory tab</b></summary>
<br>
<img src="assets/readme/inventory.png" width="100%" alt="The Inventory tab: a searchable list of items with party and fur shop amounts.">
</details>

## Your save is safe

- Saving over a card first keeps the original next to it as `<card>.bak`.
- Bytes the editor does not know are written back exactly as they were.
- The editor allows combinations the game never would, such as equipment a job cannot wear. Edited cards have not been
  tested in the game yet, so try yours in an emulator first.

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
