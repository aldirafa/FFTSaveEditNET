Imports PSXMCL

''' <summary>
''' Writes names but keeps the last bytes of the field as the game left them. PSXMCL pads the whole field with FA, while
''' the sample saves end in 00 FE (hero name, 17 bytes) and 00 (first unit's nickname, 16 bytes). Their meaning is unknown.
''' </summary>
Public Module NameText

    Public Const MaxLength As Integer = 14

    Private Const NameBytes As Integer = 15

    ''' <summary>Drops characters the game's font table cannot store and cuts the text to length.</summary>
    Public Function Clean(value As String) As String
        Dim allowed = If(value, "").Where(Function(c) c = " "c OrElse Char.IsAsciiLetterOrDigit(c))
        Return New String(allowed.Take(MaxLength).ToArray())
    End Function

    Public Function EncodeMainName(value As String, original As Byte()) As Byte()
        Return KeepTail(FinalFantasyTacticsStrings.EncodeMainCharacterName(Clean(value)), original)
    End Function

    Public Function EncodeNickname(value As String, original As Byte()) As Byte()
        Return KeepTail(FinalFantasyTacticsStrings.EncodeUnitNickname(Clean(value)), original)
    End Function

    Private Function KeepTail(encoded As Byte(), original As Byte()) As Byte()
        Array.Copy(original, NameBytes, encoded, NameBytes, encoded.Length - NameBytes)
        Return encoded
    End Function

End Module
