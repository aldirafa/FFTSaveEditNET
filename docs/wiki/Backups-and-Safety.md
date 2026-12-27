# Backups and safety

## The .bak files

Every time you save over `card.mcd`, the editor first copies the card to a new file named after the date and time, such
as `card.mcd.20261226-232105.bak`. It never overwrites or deletes a backup, including `.bak` files made by other programs.

To go back, close the editor and the emulator, delete the edited card and rename the backup you want to the original name.
The oldest backup is the card from before the first edit. Each one is 128 KB; delete those you no longer need.

## What is written

The editor writes a complete new file and then swaps it in, so a failed write does not damage the card. Only the values
you changed, and the parity bits that go with them, are different. Saving without edits gives the same file, byte for
byte; a test checks this.

## "Unable to load. Data may be damaged."

The save holds one parity bit for every 128 bytes, and the game refuses to load a save when one is wrong. Editor builds
with PSXMCL 0.4.0 or older did not update these bits, so many of their edits were refused. If you have such a card, go back
to a backup and make the edits again with a newer build.

## What is not checked

A save with edited war funds, date, location, Brave and Faith was loaded in DuckStation with *The Lion War of the Lions*
and showed the new values. Other edits have not been tried in the game. The editor also allows values the game would never
produce, such as equipment a job cannot wear. Try an edited card in an emulator, on a copy, before you rely on it.
