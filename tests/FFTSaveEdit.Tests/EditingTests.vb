Imports System.IO
Imports Xunit

Public Class EditingTests
    Implements IDisposable

    ' Block 1 holds the first save; its data starts after the title and icon frames.
    Private Const FirstSaveData As Integer = &H2000 + &H100
    Private Const FirstUnit As Integer = FirstSaveData + &H384

    Private ReadOnly _card As New TestCard()

    Public Sub Dispose() Implements IDisposable.Dispose
        _card.Dispose()
    End Sub

    <Fact>
    Public Sub OpensBothSavesOnTheCard()
        Dim main = _card.Open()

        Assert.Equal({"FFT FILE01 59:05:40", "FFT FILE02 39:31:01"}, main.Slots.Select(Function(s) s.Title))
        Assert.Equal("Ramza", main.SelectedSlot.SelectedUnit.Name)
        Assert.False(main.IsDirty)
    End Sub

    <Fact>
    Public Sub PlayTimeMatchesTheCardTitle()
        For Each slot In _card.Open().Slots
            Assert.EndsWith($"{slot.Hours:00}:{slot.Minutes:00}:{slot.Seconds:00}", slot.Title)
        Next
    End Sub

    <Fact>
    Public Sub SavingWithoutEditsKeepsEveryByte()
        Assert.True(_card.Open().Save(_card.Path))
        Assert.Empty(_card.ChangedOffsets())
    End Sub

    <Fact>
    Public Sub RenamingTheHeroTouchesOnlyTheTwoNames()
        Dim main = _card.Open()
        main.SelectedSlot.Units(0).Name = "Aldi 99!"
        Assert.Equal("Aldi 99", main.SelectedSlot.Units(0).Name)
        Assert.True(main.Save(_card.Path))

        Dim header = Enumerable.Range(FirstSaveData + 1, 15)
        Dim nickname = Enumerable.Range(FirstUnit + &HBE, 15)
        Assert.All(_card.EditedOffsets(), Sub(offset) Assert.Contains(offset, header.Concat(nickname)))
        Assert.Equal("Aldi 99", _card.Open().SelectedSlot.Units(0).Name)
    End Sub

    <Fact>
    Public Sub HeroLevelIsAlsoWrittenToTheHeader()
        Dim main = _card.Open()
        Dim ramza = main.SelectedSlot.Units(0)
        ramza.RecalculateStats = False
        ramza.Level = 50
        main.Save(_card.Path)

        Assert.Equal({FirstSaveData + &H13, FirstUnit + &H16}, _card.EditedOffsets())
    End Sub

    <Fact>
    Public Sub SteppingTheLevelDownAndUpRestoresTheStats()
        Dim main = _card.Open()
        Dim unit = main.SelectedSlot.Units(1)

        For level = 98 To 50 Step -1
            unit.Level = level
        Next
        Assert.True(unit.RawHp < 16000000 AndAlso main.IsDirty)
        For level = 51 To 99
            unit.Level = level
        Next

        Assert.False(main.IsDirty)
    End Sub

    <Fact>
    Public Sub EditsSurviveSavingAndReopening()
        Dim main = _card.Open()
        Dim slot = main.Slots(1)
        Dim unit = slot.Units(2)
        unit.Job = Catalog.Find(Catalog.Jobs, &H4C)
        unit.Brave = 70
        unit.Faith = 65
        unit.RightWeapon = Catalog.Find(Catalog.Weapons, &H23)
        unit.Reaction = Catalog.Find(Catalog.Reactions, &H1C3)
        unit.Jobs(3).Jp = 1234
        slot.Items.Single(Function(i) i.Name = "Excalibur").Quantity = 7
        slot.Location = Catalog.Find(Catalog.Locations, 6)
        slot.Hours = 12
        Assert.True(main.Save(_card.Path))
        Assert.False(main.IsDirty)

        Dim reopened = _card.Open()
        Assert.False(reopened.IsDirty)
        slot = reopened.Slots(1)
        unit = slot.Units(2)
        Assert.Equal("Knight", unit.JobName)
        Assert.Equal((70, 65), (unit.Brave, unit.Faith))
        Assert.Equal("Excalibur", unit.RightWeapon.Name)
        Assert.Equal("Blade Grasp", unit.Reaction.Name)
        Assert.Equal((1234, 9999, 8), (unit.Jobs(3).Jp, unit.Jobs(3).TotalJp, unit.Jobs(3).Level))
        Assert.Equal(7, slot.Items.Single(Function(i) i.Name = "Excalibur").Quantity)
        Assert.Equal("Gariland Magic City", slot.Location.Name)
        Assert.Equal((12, 31, 1), (slot.Hours, slot.Minutes, slot.Seconds))
    End Sub

    <Fact>
    Public Sub WarFundsMatchTheGameAndChangeOnlyTheirOwnBytes()
        Dim main = _card.Open()
        Assert.Equal({2995499L, 1283940L}, main.Slots.Select(Function(s) s.WarFunds))

        main.SelectedSlot.WarFunds = 123456789
        Assert.Equal(99999999L, main.SelectedSlot.WarFunds)
        Assert.True(main.Save(_card.Path))

        Assert.All(_card.EditedOffsets(), Sub(offset) Assert.InRange(offset, FirstSaveData + &H1834, FirstSaveData + &H1837))
        Assert.Equal({99999999L, 1283940L}, _card.Open().Slots.Select(Function(s) s.WarFunds))
    End Sub

    <Fact>
    Public Sub EditedSavesPassTheCheckOfTheGame()
        Assert.Empty(_card.FramesTheGameRejects(2))
        Dim main = _card.Open()

        For brave = 1 To 10
            For Each slot In main.Slots
                slot.Units(brave).Brave = brave
                slot.WarFunds = brave * 1001
                slot.Items(brave).Quantity = brave
            Next

            Assert.True(main.Save(_card.Path))
            Assert.Empty(_card.FramesTheGameRejects(2))
        Next
    End Sub

    <Fact>
    Public Sub DateAndLocationAreWrittenWhereTheGameLoadsThem()
        Dim main = _card.Open()
        main.SelectedSlot.Month = 4
        main.SelectedSlot.Day = 22
        main.SelectedSlot.Location = Catalog.Find(Catalog.Locations, 24)
        Assert.True(main.Save(_card.Path))

        Dim card = File.ReadAllBytes(_card.Path)
        Assert.Equal((4, 22, 24), (BitConverter.ToInt32(card, FirstSaveData + &H183C), BitConverter.ToInt32(card, FirstSaveData + &H1840), BitConverter.ToInt32(card, FirstSaveData + &H1848)))
        Assert.Equal({CByte(4), CByte(22), CByte(24)}, card.Skip(FirstSaveData + &H14).Take(3))
    End Sub

    <Fact>
    Public Sub JobLevelFollowsTotalJp()
        Dim job = _card.Open().SelectedSlot.Units(1).Jobs(2)

        job.TotalJp = 560
        Assert.Equal((560, 4), (job.Jp, job.Level))
    End Sub

    <Fact>
    Public Sub UnlockFlagChangesOneJob()
        Dim jobs = _card.Open().SelectedSlot.Units(1).Jobs
        jobs(9).Unlocked = False

        Assert.Equal({9}, Enumerable.Range(0, 20).Where(Function(i) Not jobs(i).Unlocked))
    End Sub

    <Fact>
    Public Sub MasteringJobsLeavesTheJobOfTheOtherGenderAlone()
        Dim unit = _card.Open().SelectedSlot.Units(0)
        Dim dancerJp = unit.Jobs(Catalog.DancerSlot).TotalJp
        unit.Jobs(4).TotalJp = 0

        unit.MasterAllJobs()

        Assert.Equal((9999, 8), (unit.Jobs(4).TotalJp, unit.Jobs(4).Level))
        Assert.Equal(dancerJp, unit.Jobs(Catalog.DancerSlot).TotalJp)
    End Sub

    <Fact>
    Public Sub FillingItemsNeverLowersAnAmount()
        Dim slot = _card.Open().SelectedSlot
        slot.ItemFilter = "clothes"
        Dim before = slot.Items.Single(Function(i) i.Name = "Clothes").Quantity

        slot.FillListedItems()

        Assert.True(before > 99)
        Assert.Equal(before, slot.Items.Single(Function(i) i.Name = "Clothes").Quantity)
    End Sub

    <Fact>
    Public Sub EverySaveKeepsTheVersionItReplaces()
        Dim oldBackup = _card.Path & ".bak"
        File.WriteAllText(oldBackup, "from another program")

        Dim main = _card.Open()
        Dim replaced As New List(Of Byte())

        For Each brave In {10, 20, 30}
            replaced.Add(File.ReadAllBytes(_card.Path))
            main.SelectedSlot.Units(1).Brave = brave
            Assert.True(main.Save(_card.Path))
        Next

        Dim backups = Directory.GetFiles(Path.GetDirectoryName(_card.Path), Path.GetFileName(_card.Path) & ".*.bak").
            Select(AddressOf File.ReadAllBytes).ToList()

        Assert.Equal(3, backups.Count)
        Assert.All(replaced, Sub(card) Assert.Contains(backups, Function(b) b.SequenceEqual(card)))
        Assert.Equal("from another program", File.ReadAllText(oldBackup))
    End Sub

    <Fact>
    Public Sub FailedOpenKeepsTheCurrentCard()
        Dim main = _card.Open()
        Dim broken = _card.Path & ".broken"
        File.WriteAllText(broken, "not a card")

        Assert.False(main.Open(broken))
        Assert.True(main.IsError)
        Assert.Equal(_card.Path, main.Path)
        Assert.Equal(2, main.Slots.Count)
    End Sub

End Class
