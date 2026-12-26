Imports System.IO
Imports Xunit

''' <summary>A private copy of the sample card in a temporary folder.</summary>
Public NotInheritable Class TestCard
    Implements IDisposable

    Private ReadOnly _folder As String = Directory.CreateTempSubdirectory("fftsaveedit-").FullName

    Public Sub New()
        Path = IO.Path.Combine(_folder, "card.mcd")
        File.Copy(IO.Path.Combine(AppContext.BaseDirectory, "Data", "sample.mcd"), Path)
        Original = File.ReadAllBytes(Path)
    End Sub

    Public ReadOnly Property Path As String
    Public ReadOnly Property Original As Byte()

    Public Function Open() As MainViewModel
        Dim main As New MainViewModel()
        Assert.True(main.Open(Path), main.Status)
        Return main
    End Function

    ''' <summary>Offsets in the file that differ from the original card.</summary>
    Public Function ChangedOffsets() As Integer()
        Dim now = File.ReadAllBytes(Path)
        Assert.Equal(Original.Length, now.Length)
        Return Enumerable.Range(0, now.Length).Where(Function(i) now(i) <> Original(i)).ToArray()
    End Function

    Public Sub Dispose() Implements IDisposable.Dispose
        Directory.Delete(_folder, recursive:=True)
    End Sub

End Class
