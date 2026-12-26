Imports Avalonia.Controls
Imports Avalonia.Interactivity
Imports Avalonia.Markup.Xaml

Public Class UnitView
    Inherits UserControl

    Public Sub New()
        AvaloniaXamlLoader.Load(Me)
    End Sub

    Private Sub OnMasterAllJobs(sender As Object, e As RoutedEventArgs)
        TryCast(DataContext, UnitViewModel)?.MasterAllJobs()
    End Sub

End Class
