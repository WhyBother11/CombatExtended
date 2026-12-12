using System.Text;
using CombatExtended.Framework.Core.Misc.Keywords;
using CombatExtended.Framework.Data.Monsters;
using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Extensions;
using StardewValley.Monsters;
using StardewValley.TokenizableStrings;
using Utility = CombatExtended.Framework.Util.Utility;

namespace CombatExtended.Framework.Core.Monsters.Statuses;

/// <summary>
/// The base class of monster statuses.
/// </summary>
public class MonsterStatus
{
    public static readonly string MonsterModDataStatusesKey = $"{ModBindings.Id}_Statuses";
    
    /// <summary>
    /// The unique ID for this monster status.
    /// </summary>
    public string Id { get; }
    
    /// <summary>
    /// The name that should be displayed for this monster status.
    /// </summary>
    public string DisplayName { get; set; }
    
    /// <summary>
    /// The description for this monster status.
    /// </summary>
    public string Description { get; set; }
    
    /// <summary>
    /// The texture used to draw icon for this monster status.
    /// </summary>
    public Texture2D Texture;
    
    /// <summary>
    /// The sprite index for icon of this monster status within <see cref="Texture"/>.
    /// </summary>
    public int SpriteIndex;
    
    /// <summary>
    /// The GSQ condition to check if this monster status should be applied, if any.
    /// </summary>
    public string? Condition;

    /// <summary>
    /// How often should this monster status be triggered, measured in ticks.
    /// <remarks>0 means monster status has no additional trigger effects.</remarks>
    /// </summary>
    public int DoTriggerEveryTick { get; set; }
    
    /// <summary>
    /// How often should this monster status be triggered, measured in seconds.
    /// <remarks>0 means monster status has no additional trigger effects.</remarks>
    /// </summary>
    public float DoTriggerEverySec { get; set; }
    
    /// <summary>
    /// The elapsed amount of ticks since last triggered.
    /// </summary>
    public int TriggerTicksElapsed { get; set; }
    
    /// <summary>
    /// The amount of times this monster status was triggered.
    /// </summary>
    protected int TimesTriggered { get; set; }
    
    /// <summary>
    /// The elapsed amount of ticks since last animation started.
    /// </summary>
    public int DoAnimationEveryTick { get; set; }
    
    /// <summary>
    /// The list of temporary animates sprites to start every <see cref="DoAnimationEveryTick"/> ticks.
    /// </summary>
    public List<string>? AnimationTemporaryAnimatedSprite { get; set; }
    
    /// <summary>
    /// The list of temporary animates sprites to start when this monster status is applied.
    /// </summary>
    public List<string>? TemporaryAnimatedSprites { get; set; }
    
    /// <summary>
    /// The status attributes to apply to affected monster when this monster status is applied.
    /// </summary>
    public MonsterStatusAttributes Attributes { get; set; }
    
    /// <summary>
    /// The status attributes to apply to affected monster when this monster status is triggered.
    /// </summary>
    public MonsterStatusAttributes TriggerAttributes { get; set; }
    
    public List<Keyword> Keywords { get; set; }
    
    protected readonly List<TemporaryAnimatedSprite> TasList = new ();

    protected MonsterStatus(string id, MonsterStatusData data)
    {
        Id = id;
        DisplayName = TokenParser.ParseText(data.DisplayName);
        Description = TokenParser.ParseText(data.Description);
        Texture = Helper.GameContent.Load<Texture2D>(data.Texture);
        SpriteIndex = data.SpriteIndex;
        
        if (data.Attributes is not null)
            Attributes = MonsterStatusAttributes.Create(data.Attributes);
        else Attributes = MonsterStatusAttributes.CreateEmpty();
        if (data.TriggerAttributes is not null)
            TriggerAttributes = MonsterStatusAttributes.Create(data.TriggerAttributes);
        else TriggerAttributes = MonsterStatusAttributes.CreateEmpty();
        
        DoTriggerEveryTick = data.DoTriggerEverySec.ToTicks();
        DoTriggerEverySec = data.DoTriggerEverySec;
        DoAnimationEveryTick = data.DoAnimationEverySec.ToTicks();
        AnimationTemporaryAnimatedSprite = data.AnimationTemporaryAnimatedSprites;
        TemporaryAnimatedSprites = data.TemporaryAnimatedSprites;
        Keywords = KeywordUtils.GetKeywordsById(data.Keywords);
    }

    /// <summary>
    /// Apply this monster status to the given <paramref name="monster"/>.
    /// </summary>
    /// <param name="monster">The monster to apply this monster status to.</param>
    public virtual void Apply(Monster monster)
    {
        AddStatusToMonster(monster);
        monster.ApplyMonsterStatusAttributes(Attributes);
        if (TemporaryAnimatedSprites is not null)
        {
            foreach (var tas in TemporaryAnimatedSprites)
            {
                //if (CombatTemporaryAnimatedSpriteDataAsset.Data.TryGetValue(tas, out var data))
                //    StartTemporaryAnimatedSprite(monster, location, data);
                //else Log.Warn($"Unknown temporary animated sprite {tas}");
            }
        }
    }
    
    /// <summary>
    /// Remove this monster status from given <paramref name="monster"/>.
    /// </summary>
    /// <param name="monster">The monster for which this monster status should be removed.</param>
    public virtual void Remove(Monster monster)
    {
        RemoveStatusFromMonster(monster);
        monster.RemoveMonsterStatusAttributes(Attributes);
        for (var i = 0; i < TimesTriggered; i++)
        {
            monster.RemoveMonsterStatusAttributes(TriggerAttributes);
        }
    }
    
    /// <summary>
    /// Trigger effects of this monster status every <see cref="DoTriggerEveryTick"/> ticks.
    /// </summary>
    /// <param name="monster">The monster to which this monster status was applied.</param>
    public virtual void Trigger(Monster monster)
    {
        monster.ApplyMonsterStatusAttributes(TriggerAttributes);
        TimesTriggered++;
    }

    public virtual string Update(Monster monster, int elapsedTicks)
    {
        if (DoTriggerEveryTick > 0)
        {
            if (TriggerTicksElapsed >= DoTriggerEveryTick)
            {
                Trigger(monster);
                TriggerTicksElapsed = 0;
                TriggerTicksElapsed += elapsedTicks;
                return MonsterStatusUpdateConstants.Triggered;
            }
            TriggerTicksElapsed += elapsedTicks;
        }
        return MonsterStatusUpdateConstants.Active;
    }
    
    public string GetDescription()
    {
        var description = new StringBuilder(Description)
            .If(DoTriggerEverySec > 0, value => 
                value.OnNewLine(string.Format(
                    Helper.Translation.Get("string.monster-buff.description.trigger"), DoTriggerEverySec.ToString("0.##")
                )));
        return AppendDescription(description).ToString();
    }
    
    protected virtual StringBuilder AppendDescription(StringBuilder description)
    {
        return description;
    }
    
    /// <summary>
    /// Add monster status into given <paramref name="monster"/>'s modData.
    /// </summary>
    /// <param name="monster">The monster with this monster status applied.</param>
    protected virtual void AddStatusToMonster(Monster monster)
    {
        if (!monster.modData.TryGetValue(MonsterModDataStatusesKey, out var statusesStr))
        {
            monster.modData[MonsterModDataStatusesKey] = Id;
            return;
        }
        
        var statuses = statusesStr.Split(' ');
        var index = statuses.Length;
        Array.Resize(ref statuses, statuses.Length + 1);
        statuses[index] = Id;
        monster.modData[MonsterModDataStatusesKey] = string.Join(' ', statuses);
    }

    /// <summary>
    /// Remove monster status from given <paramref name="monster"/>'s modData.
    /// </summary>
    /// <param name="monster">The monster with this monster status applied.</param>
    protected virtual void RemoveStatusFromMonster(Monster monster)
    {
        if (!monster.modData.TryGetValue(MonsterModDataStatusesKey, out var statusesStr))
        {
            // should be impossible but sure
            return;
        }
        var statuses = statusesStr.Split(' ').ToList();
        statuses.RemoveWhere(buffId => buffId == Id);
        monster.modData[MonsterModDataStatusesKey] = string.Join(' ', statuses);
    }

    public static MonsterStatus Create(string id)
    {
        if (!MonsterStatusDataAsset.Data.TryGetValue(id, out var data))
            throw new ArgumentException($"Unknown monster status ID '{id}'.");
        return new MonsterStatus(id, data);
    }

    public static MonsterStatus TEst()
    {
        var data = new MonsterStatusData()
        {
            DisplayName = "Test",
            Description = "TestStatus",
            Texture = "Mods/WhyBother11.LegendaryWeaponsCP/monster_buff_icons",
            SpriteIndex = 5
        };
        return new MonsterStatus("TEst", data);
    }
}
