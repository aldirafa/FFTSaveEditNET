# Editing the party

Pick a unit on the left. Empty roster places are not listed, and units cannot be added or removed.

## Name

Up to 14 letters, digits and spaces. Other characters are dropped, because the editor does not know their codes in the
game's font. The save repeats the name, job and level of the first unit (Ramza) in its header; the editor updates both.

## Level and stats

The save does not store the HP you see in the game. It stores a larger number, and the game works out the rest from the
job and the equipment. The **Stats** panel shows both: **In game** is the result, **Stored value** is what you can edit.

With **Recalculate stats when the level changes** on, changing the level also changes the stored values, as if the unit had
levelled up or down in its current job. Going back to the old level brings the old stats back. Turn it off to change only
the level.

## Brave and Faith

Both go from 0 to 100. A warning appears when a value could make the unit leave the party: Brave 15 or lower, Faith 85 or
higher. Ramza never leaves, so he gets no warning.

## Equipment and abilities

Lists show the name and the ID in hexadecimal, because some names are used twice. The editor does not check whether a job
can use an item or an ability. An ID it has no name for is shown as "Unknown" and kept.

## Jobs

| Column | Meaning |
| --- | --- |
| Unlocked | Whether the unit can change to the job |
| Level | Job level, 0 to 8 |
| JP to spend | JP left for learning abilities |
| Total JP | JP ever earned in the job. Changing it also sets the level. |

**Master all jobs** unlocks every job with 9999 JP, level 8 and all abilities. It skips Bard for women and Dancer for men.
Monsters have no job table.
