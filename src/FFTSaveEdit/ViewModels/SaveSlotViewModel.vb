Imports PSXMCL
Imports PSXMCL.FinalFantasyTactics

''' <summary>One FFT save on the card.</summary>
Public Class SaveSlotViewModel
    Inherits ObservableObject

    Private Const AllCategories As String = "All"

    Private ReadOnly _onChanged As Action
    Private ReadOnly _allItems As List(Of ItemRowViewModel)
    Private _file As MemoryCard.SaveFile
    Private _original As FftSaveData
    Private _data As FftSaveData
    Private _selectedUnit As UnitViewModel
    Private _itemFilter As String = ""
    Private _itemCategory As String = AllCategories

    Public Sub New(file As MemoryCard.SaveFile, onChanged As Action)
        _file = file
        _onChanged = onChanged
        _original = Load(file)
        _data = _original

        Units = _data.Units.Select(Function(unit, index) New UnitViewModel(Me, index, unit)).Where(Function(u) u.IsPresent).ToList()
        _selectedUnit = Units.FirstOrDefault()

        ' Item 0 is "none" and 0xFE and 0xFF are not items.
        _allItems = Enumerable.Range(1, &HFD).Select(Function(id) New ItemRowViewModel(Me, CByte(id))).ToList()
    End Sub

    Public ReadOnly Property Data As FftSaveData
        Get
            Return _data
        End Get
    End Property

    ''' <summary>F# records compare by content, so undoing an edit by hand makes the save clean again.</summary>
    Public ReadOnly Property IsDirty As Boolean
        Get
            Return Not _data.Equals(_original)
        End Get
    End Property

    ''' <summary>The title in the card's directory, such as "FFT FILE01 59:05:40", in normal-width letters.</summary>
    Public ReadOnly Property Title As String
        Get
            Dim raw = If(_file.TitleFrame Is Nothing, _file.DirectoryEntry.FileName, _file.TitleFrame.Value.Title)
            Return raw.Normalize(Text.NormalizationForm.FormKC).Trim()
        End Get
    End Property

    Friend Sub Update(data As FftSaveData)
        _data = data
        RaiseChanged(NameOf(IsDirty))
        _onChanged()
    End Sub

    ''' <summary>
    ''' Stores an edited unit. The save repeats the name, job and level of the first unit in its header,
    ''' so those are kept in step.
    ''' </summary>
    Friend Sub UpdateUnit(index As Integer, unit As UnitStats)
        Dim before = _data.Units(index)
        Dim edited = WithUnit(index, unit, _data)

        If index = 0 Then
            If unit.Level <> before.Level Then edited = WithMainCharLevel(unit.Level, edited)
            If unit.JobId <> before.JobId Then edited = WithMainCharJob(unit.JobId, edited)

            Dim name = FinalFantasyTacticsStrings.GetUnitNickname(unit.Nickname)
            If name <> FinalFantasyTacticsStrings.GetUnitNickname(before.Nickname) Then
                edited = WithMainCharName(NameText.EncodeMainName(name, _data.MainCharName), edited)
            End If
        End If

        Update(edited)
    End Sub

    ''' <summary>Puts the edits into the card. The card itself is not changed; a new one is returned.</summary>
    Public Function ApplyTo(card As MemoryCard.MemoryCard) As MemoryCard.MemoryCard
        If Not IsDirty Then Return card
        Return MemoryCard.WithFileData(ToSaveFile(_data, _file), card)
    End Function

    Friend Sub MarkSaved()
        _file = ToSaveFile(_data, _file)
        _original = _data
        RaiseChanged(NameOf(IsDirty))
    End Sub

    ' ── Party ──────────────────────────────────────────────────────────────────

    Public ReadOnly Property Units As IReadOnlyList(Of UnitViewModel)

    Public Property SelectedUnit As UnitViewModel
        Get
            Return _selectedUnit
        End Get
        Set(value As UnitViewModel)
            If value Is Nothing OrElse value Is _selectedUnit Then Return
            _selectedUnit = value
            RaiseChanged()
        End Set
    End Property

    ' ── Inventory ──────────────────────────────────────────────────────────────

    Public Shared ReadOnly Property ItemCategories As String() = {
        AllCategories, "Weapons", "Throwing", "Shields", "Headgear", "Armor", "Accessories", "Items"}

    Public Property ItemFilter As String
        Get
            Return _itemFilter
        End Get
        Set(value As String)
            _itemFilter = If(value, "")
            RaiseChanged()
            RaiseChanged(NameOf(Items))
        End Set
    End Property

    Public Property ItemCategory As String
        Get
            Return _itemCategory
        End Get
        Set(value As String)
            If value Is Nothing Then Return
            _itemCategory = value
            RaiseChanged()
            RaiseChanged(NameOf(Items))
        End Set
    End Property

    Public ReadOnly Property Items As IReadOnlyList(Of ItemRowViewModel)
        Get
            Return _allItems.Where(
                Function(i) (_itemCategory = AllCategories OrElse i.Category = _itemCategory) AndAlso
                            i.Name.Contains(_itemFilter.Trim(), StringComparison.OrdinalIgnoreCase)).ToList()
        End Get
    End Property

    ''' <summary>Raises every listed item to 99. Larger amounts are left alone.</summary>
    Public Sub FillListedItems()
        For Each item In Items
            item.Quantity = Math.Max(item.Quantity, 99)
        Next
    End Sub

    ' ── Save details ───────────────────────────────────────────────────────────

    ''' <summary>The party's gil.</summary>
    Public Property WarFunds As Long
        Get
            Return _data.WarFunds
        End Get
        Set(value As Long)
            Update(WithWarFunds(CUInt(Math.Clamp(value, 0L, CLng(MaxWarFunds))), _data))
            RaiseChanged()
        End Set
    End Property

    Public Property Location As Choice
        Get
            Return Catalog.Find(Catalog.Locations, _data.MapPosition)
        End Get
        Set(value As Choice)
            If value Is Nothing OrElse value.Id = _data.MapPosition Then Return
            Update(WithMapPosition(CByte(value.Id), _data))
            RaiseChanged()
        End Set
    End Property

    Public Property Month As Integer
        Get
            Return _data.SaveDate.Item1
        End Get
        Set(value As Integer)
            Update(WithSaveDate(CByte(Math.Clamp(value, 1, 12)), _data.SaveDate.Item2, _data))
            RaiseChanged()
        End Set
    End Property

    Public Property Day As Integer
        Get
            Return _data.SaveDate.Item2
        End Get
        Set(value As Integer)
            Update(WithSaveDate(_data.SaveDate.Item1, CByte(Math.Clamp(value, 1, 31)), _data))
            RaiseChanged()
        End Set
    End Property

    ''' <summary>Play time is stored in seconds.</summary>
    Public Property Hours As Integer
        Get
            Return CInt(_data.GameTime \ 3600UI)
        End Get
        Set(value As Integer)
            SetPlayTime(value, Minutes, Seconds)
            RaiseChanged()
        End Set
    End Property

    Public Property Minutes As Integer
        Get
            Return CInt((_data.GameTime \ 60UI) Mod 60UI)
        End Get
        Set(value As Integer)
            SetPlayTime(Hours, value, Seconds)
            RaiseChanged()
        End Set
    End Property

    Public Property Seconds As Integer
        Get
            Return CInt(_data.GameTime Mod 60UI)
        End Get
        Set(value As Integer)
            SetPlayTime(Hours, Minutes, value)
            RaiseChanged()
        End Set
    End Property

    Private Sub SetPlayTime(h As Integer, m As Integer, s As Integer)
        Dim total = Math.Clamp(h, 0, 999) * 3600 + Math.Clamp(m, 0, 59) * 60 + Math.Clamp(s, 0, 59)
        Update(WithGameTime(CUInt(total), _data))
    End Sub

End Class
