# Getting started

## Run the editor

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) or later. In the repository folder:

```bash
dotnet run --project src/FFTSaveEdit
```

To open a card right away, add its path:

```bash
dotnet run --project src/FFTSaveEdit -- path/to/card.mcd
```

## Open a card

Choose **Open…** (Ctrl+O, or ⌘O on a Mac) and pick a card image. It must be a raw image of exactly 128 KB (131 072 bytes),
usually `.mcd`, `.mcr` or `.mc`. Images with an extra header are refused.

A card can hold more than one FFT save. Pick one from the list at the top right. Edits to all of them are kept until you
save.

## Save

- **Save** (Ctrl+S or ⌘S) writes to the same file and keeps a backup, see [Backups and safety](Backups-and-Safety).
- **Save as…** writes to another file.

## If a card does not open

| Message | Meaning |
| --- | --- |
| Invalid memory card size | The file is not a raw 128 KB image. |
| Has no Final Fantasy Tactics save | The card is fine, but no save on it has `FFT` in its internal name. |
