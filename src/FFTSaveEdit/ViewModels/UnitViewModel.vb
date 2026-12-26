Imports System.Collections.ObjectModel
Imports PSXMCL
Imports PSXMCL.FinalFantasyTactics
Imports PSXMCL.FinalFantasyTacticsEnums

''' <summary>
''' Edits one roster unit. <see cref="Unit"/> is an immutable F# record: every setter replaces it with an edited copy
''' and hands that copy to the save.
''' </summary>
Public Class UnitViewModel
    Inherits ObservableObject

    Private Const NotInParty As Byte = &HFF
    Private Const MaxRaw As Integer = &HFFFFFF

    Private ReadOnly _owner As SaveSlotViewModel
    Private ReadOnly _index As Integer
    Private _unit As UnitStats

    ' Level changes are always projected from this unit, so stepping up and back down loses nothing.
    Private _levelBase As UnitStats
    Private _recalculateStats As Boolean = True

    Public Sub New(owner As SaveSlotViewModel, index As Integer, unit As UnitStats)
        _owner = owner
        _index = index
        _unit = unit
        _levelBase = unit
        Jobs = Enumerable.Range(0, Catalog.JobSlots.Length).Select(Function(slot) New JobRowViewModel(Me, slot)).ToList()
    End Sub

    Public ReadOnly Property Unit As UnitStats
        Get
            Return _unit
        End Get
    End Property

    Public ReadOnly Property Jobs As IReadOnlyList(Of JobRowViewModel)

    Public ReadOnly Property IsPresent As Boolean
        Get
            Return _unit.PartyId <> NotInParty
        End Get
    End Property

    Friend Sub Update(unit As UnitStats)
        If unit.Equals(_unit) Then Return
        _unit = unit
        _owner.UpdateUnit(_index, unit)
        RaiseAllChanged()

        For Each row In Jobs
            row.Refresh()
        Next
    End Sub

    ' ── Identity ───────────────────────────────────────────────────────────────

    Public Property Name As String
        Get
            Return FinalFantasyTacticsStrings.GetUnitNickname(_unit.Nickname)
        End Get
        Set(value As String)
            If value Is Nothing OrElse value = Name Then Return
            Update(WithUnitNickname(NameText.EncodeNickname(value, _unit.Nickname), _unit))
            RaiseChanged()
        End Set
    End Property

    Public ReadOnly Property JobName As String
        Get
            Return FinalFantasyTacticsStrings.GetJobName(_unit.JobId)
        End Get
    End Property

    Public ReadOnly Property Summary As String
        Get
            Return $"{JobName}, level {_unit.Level}"
        End Get
    End Property

    Public ReadOnly Property ZodiacGlyph As String
        Get
            Dim index = Array.IndexOf(ZodiacChoices, _unit.Zodiac)
            If index < 0 Then Return "?"
            Return If(index = 12, "⛎", ChrW(&H2648 + index).ToString())
        End Get
    End Property

    Public Shared ReadOnly Property ZodiacChoices As ZodiacSign() = {
        ZodiacSign.Aries, ZodiacSign.Taurus, ZodiacSign.Gemini, ZodiacSign.Cancer, ZodiacSign.Leo, ZodiacSign.Virgo,
        ZodiacSign.Libra, ZodiacSign.Scorpio, ZodiacSign.Sagittarius, ZodiacSign.Capricorn, ZodiacSign.Aquarius,
        ZodiacSign.Pisces, ZodiacSign.Serpentarius}

    Public Property Zodiac As ZodiacSign
        Get
            Return _unit.Zodiac
        End Get
        Set(value As ZodiacSign)
            If value IsNot Nothing Then Update(WithUnitZodiac(value, _unit))
        End Set
    End Property

    Public Property Job As Choice
        Get
            Return Catalog.Find(Catalog.Jobs, _unit.JobId)
        End Get
        Set(value As Choice)
            If value Is Nothing OrElse value.Id = _unit.JobId Then Return
            Update(WithUnitJob(CByte(value.Id), _unit))
            _levelBase = _unit
        End Set
    End Property

    ' ── Growth ─────────────────────────────────────────────────────────────────

    ''' <summary>Whether changing the level also grows or shrinks the raw stats, as levelling in the game would.</summary>
    Public Property RecalculateStats As Boolean
        Get
            Return _recalculateStats
        End Get
        Set(value As Boolean)
            _recalculateStats = value
            _levelBase = _unit
            RaiseChanged()
        End Set
    End Property

    Public Property Level As Integer
        Get
            Return _unit.Level
        End Get
        Set(value As Integer)
            value = Math.Clamp(value, 1, 99)
            If value = _unit.Level Then Return

            Dim edited = WithUnitLevel(CByte(value), _unit)

            If _recalculateStats AndAlso _levelBase.Level >= 1 Then
                Dim projected = FinalFantasyTacticsMechanics.TryProjectUnitToLevel(CByte(value), _levelBase)

                ' An F# option is Nothing when it holds no value.
                If projected IsNot Nothing Then
                    Dim p = projected.Value
                    edited = WithUnitStats(p.RawHp, p.RawMp, p.RawSp, p.RawPa, p.RawMa, edited)
                End If
            End If

            Update(edited)
        End Set
    End Property

    Public Property Experience As Integer
        Get
            Return _unit.Experience
        End Get
        Set(value As Integer)
            Update(WithUnitExperience(CByte(Math.Clamp(value, 0, 99)), _unit))
        End Set
    End Property

    Public Property Brave As Integer
        Get
            Return _unit.Brave
        End Get
        Set(value As Integer)
            Update(WithUnitBraveFaith(CByte(Math.Clamp(value, 0, 100)), _unit.Faith, _unit))
        End Set
    End Property

    Public Property Faith As Integer
        Get
            Return _unit.Faith
        End Get
        Set(value As Integer)
            Update(WithUnitBraveFaith(_unit.Brave, CByte(Math.Clamp(value, 0, 100)), _unit))
        End Set
    End Property

    ''' <summary>Empty when Brave and Faith are safe. Ramza never leaves, so he gets no warning.</summary>
    Public ReadOnly Property Warning As String
        Get
            If _index = 0 Then Return ""
            Dim lines As New List(Of String)()

            Select Case FinalFantasyTacticsMechanics.GetBraveStanding(_unit.Brave)
                Case FinalFantasyTacticsMechanics.PartyStanding.Leaves : lines.Add("Brave this low makes the unit leave the party.")
                Case FinalFantasyTacticsMechanics.PartyStanding.Warning : lines.Add("Brave is close to making the unit leave (5 or lower).")
            End Select

            Select Case FinalFantasyTacticsMechanics.GetFaithStanding(_unit.Faith)
                Case FinalFantasyTacticsMechanics.PartyStanding.Leaves : lines.Add("Faith this high makes the unit leave the party.")
                Case FinalFantasyTacticsMechanics.PartyStanding.Warning : lines.Add("Faith is close to making the unit leave (95 or higher).")
            End Select

            Return String.Join(" ", lines)
        End Get
    End Property

    Public ReadOnly Property HasWarning As Boolean
        Get
            Return Warning <> ""
        End Get
    End Property

    ' ── Stats ──────────────────────────────────────────────────────────────────

    Public Property RawHp As Integer
        Get
            Return CInt(_unit.RawHp)
        End Get
        Set(value As Integer)
            SetRaw(hp:=value)
        End Set
    End Property

    Public Property RawMp As Integer
        Get
            Return CInt(_unit.RawMp)
        End Get
        Set(value As Integer)
            SetRaw(mp:=value)
        End Set
    End Property

    Public Property RawSpeed As Integer
        Get
            Return CInt(_unit.RawSp)
        End Get
        Set(value As Integer)
            SetRaw(speed:=value)
        End Set
    End Property

    Public Property RawPa As Integer
        Get
            Return CInt(_unit.RawPa)
        End Get
        Set(value As Integer)
            SetRaw(pa:=value)
        End Set
    End Property

    Public Property RawMa As Integer
        Get
            Return CInt(_unit.RawMa)
        End Get
        Set(value As Integer)
            SetRaw(ma:=value)
        End Set
    End Property

    Private Sub SetRaw(Optional hp As Integer? = Nothing, Optional mp As Integer? = Nothing, Optional speed As Integer? = Nothing,
                       Optional pa As Integer? = Nothing, Optional ma As Integer? = Nothing)
        Dim before = _unit
        Update(WithUnitStats(ToRaw(hp, _unit.RawHp), ToRaw(mp, _unit.RawMp), ToRaw(speed, _unit.RawSp),
                             ToRaw(pa, _unit.RawPa), ToRaw(ma, _unit.RawMa), _unit))
        If _unit IsNot before Then _levelBase = _unit
    End Sub

    Private Shared Function ToRaw(value As Integer?, current As UInteger) As UInteger
        Return If(value.HasValue, CUInt(Math.Clamp(value.Value, 0, MaxRaw)), current)
    End Function

    ''' <summary>The numbers the game shows, equipment included. Dashes when the library does not know the job.</summary>
    Public ReadOnly Property Hp As String
        Get
            Return Shown(Function(s) s.Hp)
        End Get
    End Property

    Public ReadOnly Property Mp As String
        Get
            Return Shown(Function(s) s.Mp)
        End Get
    End Property

    Public ReadOnly Property Speed As String
        Get
            Return Shown(Function(s) s.Speed)
        End Get
    End Property

    Public ReadOnly Property Pa As String
        Get
            Return Shown(Function(s) s.Pa)
        End Get
    End Property

    Public ReadOnly Property Ma As String
        Get
            Return Shown(Function(s) s.Ma)
        End Get
    End Property

    Public ReadOnly Property Move As String
        Get
            Return Shown(Function(s) s.Move)
        End Get
    End Property

    Public ReadOnly Property Jump As String
        Get
            Return Shown(Function(s) s.Jump)
        End Get
    End Property

    Private Function Shown(pick As Func(Of FinalFantasyTacticsMechanics.BattleStats, Integer)) As String
        Dim stats = FinalFantasyTacticsMechanics.TryGetStatsWithEquipment(_unit)
        Return If(stats Is Nothing, "–", pick(stats.Value).ToString())
    End Function

    ' ── Abilities ──────────────────────────────────────────────────────────────

    Public Property SecondarySkillset As Choice
        Get
            Return Catalog.Find(Catalog.Skillsets, _unit.SecondarySkillset)
        End Get
        Set(value As Choice)
            If value IsNot Nothing Then Update(WithUnitSecondarySkillset(CByte(value.Id), _unit))
        End Set
    End Property

    Public Property Reaction As Choice
        Get
            Return Ability(Catalog.Reactions, AbilitySlot.Reaction)
        End Get
        Set(value As Choice)
            SetAbilityChoice(AbilitySlot.Reaction, value)
        End Set
    End Property

    Public Property Support As Choice
        Get
            Return Ability(Catalog.Supports, AbilitySlot.Support)
        End Get
        Set(value As Choice)
            SetAbilityChoice(AbilitySlot.Support, value)
        End Set
    End Property

    Public Property Movement As Choice
        Get
            Return Ability(Catalog.Movements, AbilitySlot.Movement)
        End Get
        Set(value As Choice)
            SetAbilityChoice(AbilitySlot.Movement, value)
        End Set
    End Property

    Private Function Ability(list As ObservableCollection(Of Choice), slot As AbilitySlot) As Choice
        Return Catalog.Find(list, GetAbility(slot, _unit))
    End Function

    Private Sub SetAbilityChoice(slot As AbilitySlot, value As Choice)
        If value IsNot Nothing Then Update(SetAbility(slot, CUShort(value.Id), _unit))
    End Sub

    ' ── Equipment ──────────────────────────────────────────────────────────────

    Public Property Head As Choice
        Get
            Return Equipment(Catalog.Helmets, EquipmentSlot.Head)
        End Get
        Set(value As Choice)
            SetEquipmentChoice(EquipmentSlot.Head, value)
        End Set
    End Property

    Public Property Body As Choice
        Get
            Return Equipment(Catalog.Armor, EquipmentSlot.Body)
        End Get
        Set(value As Choice)
            SetEquipmentChoice(EquipmentSlot.Body, value)
        End Set
    End Property

    Public Property Accessory As Choice
        Get
            Return Equipment(Catalog.Accessories, EquipmentSlot.Accessory)
        End Get
        Set(value As Choice)
            SetEquipmentChoice(EquipmentSlot.Accessory, value)
        End Set
    End Property

    Public Property RightWeapon As Choice
        Get
            Return Equipment(Catalog.Weapons, EquipmentSlot.RightHandWeapon)
        End Get
        Set(value As Choice)
            SetEquipmentChoice(EquipmentSlot.RightHandWeapon, value)
        End Set
    End Property

    Public Property RightShield As Choice
        Get
            Return Equipment(Catalog.Shields, EquipmentSlot.RightHandShield)
        End Get
        Set(value As Choice)
            SetEquipmentChoice(EquipmentSlot.RightHandShield, value)
        End Set
    End Property

    Public Property LeftWeapon As Choice
        Get
            Return Equipment(Catalog.Weapons, EquipmentSlot.LeftHandWeapon)
        End Get
        Set(value As Choice)
            SetEquipmentChoice(EquipmentSlot.LeftHandWeapon, value)
        End Set
    End Property

    Public Property LeftShield As Choice
        Get
            Return Equipment(Catalog.Shields, EquipmentSlot.LeftHandShield)
        End Get
        Set(value As Choice)
            SetEquipmentChoice(EquipmentSlot.LeftHandShield, value)
        End Set
    End Property

    Private Function Equipment(list As ObservableCollection(Of Choice), slot As EquipmentSlot) As Choice
        Return Catalog.Find(list, GetEquipment(slot, _unit))
    End Function

    Private Sub SetEquipmentChoice(slot As EquipmentSlot, value As Choice)
        If value IsNot Nothing Then Update(SetEquipment(slot, CByte(value.Id), _unit))
    End Sub

    ' ── Jobs ───────────────────────────────────────────────────────────────────

    ''' <summary>Masters every job the unit can take: Bard is for men only and Dancer for women only.</summary>
    Public Sub MasterAllJobs()
        Dim edited = _unit
        Dim male = HasGenderFlag(GenderFlags.Male, _unit.GenderFlags)
        Dim female = HasGenderFlag(GenderFlags.Female, _unit.GenderFlags)

        For slot = 0 To Jobs.Count - 1
            If slot = Catalog.BardSlot AndAlso Not male Then Continue For
            If slot = Catalog.DancerSlot AndAlso Not female Then Continue For
            edited = Jobs(slot).Mastered(edited)
        Next

        Update(edited)
    End Sub

    ''' <summary>Monsters have no human jobs, so the job table is hidden for them.</summary>
    Public ReadOnly Property IsHuman As Boolean
        Get
            Return Not HasGenderFlag(GenderFlags.Monster, _unit.GenderFlags)
        End Get
    End Property

End Class
