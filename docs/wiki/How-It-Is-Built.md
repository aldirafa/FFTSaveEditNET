# How it is built

VB.NET, [Avalonia](https://avaloniaui.net) for the interface, and [PSXMCL](https://github.com/aldirafa/PSXMCL) (F#) to
read and write the card.

| Folder | Contents |
| --- | --- |
| `src/FFTSaveEdit/GameData` | Lists for the drop-downs, and name encoding |
| `src/FFTSaveEdit/ViewModels` | Editing rules and saving |
| `src/FFTSaveEdit/Views` | Windows and styles |
| `src/FFTSaveEdit/Assets` | The app icon |
| `tests/FFTSaveEdit.Tests` | Tests, with a sample card |

## How an edit travels

1. PSXMCL turns the card into immutable F# records.
2. A setter in `UnitViewModel` makes an edited copy with a `With...` helper and hands it to `SaveSlotViewModel`.
3. `SaveSlotViewModel` keeps the original and the current record. The save counts as edited when the two differ.
4. `MainViewModel.Save` puts every edited save into the card and writes the file.

## Icon and version

The icon is drawn in `src/FFTSaveEdit/Assets/app.svg`. After changing it, run `./icon.sh` on a Mac to make the other
formats again. The version number is in `src/FFTSaveEdit/FFTSaveEdit.vbproj`; `build.sh` puts it in the package names.

## Making a release

1. Raise `<Version>` in `src/FFTSaveEdit/FFTSaveEdit.vbproj` and merge that to `main`.
2. On GitHub, open [Releases](https://github.com/aldirafa/FFTSaveEditNET/releases) and choose **Draft a new release**. Create the tag `v` + that version, for example
   `v0.1.0`, on `main`. Write the notes and publish.
3. `release.yml` builds the packages, starts them on macOS, Windows and Linux, and adds them to the release.

The workflow stops when the tag and the version differ. Pull requests that change `build.sh` or `release.yml` run the same
build without publishing anything.

## Tests

```bash
dotnet test
```

The window tests run the real interface without a screen. One of them visits every unit and tab and checks that looking
changes nothing. To keep pictures of the tabs, set `FFT_SCREENSHOTS` to an existing folder.

How the F# library feels from VB is described in
[the notes](https://github.com/aldirafa/FFTSaveEditNET/blob/main/docs/fsharp-from-vb.md).
