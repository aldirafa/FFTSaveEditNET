# Using PSXMCL (F#) from VB.NET

Notes from building this editor against PSXMCL 0.3.2 (now 0.5.0), with `Option Strict On`.

**Verdict: comfortable.** The whole app uses the public API directly; no wrapper or C#/F# shim was needed.

## What works well

- **Modules import like namespaces.** After `Imports PSXMCL.FinalFantasyTactics`, calls read as plain functions:
  `WithUnitLevel(99, unit)`. The PascalCase `CompiledName`s make them look native.
- **`With...` helpers** replace F#'s `{ x with ... }`. One property setter is one line.
- **Records compare by content**, arrays included. "Has this save changed?" is `Not data.Equals(original)`, and
  undoing an edit by hand makes the save clean again.
- **Immutable records** suit view models: keep the original, replace the current copy.
- **Enums** (`EquipmentSlot`, `AbilitySlot`, `GenderFlags`) behave like VB enums.
- **`ZodiacSign`**, an F# union, works in a drop-down: cases are shared properties (`ZodiacSign.Leo`), equality works and
  `ToString()` gives the name.

## What rubs

| Friction | In VB | Possible change in PSXMCL |
| --- | --- | --- |
| Options are `Nothing` when empty, which the type does not tell you | `If result IsNot Nothing Then result.Value...` | Add `TryGet...(x, ByRef result) As Boolean` overloads |
| The edited object is the last argument, for F# pipes | Edits nest or repeat `unit = With...(…, unit)` | Extension methods, so edits chain: `unit.WithLevel(99).WithJob(…)` |
| `Byte`, `UShort` and `UInteger` everywhere | `CByte(...)` in every setter under `Option Strict` | None; it matches the format |
| Tuples | `SaveDate.Item1` | A small record with `Month` and `Day` |
| Module and type share a name | `MemoryCard.MemoryCard` | Rename the type, for example `Card` (breaking) |

## Findings in the library

1. **`EncodeMainCharacterName` does not reproduce the game's own padding.** The wiki documents what the encoder writes:
   the text, `FE`, then `FA` up to 17 bytes. In both saves of the sample card the field ends in `FE 00 FE` instead. Its
   first 16 bytes equal the first unit's nickname, so the last `FE` may be a closing terminator. Readers stop at the first
   `FE`, so the difference is probably harmless, but that is not tested in the game. This editor keeps the original last
   bytes, see [`NameText.vb`](../src/FFTSaveEdit/GameData/NameText.vb).
2. **`GameTime` is in seconds.** 212740 is 59:05:40, exactly the time in the save's title; the second save matches too.
   Since 0.3.3, `GetGameTimeClockText` formats it.
3. **No names for abilities, skillsets, job slots and map locations.** They live in
   [`Catalog.vb`](../src/FFTSaveEdit/GameData/Catalog.vb) for now and would fit in `FinalFantasyTacticsStrings`.
   Since 0.3.3 the library names abilities and most skillsets.
4. **Job levels and unlock flags are packed bytes.** The unpacking in
   [`JobRowViewModel.vb`](../src/FFTSaveEdit/ViewModels/JobRowViewModel.vb) is format knowledge that belongs in the library.
5. **War funds (gil) were not exposed.** They are at 0x1834 in the save data; 0.4.0 added `WarFunds` and `WithWarFunds`.
6. **The game refused edited saves.** Each 128-byte frame has a parity bit at 0x0018 in the save data, and `ToSaveFile`
   left those bits as they were. It also changed only the header copy of the date and location, which the game does not
   load. 0.4.1 fixes both, and 0.5.0 adds `IsParityValid` and `FixParity` for saves changed by other tools.

## Avalonia from VB

Avalonia has no VB templates, but XAML and compiled bindings work. Differences from C#:

- Its source generator is C# only, so call `AvaloniaXamlLoader.Load(Me)` in the constructor and use `FindControl` for
  named controls.
- CommunityToolkit.Mvvm's generators are C# only too, so property change code is written by hand.
- `x:Class` must include the project's root namespace.
