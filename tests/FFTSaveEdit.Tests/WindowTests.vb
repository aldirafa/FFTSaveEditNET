Imports System.IO
Imports System.Threading
Imports Avalonia
Imports Avalonia.Controls
Imports Avalonia.Headless
Imports Avalonia.Input
Imports Avalonia.Media.Imaging
Imports Avalonia.Threading
Imports Avalonia.VisualTree
Imports Xunit

''' <summary>Runs the real window without a screen.</summary>
Public Class WindowTests

    Public Shared Function BuildAvaloniaApp() As AppBuilder
        Return AppBuilder.Configure(Of App)().UseSkia().WithInterFont().
            UseHeadless(New AvaloniaHeadlessPlatformOptions With {.UseHeadlessDrawing = False})
    End Function

    ''' <summary>
    ''' Controls write back through their bindings, so just looking at a unit could change it. Walks through every
    ''' unit and tab of both saves and checks that nothing did. Set FFT_SCREENSHOTS to a folder to keep pictures.
    ''' </summary>
    <Fact>
    Public Async Function LookingAtEverythingChangesNothing() As Task
        Using session = HeadlessUnitTestSession.StartNew(GetType(WindowTests)), card As New TestCard()
            Await session.Dispatch(
                Sub()
                    Dim main = card.Open()
                    Dim window As New MainWindow With {.DataContext = main}
                    window.Show()

                    For Each slot In main.Slots
                        main.SelectedSlot = slot
                        Dispatcher.UIThread.RunJobs()
                        Dim tabs = window.GetVisualDescendants().OfType(Of TabControl)().Single()

                        For page = 0 To tabs.ItemCount - 1
                            tabs.SelectedIndex = page
                            Capture(window, $"{slot.Title.Replace(":"c, "-"c)} tab {page}")
                        Next

                        tabs.SelectedIndex = 0

                        For Each unit In slot.Units
                            slot.SelectedUnit = unit
                            Dispatcher.UIThread.RunJobs()
                            window.CaptureRenderedFrame()

                            Dim boxes = window.GetVisualDescendants().OfType(Of UnitView)().Single().
                                GetVisualDescendants().OfType(Of ComboBox)()
                            Assert.All(boxes, Sub(box) Assert.True(box.SelectedItem IsNot Nothing, $"{unit.Name}: a drop-down is empty"))
                        Next
                    Next

                    Assert.False(main.IsDirty)
                End Sub, CancellationToken.None)
        End Using
    End Function

    <Fact>
    Public Async Function ShortcutSavesTextThatIsStillBeingTyped() As Task
        Using session = HeadlessUnitTestSession.StartNew(GetType(WindowTests)), card As New TestCard()
            Await session.Dispatch(
                Sub()
                    Dim window As New MainWindow With {.DataContext = card.Open()}
                    window.Show()
                    Dispatcher.UIThread.RunJobs()

                    Dim name = window.GetVisualDescendants().OfType(Of UnitView)().Single().
                        GetVisualDescendants().OfType(Of TextBox)().First()
                    name.Focus()
                    name.SelectAll()
                    window.KeyTextInput("Delita")
                    Dim save = MainWindow.SaveGesture
                    window.KeyPress(save.Key, CType(save.KeyModifiers, RawInputModifiers), PhysicalKey.S, "s")
                    Dispatcher.UIThread.RunJobs()

                    Assert.Equal("Delita", card.Open().SelectedSlot.Units(0).Name)
                End Sub, CancellationToken.None)
        End Using
    End Function

    Private Shared Sub Capture(window As Window, name As String)
        Dispatcher.UIThread.RunJobs()
        Dim frame = window.CaptureRenderedFrame()
        Dim folder = Environment.GetEnvironmentVariable("FFT_SCREENSHOTS")
        If folder IsNot Nothing Then frame.Save(Path.Combine(folder, name & ".png"), New PngBitmapEncoderOptions())
    End Sub

End Class
