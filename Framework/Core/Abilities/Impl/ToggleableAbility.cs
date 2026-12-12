using CombatExtended.Framework.Data.Player;
using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using Utility = CombatExtended.Framework.Util.Utility;

namespace CombatExtended.Framework.Core.Abilities.Impl;

public class ToggleableAbility : Ability
{
    
    public bool IsEnabled { get; set; }
    
    protected ToggleableAbility(string id, AbilityData data) :  base(id, data)
    {
        IsEnabled = data.ToggleableAbilityData?.IsEnabled ?? true;
    }

    public override bool CanBeUsed() => true;
    
    public override void Use(Farmer player, Vector2 cursorTile, Vector2 playerTile)
    {
        IsEnabled = !IsEnabled;
    }

    public override void DrawOverlay(SpriteBatch spriteBatch, int x, int y, Color? color = null, float partToFill = -1)
    {
        if (IsEnabled) return;
        var texture = Utility.ModCursorsTexture;
        var sourceRect = new Rectangle(157, 5, 18, 18);
        var position = new Vector2(x - 4, y - 4);
        spriteBatch.Draw(texture, position, sourceRect, scale: 4f);
    }
    
    public static ToggleableAbility CreateCustom(string abilityId, AbilityData abilityData)
    {
        return new ToggleableAbility(abilityId, abilityData);
    }
}
