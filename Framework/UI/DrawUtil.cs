using CombatExtended.Framework.Data;
using CombatExtended.Framework.Util;
using StardewValley.GameData.Buffs;

namespace CombatExtended.Framework.UI;

public static class DrawUtil
{

    public const int MaxTooltipWidth = 360;

    #region BuffTooltipIcons
    public static int GetBuffAttributesToDrawAmount(this BuffAttributesData data)
    {
        var num = 0;
        data.ForEachBuffAttribute((_, value) =>
        {
            if (value is not 0) num++;
        });
        
        return num;
    }
    
    public static int GetBuffAttributesToDrawAmount(this ExtraBuffAttributesData data)
    {
        var num = 0;
        data.ForEachBuffAttribute((_, value) =>
        {
            if (value is not 0) num++;
        });
        
        return num;
    }
    #endregion
}
