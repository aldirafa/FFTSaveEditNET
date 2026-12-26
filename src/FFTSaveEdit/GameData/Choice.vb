''' <summary>One entry of a drop-down: the ID stored in the save and the name shown for it.</summary>
Public NotInheritable Class Choice

    Public Sub New(id As Integer, name As String, Optional hexDigits As Integer = 2)
        Me.Id = id
        Me.Name = name
        Hex = id.ToString("X" & hexDigits)
    End Sub

    Public ReadOnly Property Id As Integer
    Public ReadOnly Property Name As String

    ''' <summary>Several items and jobs share a name, so the list shows the ID next to it.</summary>
    Public ReadOnly Property Hex As String

    Public Overrides Function ToString() As String
        Return Name
    End Function

End Class
