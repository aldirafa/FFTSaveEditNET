Imports PSXMCL
Imports PSXMCL.FinalFantasyTactics

''' <summary>JP, level and unlock flag of one job slot of a unit.</summary>
Public Class JobRowViewModel
    Inherits ObservableObject

    Private Const MaxJp As Integer = 9999
    Private Const MaxLevel As Integer = 8

    Private ReadOnly _owner As UnitViewModel
    Private ReadOnly _slot As Integer

    Public Sub New(owner As UnitViewModel, slot As Integer)
        _owner = owner
        _slot = slot
    End Sub

    Public ReadOnly Property Name As String
        Get
            Return Catalog.JobSlots(_slot)
        End Get
    End Property

    ''' <summary>Unlock flags are packed one bit per job, highest bit first.</summary>
    Public Property Unlocked As Boolean
        Get
            Return (_owner.Unit.UnlockedJobs(_slot \ 8) And UnlockMask) <> 0
        End Get
        Set(value As Boolean)
            If value = Unlocked Then Return
            Dim flags = CType(_owner.Unit.UnlockedJobs.Clone(), Byte())
            flags(_slot \ 8) = flags(_slot \ 8) Xor UnlockMask
            _owner.Update(WithUnitUnlockedJobs(flags, _owner.Unit))
        End Set
    End Property

    ''' <summary>Job levels are packed two per byte, high nibble first.</summary>
    Public Property Level As Integer
        Get
            Dim packed As Integer = _owner.Unit.JobLevels(_slot \ 2)
            Return If(_slot Mod 2 = 0, packed >> 4, packed And &HF)
        End Get
        Set(value As Integer)
            value = Math.Clamp(value, 0, MaxLevel)
            If value <> Level Then _owner.Update(WithLevel(value, _owner.Unit))
        End Set
    End Property

    Public Property Jp As Integer
        Get
            Return _owner.Unit.JobJp(_slot)
        End Get
        Set(value As Integer)
            value = Math.Clamp(value, 0, MaxJp)
            If value <> Jp Then SetJp(value, Math.Max(value, TotalJp))
        End Set
    End Property

    ''' <summary>JP ever earned in the job. The game derives the job level from it, so the level follows.</summary>
    Public Property TotalJp As Integer
        Get
            Return _owner.Unit.TotalJobJp(_slot)
        End Get
        Set(value As Integer)
            value = Math.Clamp(value, 0, MaxJp)
            If value <> TotalJp Then SetJp(Math.Min(value, Jp), value)
        End Set
    End Property

    ''' <summary>Unlocks the job with full JP, top level and every ability learned.</summary>
    Public Function Mastered(unit As UnitStats) As UnitStats
        Dim flags = CType(unit.UnlockedJobs.Clone(), Byte())
        flags(_slot \ 8) = flags(_slot \ 8) Or UnlockMask

        ' Three bytes of learned abilities per job. Mime has none.
        Dim abilities = CType(unit.JobAbilities.Clone(), Byte())
        If _slot * 3 < abilities.Length Then Array.Fill(abilities, CByte(&HFF), _slot * 3, 3)

        unit = WithUnitUnlockedJobs(flags, unit)
        unit = WithUnitJobAbilities(abilities, unit)
        unit = WithUnitJobJp(_slot, CUShort(MaxJp), CUShort(MaxJp), unit)
        Return WithLevel(MaxLevel, unit)
    End Function

    Friend Sub Refresh()
        RaiseAllChanged()
    End Sub

    Private Sub SetJp(jp As Integer, total As Integer)
        Dim unit = WithUnitJobJp(_slot, CUShort(jp), CUShort(total), _owner.Unit)
        If total <> TotalJp Then unit = WithLevel(FinalFantasyTacticsMechanics.GetJobLevel(total), unit)
        _owner.Update(unit)
    End Sub

    Private Function WithLevel(value As Integer, unit As UnitStats) As UnitStats
        Dim levels = CType(unit.JobLevels.Clone(), Byte())
        Dim packed As Integer = levels(_slot \ 2)
        levels(_slot \ 2) = CByte(If(_slot Mod 2 = 0, (packed And &HF) Or (value << 4), (packed And &HF0) Or value))
        Return WithUnitJobLevels(levels, unit)
    End Function

    Private ReadOnly Property UnlockMask As Byte
        Get
            Return CByte(&H80 >> (_slot Mod 8))
        End Get
    End Property

End Class
