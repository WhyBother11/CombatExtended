using System.Text;
using CombatExtended.Framework.Core.Misc.Keywords;
using CombatExtended.Framework.Data.Player;
using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.TokenizableStrings;
using StardewValley.Tools;

namespace CombatExtended.Framework.Core.Misc.ActionPoints;

public class ActionPoint
{
    /// <summary>
    /// The unique ID for this action point.
    /// </summary>
    public string Id { get; private set; }
    
    /// <summary>
    /// The name that should be displayed for this action point.
    /// </summary>
    public string DisplayName { get; set; }
    
    /// <summary>
    /// The description for this action point.
    /// </summary>
    public string Description { get; set; }
    
    /// <summary>
    /// The current amount of action points.
    /// </summary>
    public int CurrentAmount { get; set; }
    
    /// <summary>
    /// The maximum possible amount of action points.
    /// </summary>
    public int MaxAmount { get; set; }

    /// <summary>
    /// The time for one action point to be replenished, measured in ticks.
    /// </summary>
    public int ReplenishTimeTicks { get; set; }
    
    /// <summary>
    /// The time for one action point to be replenished, measured in seconds.
    /// </summary>
    public float ReplenishTimeSeconds { get; set; }
    
    public bool ReplenishInInventory { get; set; }
    
    /// <summary>
    /// The texture used to draw icon for this action point.
    /// </summary>
    public Texture2D Texture { get; set; }
    
    /// <summary>
    /// The sprite index for icon of this action point withing <see cref="Texture"/>.
    /// </summary>
    public int SpriteIndex { get; set; }
    
    /// <summary>
    /// The elapsed amount of ticks since last time replenished.
    /// </summary>
    public int ReplenishTicksElapsed { get; set; }
    
    public List<Keyword> Keywords { get; set; }
    
    public MeleeWeapon? Weapon { get; set; }

    protected ActionPoint(string id, ActionPointData data)
    {
        Id = id;
        DisplayName = TokenParser.ParseText(data.DisplayName);
        Description = TokenParser.ParseText(data.Description);
        MaxAmount = data.MaxAmount;
        CurrentAmount = MaxAmount;
        ReplenishTimeTicks = data.ReplenishTime.ToTicks();
        ReplenishTimeSeconds = data.ReplenishTime;
        ReplenishInInventory = data.ReplenishInInventory;
        Texture = Helper.GameContent.Load<Texture2D>(data.Texture);
        SpriteIndex = data.SpriteIndex;
        Keywords = KeywordUtils.GetKeywordsById(data.Keywords);
    }

    /// <summary>
    /// Replenish <paramref name="amount"/> number of points, resetting <see cref="ReplenishTicksElapsed"/> as well.
    /// </summary>
    /// <param name="amount">The number of points to replenish.</param>
    public virtual void Replenish(int amount = 1)
    {
        ReplenishTicksElapsed = 0;
        Add(amount);
    }

    /// <summary>
    /// Add <paramref name="amount"/> number of points directly, capping at <see cref="MaxAmount"/>.
    /// </summary>
    /// <param name="amount">The number of points to add.</param>
    /// <param name="capped">Whether result amount should be capped by <see cref="MaxAmount"/>.</param>
    public virtual void Add(int amount = 1, bool capped = true)
    {
        if (CurrentAmount >= MaxAmount) return;
        var result = CurrentAmount + amount;
        CurrentAmount = capped ? Math.Min(result, MaxAmount) : result;
    }

    /// <summary>
    /// Spend <paramref name="amount"/> number of action points if available, or all of them otherwise.
    /// </summary>
    public virtual void Spend(int amount = 1)
    {
        if (CurrentAmount <= 0) return;
        CurrentAmount = Math.Max(CurrentAmount - amount, 0);
    }

    public virtual string GetDescription()
    {
        var description = new StringBuilder(Description)
            .OnNewLine(string.Format(Helper.Translation.Get("string.action-points.description.max-amount"),
                MaxAmount.ToString()
            ))
            .If(ReplenishTimeSeconds > 0, value =>
                value.OnNewLine(string.Format(Helper.Translation.Get("string.action-points.description.replenish-time"),
                    ReplenishTimeSeconds.ToString("0.##")
                )));
        return AppendDescription(description).ToString();
    }
    
    protected virtual StringBuilder AppendDescription(StringBuilder description)
    {
        return description;
    }

    public virtual void DrawInHotbar(SpriteBatch spriteBatch, int x, int y)
    {
        const int size = 16;
        const int scale = 4;
        var actionPointSourceRect = 
            Game1.getSourceRectForStandardTileSheet(Texture, SpriteIndex, size, size);
        spriteBatch.Draw(Texture, new Vector2(x, y), actionPointSourceRect, scale: scale);
        DrawActionPointAmount(spriteBatch, CurrentAmount, x, y + size * scale);
    }
    
    private static void DrawActionPointAmount(SpriteBatch b, int amount, int x, int y)
    {
        const int size = 16;
        const int digitWidth = 14;
        var amountStr = amount.ToString().ToList();
        var middleX = x + size * 2 - amountStr.Count * digitWidth / 2;
        x = middleX;
        foreach (var charNum in amountStr)
        {
            b.DrawNumber(charNum, new Vector2(x, y), 3f);
            x += digitWidth;
        }
    }

    /// <summary>
    /// Create action point instance from its data, as specified by <paramref name="id"/>.
    /// </summary>
    /// <param name="id">The ID of action point defined in the data.</param>
    /// <returns>The created <see cref="ActionPoint"/> instance.</returns>
    /// <exception cref="ArgumentException"><paramref name="id"/> is not present in the data.</exception>
    public static ActionPoint Create(string id)
    {
        if (!ActionPointDataAsset.Exists(id))
            throw new ArgumentException($"Unknown action point ID {id}");
        return new ActionPoint(id, ActionPointDataAsset.Data[id]);
    }
}
