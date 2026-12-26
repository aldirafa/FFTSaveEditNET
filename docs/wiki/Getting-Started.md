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

## Build an app

`build.sh` makes apps that include .NET, so nothing has to be installed to use them:

```bash
./build.sh
```

The packages appear in `artifacts/`. To build only some, name them:

```bash
./build.sh osx-arm64
```

| Name | For |
| --- | --- |
| `osx-arm64` | Mac with Apple Silicon |
| `osx-x64` | Mac with an Intel processor |
| `win-x64` | Windows |
| `linux-x64` | Linux |

The Mac apps can only be built on a Mac. They are not signed with an Apple developer account, so macOS warns when someone
opens a downloaded copy. An app you built yourself opens normally.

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
