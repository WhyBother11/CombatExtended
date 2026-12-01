using System.Diagnostics.CodeAnalysis;
using CombatExtended.Framework.Data;
using CombatExtended.Framework.Data.Player.Items;
using StardewValley;
using StardewValley.Objects;

namespace CombatExtended.Framework.Core.Wearables;

public enum WearableType
{
    Ring, Hat, Boots, Shirt, Pants
}

public static class WearableTypeFacade
{
    public static WearableExtensionData? GetExtensionData(Item item)
    {
        return !TryGetTypeFromItem(item, out var type) ? null
            : type.Value.GetExtensionData(item.ItemId);
    }
    
    private static WearableExtensionData? GetExtensionData(this WearableType wearableType, string itemId)
    {
        return wearableType switch
        {
            <= WearableType.Ring => RingExtensionDataAsset.Data.GetValueOrDefault(itemId),
            WearableType.Hat => HatExtensionDataAsset.Data.GetValueOrDefault(itemId),
            WearableType.Boots => BootsExtensionDataAsset.Data.GetValueOrDefault(itemId),
            WearableType.Shirt => ShirtExtensionDataAsset.Data.GetValueOrDefault(itemId),
            >= WearableType.Pants => PantsExtensionDataAsset.Data.GetValueOrDefault(itemId)
        };
    }
    
    public static bool TryGetTypeFromItem(Item item, [NotNullWhen(true)] out WearableType? type)
    {
        switch (item)
        {
            case Ring:
                type = WearableType.Ring;
                return true;
            case Hat:
                type = WearableType.Hat; 
                return true;
            case Boots:
                type = WearableType.Boots; 
                return true;
            case Clothing { TypeDefinitionId: ItemRegistry.type_shirt }:
                type = WearableType.Shirt; 
                return true;
            case Clothing { TypeDefinitionId: ItemRegistry.type_pants }:
                type = WearableType.Pants; 
                return true;
        }
        type = null;
        return false;
    }
}
