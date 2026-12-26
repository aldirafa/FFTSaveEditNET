# FFT Save Editor

A desktop editor for Final Fantasy Tactics (PlayStation) saves, written in VB.NET with [Avalonia](https://avaloniaui.net).
It reads and writes memory cards through [PSXMCL](https://github.com/aldirafa/PSXMCL), an F# library, and doubles as a
test of how that library feels from VB: see [the notes](docs/fsharp-from-vb.md).

## Run

Needs the .NET 10 SDK or later.

```bash
dotnet run --project src/FFTSaveEdit
```

Add `-- path/to/card.mcd` to open a card right away. Run the tests with `dotnet test`.

## What it edits

- **Party**: name, job, zodiac, level, experience, Brave, Faith, stats, equipment, abilities, and JP, level and unlock
  flag of each job. The stats shown in the game update as you edit.
- **Inventory**: party and fur shop amounts for every item.
- **Save details**: world map location, date and play time.

It opens raw 128 KB card images (`.mcd`, `.mcr`, `.mc`) and lists every FFT save on the card.

## Your saves

Saving over a card keeps the version from before the first edit as `<card>.bak`. Bytes the editor does not know are
written back unchanged. The editor does not stop combinations the game would never allow, such as a job with equipment it
cannot wear. Try an edited card in an emulator before you rely on it.

## Sources

Item, job and stat data come from PSXMCL. Ability, skillset and location IDs were checked against the tables in
[FFTPatcher](https://github.com/Glain/FFTPatcher).
