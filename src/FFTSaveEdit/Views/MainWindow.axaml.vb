Imports Avalonia.Controls
Imports Avalonia.Input
Imports Avalonia.Interactivity
Imports Avalonia.Markup.Xaml
Imports Avalonia.Platform.Storage

Public Class MainWindow
    Inherits Window

    Private Shared ReadOnly CardFiles As New FilePickerFileType("Memory card") With {
        .Patterns = {"*.mcd", "*.mcr", "*.mc", "*.srm", "*.bin"}}

    Private _closeConfirmed As Boolean

    Public Sub New()
        AvaloniaXamlLoader.Load(Me)
    End Sub

    Public Shared ReadOnly Property OpenGesture As New KeyGesture(Key.O, CommandModifier)
    Public Shared ReadOnly Property SaveGesture As New KeyGesture(Key.S, CommandModifier)

    Private Shared ReadOnly Property CommandModifier As KeyModifiers
        Get
            Return If(OperatingSystem.IsMacOS(), KeyModifiers.Meta, KeyModifiers.Control)
        End Get
    End Property

    Private ReadOnly Property ViewModel As MainViewModel
        Get
            Return DirectCast(DataContext, MainViewModel)
        End Get
    End Property

    Private Async Sub OnOpen(sender As Object, e As RoutedEventArgs)
        If Not Await ConfirmDiscardAsync() Then Return

        Dim files = Await StorageProvider.OpenFilePickerAsync(New FilePickerOpenOptions With {
            .Title = "Open memory card",
            .FileTypeFilter = {CardFiles, FilePickerFileTypes.All}})

        Dim path = files.FirstOrDefault()?.TryGetLocalPath()
        If path IsNot Nothing Then ViewModel.Open(path)
    End Sub

    Private Sub OnSave(sender As Object, e As RoutedEventArgs)
        ' The button stays enabled without edits, because text still being typed does not count as one yet.
        CommitPendingText()
        If ViewModel.IsDirty Then ViewModel.Save(ViewModel.Path)
    End Sub

    Private Async Sub OnSaveAs(sender As Object, e As RoutedEventArgs)
        CommitPendingText()

        Dim file = Await StorageProvider.SaveFilePickerAsync(New FilePickerSaveOptions With {
            .Title = "Save memory card as",
            .SuggestedFileName = IO.Path.GetFileName(ViewModel.Path),
            .FileTypeChoices = {CardFiles}})

        Dim path = file?.TryGetLocalPath()
        If path IsNot Nothing Then ViewModel.Save(path)
    End Sub

    Protected Overrides Async Sub OnClosing(e As WindowClosingEventArgs)
        MyBase.OnClosing(e)
        CommitPendingText()
        If _closeConfirmed OrElse DataContext Is Nothing OrElse Not ViewModel.IsDirty Then Return

        ' The answer comes later, so stop this close and close again once there is one.
        e.Cancel = True

        If Await ConfirmDiscardAsync() Then
            _closeConfirmed = True
            Close()
        End If
    End Sub

    ''' <summary>Asks what to do with unsaved edits. True when it is fine to go on.</summary>
    Private Async Function ConfirmDiscardAsync() As Task(Of Boolean)
        CommitPendingText()
        If Not ViewModel.IsDirty Then Return True

        Select Case Await New UnsavedDialog().ShowDialog(Of UnsavedAnswer)(Me)
            Case UnsavedAnswer.Save : Return ViewModel.Save(ViewModel.Path)
            Case UnsavedAnswer.Discard : Return True
            Case Else : Return False
        End Select
    End Function

    ''' <summary>Text boxes store their text when they lose focus. A keyboard shortcut does not move the focus.</summary>
    Private Sub CommitPendingText()
        Focusable = True
        Focus()
    End Sub

End Class
