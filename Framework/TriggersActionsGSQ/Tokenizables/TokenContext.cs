using StardewValley;

namespace CombatExtended.Framework.TriggersActionsGSQ.Tokenizables;

public class TokenContext
{

    public readonly Item? TargetItem;

    public readonly Item? InputItem;

    public readonly object[]? TriggerArgs;
    
    public readonly Dictionary<string, object?>? CustomFields;
    
    public TokenContext(Item? targetItem = null, Item? inputItem = null,
        object[]? triggerArgs = null, Dictionary<string, object?>? customFields = null)
    {
        CustomFields = customFields;
        TargetItem = targetItem;
        InputItem = inputItem;
        TriggerArgs = triggerArgs;
    }

    public static TokenContext? Value { get; set; }
}
