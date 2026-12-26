Imports Avalonia
Imports Avalonia.Controls.ApplicationLifetimes
Imports Avalonia.Markup.Xaml

Public Class App
    Inherits Application

    Public Overrides Sub Initialize()
        AvaloniaXamlLoader.Load(Me)
    End Sub

    Public Overrides Sub OnFrameworkInitializationCompleted()
        Dim desktop = TryCast(ApplicationLifetime, IClassicDesktopStyleApplicationLifetime)

        If desktop IsNot Nothing Then
            Dim viewModel As New MainViewModel()

            ' A card can be passed on the command line: FFTSaveEdit card.mcd
            If desktop.Args IsNot Nothing AndAlso desktop.Args.Length > 0 Then
                viewModel.Open(desktop.Args(0))
            End If

            desktop.MainWindow = New MainWindow With {.DataContext = viewModel}
        End If

        MyBase.OnFrameworkInitializationCompleted()
    End Sub

End Class
