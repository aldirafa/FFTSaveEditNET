Imports PSXMCL
Imports PSXMCL.FinalFantasyTactics

''' <summary>How many of one item the party owns and the fur shop stocks.</summary>
Public Class ItemRowViewModel
    Inherits ObservableObject

    Private ReadOnly _owner As SaveSlotViewModel

    Public Sub New(owner As SaveSlotViewModel, itemId As Byte)
        _owner = owner
        Me.ItemId = itemId
        Name = FinalFantasyTacticsStrings.GetItemName(itemId)
        Category = Catalog.ItemCategory(itemId)
        Hex = itemId.ToString("X2")
    End Sub

    Public ReadOnly Property ItemId As Byte
    Public ReadOnly Property Name As String
    Public ReadOnly Property Category As String
    Public ReadOnly Property Hex As String

    Public Property Quantity As Integer
        Get
            Return _owner.Data.PlayerInventory(ItemId)
        End Get
        Set(value As Integer)
            value = Math.Clamp(value, 0, 255)
            If value = Quantity Then Return
            _owner.Update(WithInventoryQuantity(ItemId, CByte(value), _owner.Data))
            RaiseChanged()
        End Set
    End Property

    Public Property FurShopQuantity As Integer
        Get
            Return _owner.Data.FurShopInventory(ItemId)
        End Get
        Set(value As Integer)
            value = Math.Clamp(value, 0, 255)
            If value = FurShopQuantity Then Return
            _owner.Update(WithFurShopQuantity(ItemId, CByte(value), _owner.Data))
            RaiseChanged()
        End Set
    End Property

End Class
