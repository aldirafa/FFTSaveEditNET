Imports Avalonia.Controls
Imports Avalonia.Interactivity
Imports Avalonia.Markup.Xaml

Public Enum UnsavedAnswer
    Cancel
    Discard
    Save
End Enum

Public Class UnsavedDialog
    Inherits Window

    Public Sub New()
        AvaloniaXamlLoader.Load(Me)
    End Sub

    Private Sub OnCancel(sender As Object, e As RoutedEventArgs)
        Close(UnsavedAnswer.Cancel)
    End Sub

    Private Sub OnDiscard(sender As Object, e As RoutedEventArgs)
        Close(UnsavedAnswer.Discard)
    End Sub

    Private Sub OnSave(sender As Object, e As RoutedEventArgs)
        Close(UnsavedAnswer.Save)
    End Sub

End Class
