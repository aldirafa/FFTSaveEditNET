Imports System.Collections.ObjectModel
Imports PSXMCL

''' <summary>
''' Drop-down lists for the editor. Item and job names come from PSXMCL. The library has no names for
''' abilities, skillsets, job slots and map locations, so those are listed here.
''' </summary>
''' <remarks>
''' The lists are shared by all units. When a save holds an ID that a list lacks, <see cref="Find"/> adds it,
''' so that opening a unit never changes or hides a value the editor does not know.
''' </remarks>
Public NotInheritable Class Catalog

    Public Const EmptySlot As Integer = &HFF

    ''' <summary>The 20 job slots in the order used by JP, job levels and unlock flags.</summary>
    Public Shared ReadOnly JobSlots As String() = {
        "Squire / base job", "Chemist", "Knight", "Archer", "Monk", "Priest", "Wizard", "Time Mage", "Summoner",
        "Thief", "Mediator", "Oracle", "Geomancer", "Lancer", "Samurai", "Ninja", "Calculator", "Bard", "Dancer", "Mime"}

    Public Const BardSlot As Integer = 17
    Public Const DancerSlot As Integer = 18

    Private Shared ReadOnly ReactionNames As String() = {
        "A Save", "MA Save", "Speed Save", "Sunken State", "Caution", "Dragon Spirit", "Regenerator", "Brave Up",
        "Face Up", "HP Restore", "MP Restore", "Critical Quick", "Meatbone Slash", "Counter Magic", "Counter Tackle",
        "Counter Flood", "Absorb Used MP", "Gilgame Heart", "Reflect", "Auto Potion", "Counter", Nothing,
        "Distribute", "MP Switch", "Damage Split", "Weapon Guard", "Finger Guard", "Abandon", "Catch", "Blade Grasp",
        "Arrow Guard", "Hamedo"}

    Private Shared ReadOnly SupportNames As String() = {
        "Equip Armor", "Equip Shield", "Equip Sword", "Equip Knife", "Equip Crossbow", "Equip Spear", "Equip Axe",
        "Equip Gun", "Half of MP", "Gained JP UP", "Gained EXP UP", "Attack UP", "Defense UP", "Magic Attack UP",
        "Magic Defend UP", "Concentrate", "Train", "Secret Hunt", "Martial Arts", "Monster Talk", "Throw Item",
        "Maintenance", "Two Hands", "Two Swords", "Monster Skill", "Defend", "Equip Change", Nothing, "Short Charge",
        "Non-charge"}

    Private Shared ReadOnly MovementNames As String() = {
        "Move +1", "Move +2", "Move +3", "Jump +1", "Jump +2", "Jump +3", "Ignore Height", "Move-HP Up", "Move-MP Up",
        "Move-Get EXP", "Move-Get JP", "Cannot enter water", "Teleport", "Teleport 2", "Any Weather", "Any Ground",
        "Move in Water", "Walk on Water", "Move on Lava", "Move Underwater", "Float", "Fly", "Silent Walk",
        "Move-Find Item"}

    ' Skillset IDs 0x05 to 0x4C.
    Private Shared ReadOnly SkillsetNames As String() = {
        "Basic Skill", "Item", "Battle Skill", "Charge", "Punch Art", "White Magic", "Black Magic", "Time Magic",
        "Summon Magic", "Steal", "Talk Skill", "Yin Yang Magic", "Elemental", "Jump", "Draw Out", "Throw",
        "Math Skill", "Sing", "Dance", "Mimic", "Guts", "Guts", "Guts", "Guts", "Holy Sword", "Mighty Sword",
        "Basic Skill", "Dark Sword", "Holy Sword", "Holy Sword", "Magic", "Holy Magic", "Snipe", "Snipe",
        "Dark Sword", "Holy Sword", "Limit", "White-aid", "Dragon", "Breath", "Truth", "Un-truth", "Starry Heaven",
        "Holy Sword", "Holy Magic", "Truth", "Battle Skill", "Jump", "Punch Skill", "Use Hand", "Use Hand", "Throw",
        "Throw", "Holy Sword", "Sword Spirit", "Mighty Sword", "All Magic", "Sword Spirit", "Blood Suck",
        "Mighty Sword", "All Magic", "Mighty Sword", "Mighty Sword", "Snipe", "Magic Sword", "Sword Skill",
        "All Magic", "All Magic", "Phantom", "All Swordskill", "Destroy Sword", "Holy Magic"}

    Private Shared ReadOnly LocationNames As String() = {
        "Lesalia Imperial Capital", "Riovanes Castle", "Igros Castle", "Lionel Castle", "Limberry Castle",
        "Zeltennia Castle", "Gariland Magic City", "Yardow Fort City", "Goland Coal City", "Dorter Trade City",
        "Zaland Fort City", "Goug Machine City", "Warjilis Trade City", "Bervenia Free City", "Zarghidas Trade City",
        "Fort Zeakden", "Murond Holy Place", "Thieves Fort", "Orbonne Monastery", "Golgorand Execution Site",
        "Murond Death City", "Bethla Garrison", "Deep Dungeon", "Nelveska Temple", "Mandalia Plains",
        "Fovoham Plains", "Sweegy Woods", "Bervenia Volcano", "Zeklaus Desert", "Lenalia Plateau", "Zigolis Swamp",
        "Yuguo Woods", "Araguay Woods", "Grog Hill", "Bed Desert", "Zirekile Falls", "Dolbodar Swamp", "Bariaus Hill",
        "Doguola Pass", "Bariaus Valley", "Finath River", "Poeskas Lake", "Germinas Peak"}

    Public Shared ReadOnly Property Jobs As ObservableCollection(Of Choice) = BuildJobs()
    Public Shared ReadOnly Property Skillsets As ObservableCollection(Of Choice) = Build(&H5, SkillsetNames, 2, 0)
    Public Shared ReadOnly Property Reactions As ObservableCollection(Of Choice) = Build(&H1A6, ReactionNames, 3, 0)
    Public Shared ReadOnly Property Supports As ObservableCollection(Of Choice) = Build(&H1C6, SupportNames, 3, 0)
    Public Shared ReadOnly Property Movements As ObservableCollection(Of Choice) = Build(&H1E6, MovementNames, 3, 0)
    Public Shared ReadOnly Property Locations As ObservableCollection(Of Choice) = Build(0, LocationNames, 2, Nothing)

    Public Shared ReadOnly Property Weapons As ObservableCollection(Of Choice) = BuildItems(&H1, &H79)
    Public Shared ReadOnly Property Shields As ObservableCollection(Of Choice) = BuildItems(&H80, &H8F)
    Public Shared ReadOnly Property Helmets As ObservableCollection(Of Choice) = BuildItems(&H90, &HAB)
    Public Shared ReadOnly Property Armor As ObservableCollection(Of Choice) = BuildItems(&HAC, &HCF)
    Public Shared ReadOnly Property Accessories As ObservableCollection(Of Choice) = BuildItems(&HD0, &HEF)

    ''' <summary>Looks up an ID and adds a placeholder entry when the list does not have it.</summary>
    Public Shared Function Find(list As ObservableCollection(Of Choice), id As Integer) As Choice
        Dim found = list.FirstOrDefault(Function(c) c.Id = id)
        If found IsNot Nothing Then Return found

        found = New Choice(id, $"Unknown 0x{id:X2}")
        list.Add(found)
        Return found
    End Function

    Public Shared Function ItemCategory(itemId As Integer) As String
        Select Case itemId
            Case <= &H79 : Return "Weapons"
            Case <= &H7F : Return "Throwing"
            Case <= &H8F : Return "Shields"
            Case <= &HAB : Return "Headgear"
            Case <= &HCF : Return "Armor"
            Case <= &HEF : Return "Accessories"
            Case Else : Return "Items"
        End Select
    End Function

    ''' <summary>Builds a list of consecutive IDs. Unnamed IDs are left out.</summary>
    Private Shared Function Build(firstId As Integer, names As String(), hexDigits As Integer, noneId As Integer?) As ObservableCollection(Of Choice)
        Dim list As New ObservableCollection(Of Choice)()
        If noneId.HasValue Then list.Add(New Choice(noneId.Value, "None", hexDigits))

        For i = 0 To names.Length - 1
            If names(i) IsNot Nothing Then list.Add(New Choice(firstId + i, names(i), hexDigits))
        Next

        Return list
    End Function

    Private Shared Function BuildItems(firstId As Integer, lastId As Integer) As ObservableCollection(Of Choice)
        Dim list As New ObservableCollection(Of Choice) From {New Choice(EmptySlot, "Empty")}

        For id = firstId To lastId
            list.Add(New Choice(id, FinalFantasyTacticsStrings.GetItemName(CByte(id))))
        Next

        Return list
    End Function

    ''' <summary>Every class the library has stats for, ordered by ID.</summary>
    Private Shared Function BuildJobs() As ObservableCollection(Of Choice)
        Dim classes = FinalFantasyTacticsMechanics.GetAllClasses().OrderBy(Function(c) c.Id)
        Return New ObservableCollection(Of Choice)(
            classes.Select(Function(c) New Choice(c.Id, FinalFantasyTacticsStrings.GetJobName(c.Id))))
    End Function

End Class
