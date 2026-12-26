Imports Avalonia

Public Module Program

    <STAThread>
    Public Function Main(args As String()) As Integer
        Return BuildAvaloniaApp().StartWithClassicDesktopLifetime(args)
    End Function

    Public Function BuildAvaloniaApp() As AppBuilder
        Return AppBuilder.Configure(Of App)().UsePlatformDetect().WithInterFont().LogToTrace()
    End Function

End Module
