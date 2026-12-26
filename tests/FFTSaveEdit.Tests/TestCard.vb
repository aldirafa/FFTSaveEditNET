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

    ''' <summary>The changed offsets without the parity bits of the first save, which follow from the other changes.</summary>
    Public Function EditedOffsets() As Integer()
        Return ChangedOffsets().Where(Function(i) i < &H2118 OrElse i > &H211F).ToArray()
    End Function

    ''' <summary>
    ''' The game's own check on loading, over the first saves of the card: every 128-byte frame from the fourth on
    ''' has a bit that says whether its number of 1 bits is odd. Returns the frames that do not match.
    ''' </summary>
    Public Function FramesTheGameRejects(saveCount As Integer) As String()
        Dim card = File.ReadAllBytes(Path)
        Dim rejected As New List(Of String)

        For block = 1 To saveCount
            For frame = 3 To 63
                Dim start = block * &H2000
                Dim ones = card.Skip(start + frame * 128).Take(128).Sum(Function(b) Numerics.BitOperations.PopCount(b))
                Dim stored = (card(start + &H118 + frame \ 8) >> (7 - frame Mod 8)) And 1
                If ones Mod 2 <> stored Then rejected.Add($"save {block}, frame {frame}")
            Next
        Next

        Return rejected.ToArray()
    End Function

    Public Sub Dispose() Implements IDisposable.Dispose
        Directory.Delete(_folder, recursive:=True)
    End Sub

End Class
