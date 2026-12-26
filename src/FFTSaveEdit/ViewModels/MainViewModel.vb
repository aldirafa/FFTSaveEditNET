Imports System.IO
Imports PSXMCL

Public Class MainViewModel
    Inherits ObservableObject

    Private _card As MemoryCard.MemoryCard
    Private _path As String
    Private _slots As IReadOnlyList(Of SaveSlotViewModel) = Array.Empty(Of SaveSlotViewModel)()
    Private _selectedSlot As SaveSlotViewModel
    Private _status As String = "Open a memory card to start."
    Private _isError As Boolean

    Public ReadOnly Property Path As String
        Get
            Return _path
        End Get
    End Property

    Public ReadOnly Property HasCard As Boolean
        Get
            Return _card IsNot Nothing
        End Get
    End Property

    Public ReadOnly Property IsDirty As Boolean
        Get
            Return _slots.Any(Function(s) s.IsDirty)
        End Get
    End Property

    Public ReadOnly Property WindowTitle As String
        Get
            If Not HasCard Then Return "FFT Save Editor"
            Return $"{IO.Path.GetFileName(_path)}{If(IsDirty, " (edited)", "")} – FFT Save Editor"
        End Get
    End Property

    Public ReadOnly Property Slots As IReadOnlyList(Of SaveSlotViewModel)
        Get
            Return _slots
        End Get
    End Property

    Public Property SelectedSlot As SaveSlotViewModel
        Get
            Return _selectedSlot
        End Get
        Set(value As SaveSlotViewModel)
            If value Is Nothing OrElse value Is _selectedSlot Then Return
            _selectedSlot = value
            RaiseChanged()
        End Set
    End Property

    Public ReadOnly Property Status As String
        Get
            Return _status
        End Get
    End Property

    Public ReadOnly Property IsError As Boolean
        Get
            Return _isError
        End Get
    End Property

    ''' <summary>Opens a card. When that fails, the card that was open stays open.</summary>
    Public Function Open(path As String) As Boolean
        Try
            Dim card = MemoryCard.Read(path)
            Dim slots = card.Files.Where(AddressOf IsFftSave).Select(Function(f) New SaveSlotViewModel(f, AddressOf OnEdited)).ToList()

            If slots.Count = 0 Then
                Report($"{IO.Path.GetFileName(path)} has no Final Fantasy Tactics save.", isError:=True)
                Return False
            End If

            _card = card
            _path = path
            _slots = slots
            _selectedSlot = slots(0)
            _status = $"Opened {path}"
            _isError = False
            RaiseAllChanged()
            Return True
        Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException OrElse TypeOf ex Is ArgumentException
            Report($"Could not open the card. {ex.Message}", isError:=True)
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Writes the card. Replacing an existing file first keeps a copy of it as .bak, unless one is already there,
    ''' so the .bak is always the card as it was before the first edit.
    ''' </summary>
    Public Function Save(path As String) As Boolean
        Dim tempPath = path & ".tmp"

        Try
            Dim edited = _slots.Aggregate(_card, Function(card, slot) slot.ApplyTo(card))
            Dim backupPath = path & ".bak"
            Dim backedUp = File.Exists(path) AndAlso Not File.Exists(backupPath)
            If backedUp Then File.Copy(path, backupPath)

            ' Write next to the target, then swap, so a failed write cannot leave half a card.
            MemoryCard.Write(tempPath, edited)
            File.Move(tempPath, path, overwrite:=True)

            _card = edited
            _path = path

            For Each slot In _slots
                slot.MarkSaved()
            Next

            Report($"Saved {path}" & If(backedUp, $" (previous version kept as {IO.Path.GetFileName(backupPath)})", ""), isError:=False)
            Return True
        Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
            Report($"Could not save the card. {ex.Message}", isError:=True)
            Return False
        End Try
    End Function

    ''' <summary>FFT save names hold the game's own tag, for example "BATLWL-94221FFTA".</summary>
    Private Shared Function IsFftSave(file As MemoryCard.SaveFile) As Boolean
        Return file.DirectoryEntry.FileName.Contains("FFT")
    End Function

    Private Sub OnEdited()
        RaiseChanged(NameOf(IsDirty))
        RaiseChanged(NameOf(WindowTitle))
    End Sub

    Private Sub Report(message As String, isError As Boolean)
        _status = message
        _isError = isError
        RaiseAllChanged()
    End Sub

End Class
