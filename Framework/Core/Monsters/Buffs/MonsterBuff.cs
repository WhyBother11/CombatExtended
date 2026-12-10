using System.Text;
using CombatExtended.Framework.Core.Misc.Animations;
using CombatExtended.Framework.Data.Effects;
using CombatExtended.Framework.Data.Monsters;
using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Extensions;
using StardewValley.Monsters;
using StardewValley.TokenizableStrings;
using Utility = CombatExtended.Framework.Util.Utility;

namespace CombatExtended.Framework.Core.Monsters.Buffs;

/// <summary>
/// The base class for monster buffs.
/// </summary>
public class MonsterBuff
{

    public static readonly string MonsterModDataBuffsKey = $"{ModBindings.Id}_Buffs";

    /// <summary>
    /// The unique ID for this monster buff.
    /// </summary>
    public string Id { get; }
    
    /// <summary>
    /// The name that should be displayed for this monster buff.
    /// </summary>
    public string DisplayName { get; set; }
    
    /// <summary>
    /// The description for this monster buff.
    /// </summary>
    public string Description { get; set; }
    
    /// <summary>
    /// The texture used to draw icon for this monster buff.
    /// </summary>
    public Texture2D Texture;
    
    /// <summary>
    /// The sprite index for icon of this monster buff within <see cref="Texture"/>.
    /// </summary>
    public int SpriteIndex;
    
    /// <summary>
    /// The duration time, measured in ticks.
    /// </summary>
    public int DurationTicks { get; set; }
    
    /// <summary>
    /// The duration time, measured in seconds.
    /// </summary>
    public float DurationSeconds { get; set; }
    
    /// <summary>
    /// Whether this monster buff should be considered a debuff.
    /// </summary>
    public bool IsDebuff { get; set; }
    
    /// <summary>
    /// The elapsed amount of ticks while applied.
    /// </summary>
    public int TicksElapsed { get; set; }

    /// <summary>
    /// How often should monster buff be triggered, measured in ticks.
    /// <remarks>0 means monster buff has no additional trigger effects.</remarks>
    /// </summary>
    public int DoTriggerEveryTick { get; set; }
    
    /// <summary>
    /// How often should monster buff be triggered, measured in ticks.
    /// <remarks>0 means monster buff has no additional trigger effects.</remarks>
    /// </summary>
    public float DoTriggerEverySec { get; set; }
    
    /// <summary>
    /// The elapsed amount of ticks since last trigger.
    /// </summary>
    public int TriggerTicksElapsed { get; set; }
    
    /// <summary>
    /// The amount of times this monster buff was triggered.
    /// </summary>
    protected int TimesTriggered { get; set; }
    
    /// <summary>
    /// How often should monster buff repeated animations be started.
    /// <remarks>0 means monster buff has no such animation.</remarks>
    /// </summary>
    public int DoAnimationEveryTick { get; set; }
    
    /// <summary>
    /// The elapsed amount of ticks since last animation started.
    /// </summary>
    public int AnimationTicksElapsed { get; set; }
    
    /// <summary>
    /// The list of temporary animates sprites to start every <see cref="DoAnimationEveryTick"/> ticks.
    /// </summary>
    public List<string>? AnimationTemporaryAnimatedSprite { get; set; }
    
    /// <summary>
    /// The list of temporary animates sprites to start when this monster buff is applied.
    /// </summary>
    public List<string>? TemporaryAnimatedSprites { get; set; }
    
    /// <summary>
    /// The buff attributes to apply to affected monster when this monster buff is applied.
    /// </summary>
    public MonsterBuffAttributes Attributes { get; set; }
    
    /// <summary>
    /// The buff attributes to apply to affected monster whenever this monster buff is triggered.
    /// </summary>
    public MonsterBuffAttributes TriggerAttributes { get; set; }
    
    /// <summary>
    /// The character that applied this buff.
    /// </summary>
    public Character? AppliedBy { get; set; }
    
    /// <summary>
    /// Whether the end of this monster buff was already handled.
    /// </summary>
    public bool IsDurationEndHandled { get; set; }
    
    /// <summary>
    /// The list of temporary animated sprites to remove once this monster buff is ended.
    /// </summary>
    protected readonly List<TemporaryAnimatedSprite> TasList = new ();

    protected MonsterBuff(string id, MonsterBuffData data)
    {
        Id = id;
        DisplayName = TokenParser.ParseText(data.DisplayName);
        Description = TokenParser.ParseText(data.Description);
        DurationTicks = data.Duration.CheckIfIndefiniteAndModify(v => v.ToTicks());
        DurationSeconds = data.Duration;
        Texture = Helper.GameContent.Load<Texture2D>(data.Texture);
        SpriteIndex = data.SpriteIndex;
        IsDebuff = data.IsDebuff;

        Attributes = data.Attributes is not null
            ? MonsterBuffAttributes.Create(data.Attributes) : MonsterBuffAttributes.CreateEmpty();
        TriggerAttributes = data.TriggerAttributes is not null
            ? MonsterBuffAttributes.Create(data.TriggerAttributes) : MonsterBuffAttributes.CreateEmpty();
        
        DoTriggerEveryTick = data.DoTriggerEverySec.ToTicks();
        DoTriggerEverySec = data.DoTriggerEverySec;
        DoAnimationEveryTick = data.DoAnimationEverySec.ToTicks();
        AnimationTemporaryAnimatedSprite = data.AnimationTemporaryAnimatedSprites;
        TemporaryAnimatedSprites = data.TemporaryAnimatedSprites;
    }

    /// <summary>
    /// Apply this monster buff to the given <paramref name="monster"/>.
    /// </summary>
    /// <param name="monster">The monster to apply this monster buff to.</param>
    public virtual void Apply(Monster monster)
    {
        IsDurationEndHandled = false;
        monster.ApplyMonsterBuffAttributes(Attributes);
        if (TemporaryAnimatedSprites is not null)
        {
            foreach (var tas in TemporaryAnimatedSprites)
            {
                if (CombatTemporaryAnimatedSpriteDataAsset.Data.TryGetValue(tas, out var data))
                    StartTemporaryAnimatedSprite(monster, monster.currentLocation, data);
                else Log.Warn($"Unknown temporary animated sprite {tas}.");
            }
        }
        AddBuffToMonster(monster);
    }

    /// <summary>
    /// Renew this monster buff when it is already applied and <paramref name="monster"/> has another instance of this monster buff.
    /// applied.
    /// </summary>
    /// <param name="monster">The monster to which this monster buff was applied.</param>
    public virtual void Renew(Monster monster)
    {
        TicksElapsed = 0;
    }

    /// <summary>
    /// Trigger effects of this monster buff every <see cref="DoTriggerEveryTick"/> ticks.
    /// </summary>
    /// <param name="monster">The monster to which this monster buff was applied.</param>
    public virtual void Trigger(Monster monster)
    {
        monster.ApplyMonsterBuffAttributes(TriggerAttributes);
        TimesTriggered++;
    }

    /// <summary>
    /// Do monster buff's animations every <see cref="MonsterBuff.DoAnimationEveryTick"/> ticks.
    /// </summary>
    /// <param name="monster">The monster to which this monster buff was applied.</param>
    public virtual void DoAnimation(Monster monster)
    {
        if (DoAnimationEveryTick <= 0 || AnimationTemporaryAnimatedSprite is null) return;
        foreach (var tas in AnimationTemporaryAnimatedSprite)
        {
            if (CombatTemporaryAnimatedSpriteDataAsset.Data.TryGetValue(tas, out var data))
                StartTemporaryAnimatedSprite(monster, monster.currentLocation, data);
            else Log.Warn($"Unknown animation temporary animated sprite {tas}");
        }
    }

    /// <summary>
    /// End this monster buff for given <paramref name="monster"/>.
    /// </summary>
    /// <param name="monster">The monster for which this monster buff ended.</param>
    public virtual void End(Monster monster)
    {
        RemoveBuffFromMonster(monster);
        IsDurationEndHandled = true;
        monster.RemoveMonsterBuffAttributes(Attributes);
        for (var i = 0; i < TimesTriggered; i++)
        {
            monster.RemoveMonsterBuffAttributes(TriggerAttributes);
        }
    }

    /// <summary>
    /// Raised when <paramref name="monster"/> with this monster buff dies.
    /// </summary>
    /// <param name="monster">The monster with this monster buff applied.</param>
    public virtual void OnMonsterDeath(Monster monster) {}

    /// <summary>
    /// Stop this monster buff's animations once affected monster dies or this monster buff ends.
    /// </summary>
    /// <param name="monster">The monster with this monster buff applied.</param>
    /// <param name="location">The location of affected <paramref name="monster"/>.</param>
    public virtual void StopAnimating(Monster monster, GameLocation location)
    {
        foreach (var temporaryAnimatedSprite in TasList)
        {
            location.temporarySprites.Remove(temporaryAnimatedSprite);
        }
    }

    /// <summary>
    /// Handle monster buff update and return the update result.
    /// </summary>
    /// <param name="monster">The monster with this monster buff applied.</param>
    /// <param name="elapsedTicks">How many ticks was elapsed since last update.</param>
    /// <returns>The constant string value representing the monster buff update result. See <see cref="MonsterBuffUpdateConstants"/>.</returns>
    public virtual string Update(Monster monster, int elapsedTicks)
    {
        if (TicksElapsed >= DurationTicks)
        {
            if (IsDurationEndHandled) return MonsterBuffUpdateConstants.AlreadyEnded;
            End(monster);
            StopAnimating(monster, monster.currentLocation);
            return MonsterBuffUpdateConstants.JustEnded;
        }
        if (DoAnimationEveryTick > 0)
        {
            if (AnimationTicksElapsed >= DoAnimationEveryTick)
            {
                DoAnimation(monster);
                AnimationTicksElapsed = 0;
            }
            AnimationTicksElapsed += elapsedTicks;
        }
        if (DoTriggerEveryTick > 0)
        {
            if (TriggerTicksElapsed >= DoTriggerEveryTick)
            {
                Trigger(monster);
                TriggerTicksElapsed = 0;
                TicksElapsed += elapsedTicks;
                return MonsterBuffUpdateConstants.Triggered;
            }
            TriggerTicksElapsed += elapsedTicks;
        }
        TicksElapsed += elapsedTicks;
        return MonsterBuffUpdateConstants.Active;
    }

    public string GetDescription()
    {
        var desc = new StringBuilder(Description)
            .If(DurationSeconds > 0,
                value => value.OnNewLine(string.Format(
                    Helper.Translation.Get("string.monster-buff.description.duration"),
                    DurationSeconds.ToString("0.##")
                ))
            ).If(DurationSeconds is Utility.Indefinite,
                value => value.OnNewLine(Helper.Translation.Get("string.monster-buff.description.duration.indefinite"))
            ).If(DoTriggerEverySec > 0,
                value => value.OnNewLine(string.Format(
                    Helper.Translation.Get("string.monster-buff.description.trigger"),
                    DoTriggerEverySec.ToString("0.##")
                ))
            );
        return AppendDescription(desc).ToString();
    }
    
    protected virtual StringBuilder AppendDescription(StringBuilder description)
    {
        return description;
    }

    /// <summary>
    /// Add monster buff into given <paramref name="monster"/>'s modData.
    /// </summary>
    /// <param name="monster">The monster with this monster buff applied.</param>
    protected virtual void AddBuffToMonster(Monster monster)
    {
        if (!monster.modData.TryGetValue(MonsterModDataBuffsKey, out var buffsStr))
        {
            monster.modData[MonsterModDataBuffsKey] = Id;
            return;
        }
        // this is kinda eh
        var buffs = buffsStr.Split(' ');
        var index = buffs.Length;
        Array.Resize(ref buffs, buffs.Length + 1);
        buffs[index] = Id;
        monster.modData[MonsterModDataBuffsKey] = string.Join(' ', buffs);
    }

    /// <summary>
    /// Remove monster buff from given <paramref name="monster"/>'s modData.
    /// </summary>
    /// <param name="monster">The monster with this monster buff applied.</param>
    protected virtual void RemoveBuffFromMonster(Monster monster)
    {
        if (!monster.modData.TryGetValue(MonsterModDataBuffsKey, out var buffsStr))
        {
            // should be impossible but sure
            return;
        }
        // this is also eh
        var buffs = buffsStr.Split(' ').ToList();
        buffs.RemoveWhere(buffId => buffId == Id);
        monster.modData[MonsterModDataBuffsKey] = string.Join(' ', buffs);
    } 

    // todo: figure out correct placements
    protected void StartTemporaryAnimatedSprite(Monster monster, GameLocation location, CombatTemporaryAnimatedSpriteData data)
    {
        var monsterX = monster.Position.X;
        var monsterY = monster.Position.Y;
        var position = Vector2.Zero;
        switch (data.Area)
        {
            case "Top":
                if (data.SpawnType == "Random")
                {
                    position.X = Game1.random.Next((int)monsterX, (int)monsterX + monster.Sprite.getWidth() * 4);
                    position.Y = Game1.random.Next((int)monsterY, (int)monsterY + monster.Sprite.getHeight() * 2);
                }
                //else position = monster.GetApproximatePositionOnTop();
                else position = monster.Position;
                break;
            case "Bottom":
                if (data.SpawnType == "Random")
                {
                    position.X = Game1.random.Next((int)monsterX, (int)monsterX + monster.Sprite.getWidth() * 4);
                    position.Y = Game1.random.Next((int)monsterY + monster.Sprite.getHeight() * 2,
                        (int)monsterY + monster.Sprite.getHeight() * 4);
                }
                //else position = monster.GetApproximatePositionOnBottom();
                else position = new Vector2(monster.Position.X, monster.Position.Y + monster.Sprite.getHeight() * 4);
                break;
            case "Full":
                if (data.SpawnType == "Random")
                {
                    position.X = Game1.random.Next((int)monsterX, (int)monsterX + monster.Sprite.getWidth() * 4);
                    position.Y = Game1.random.Next((int)monsterY, (int)monsterY + monster.Sprite.getHeight() * 4);
                }
                else position = monster.Position;
                break;
            default:
                position = monster.Position;
                break;
        }
        var tas = data.Attached
            ? AttachedTextureTemporaryAnimatedSprite.FromData(data, position, monster)
            : TextureTemporaryAnimatedSprite.FromData(data, position);
        if (data.Movement is not null)
        {
            var time = data.Interval / 1000 * data.Frames * data.Loops * 64;
            var motion = data.Movement switch
            {
                "Down" => new Vector2(0f, -(monsterY + monster.Sprite.getHeight() - position.Y) / time),
                "Up" => new Vector2(0f, (monsterY + monster.Sprite.getHeight() - position.Y) / time),
                "Right" => new Vector2((monsterX + monster.Sprite.getWidth() - position.X) / time, 0f),
                "Left" => new Vector2(-(monsterX + monster.Sprite.getWidth() - position.X), 0f),
                _ => Vector2.Zero
            };
            tas.motion = motion;
        }
        TasList.Add(tas);
        location.temporarySprites.Add(tas);
    }

    /// <summary>
    /// Create <see cref="MonsterBuff"/> instance based on given <paramref name="buffId"/>.
    /// </summary>
    /// <param name="buffId">The ID of monster buff to create.</param>
    /// <param name="durationSecondsOverride">The overriding duration of monster buff, if any.</param>
    /// <returns>The created instance of monster buff.</returns>
    /// <exception cref="ArgumentException">Unknown monster buff ID.</exception>
    public static MonsterBuff Create(string buffId, float durationSecondsOverride = 0)
    {
        if (!MonsterBuffDataAsset.Data.TryGetValue(buffId, out var data))
            throw new ArgumentException($"Unknown monster buff ID: '{buffId}'");
        if (CustomDataMonsterBuffFactories.TryGetValue(buffId, out var dataFactory))
            return dataFactory(data);
        var buff = data.Type switch
        {
            StackableMonsterBuff.StackableMonsterBuffType => StackableMonsterBuff.Create(buffId, data),
            _ => new MonsterBuff(buffId, data)
        };
        if (durationSecondsOverride > 0) buff.DurationTicks = durationSecondsOverride.ToTicks();
        return buff;
    }
    
    private static readonly Dictionary<string, Func<MonsterBuffData, MonsterBuff>> CustomDataMonsterBuffFactories = new ();
    
    public static void RegisterCustom(string abilityId, Func<MonsterBuffData, MonsterBuff> factory)
    {
        CustomDataMonsterBuffFactories[abilityId] = factory;
    }
}
