Imports Avalonia.Controls
Imports Avalonia.Interactivity
Imports Avalonia.Markup.Xaml

Public Class InventoryView
    Inherits UserControl

    Public Sub New()
        AvaloniaXamlLoader.Load(Me)
    End Sub

    Private Sub OnFillListedItems(sender As Object, e As RoutedEventArgs)
        TryCast(DataContext, SaveSlotViewModel)?.FillListedItems()
    End Sub

End Class
