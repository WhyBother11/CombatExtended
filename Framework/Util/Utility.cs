using System.Diagnostics.CodeAnalysis;
using System.Reflection.Emit;
using System.Text;
using CombatExtended.Framework.Core.Buffs;
using CombatExtended.Framework.Core.Monsters;
using CombatExtended.Framework.Core.Monsters.Buffs;
using CombatExtended.Framework.Data;
using CombatExtended.Framework.TriggersActionsGSQ.Tokenizables;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using HarmonyLib;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.GameData.Buffs;
using StardewValley.Monsters;
using StardewValley.TokenizableStrings;
using StardewValley.Tools;
using StardewValley.Triggers;

namespace CombatExtended.Framework.Util;

public static class Utility
{
    
    private static Texture2D? _cursorsTexture;
    private static Texture2D CursorsTexture => _cursorsTexture ??= 
        Helper.GameContent.Load<Texture2D>(Path.Combine("LooseSprites", "Cursors"));
    
    private static Texture2D? _modCursorsTexture;
    public static Texture2D ModCursorsTexture => _modCursorsTexture ??=
        Helper.ModContent.Load<Texture2D>("assets/cursors.png");
    
    public const int DigitWidth = 5;
    public const int DigitHeight = 7;
    
    public const int Indefinite = -2;
    
    /// <summary>
    /// Find the closest monster to given <paramref name="tileFrom"/> in given <paramref name="radius"/> in tiles, ignoring <paramref name="from"/> if provided.
    /// </summary>
    /// <param name="loc">The monster location.</param>
    /// <param name="tileFrom">The tile to search relative to.</param>
    /// <param name="radius">The radius of search.</param>
    /// <param name="closest">The closest monster, if any.</param>
    /// <param name="from">The monster from whom search should be initiated, if present.</param>
    /// <returns>Whether any <paramref name="closest"/> was found in <paramref name="radius"/>.</returns>
    public static bool TryFindClosestMonster(GameLocation loc, Vector2 tileFrom, float radius, 
        [MaybeNullWhen(false)] out Monster closest, Monster? from = null)
    {
        var monsters = loc.characters.OfType<Monster>();
        closest = null;
        var distance = float.MaxValue;
        foreach (var monster in monsters)
        {
            if (monster == from) continue;
            var monsterTile = monster.Tile;
            var distanceSquared = (monsterTile.X - tileFrom.X) * (monsterTile.X - tileFrom.X) + 
                                         (monsterTile.Y - tileFrom.Y) * (monsterTile.Y - tileFrom.Y);
            if (distanceSquared < distance && distanceSquared < radius * radius)
            {
                closest = monster;
                distance = distanceSquared;
            }
        }

        return closest is not null;
    }

    /// <summary>
    /// Convert given <paramref name="sec"/> seconds to milliseconds.
    /// </summary>
    /// <param name="sec">Seconds amount.</param>
    /// <returns>Milliseconds amount.</returns>
    public static int ToMilliseconds(this float sec)
    {
        return (int) (sec * 1000);
    }
    
    /// <summary>
    /// Convert given <paramref name="sec"/> seconds to milliseconds.
    /// </summary>
    /// <param name="sec">Seconds amount.</param>
    /// <returns>Milliseconds amount.</returns>
    public static int ToMilliseconds(this int sec)
    {
        return sec * 1000;
    }

    public static int ToTicks(this int sec)
    {
        return sec * 60;
    }
    
    /// <summary>
    /// Convert given <paramref name="sec"/> seconds to ticks equivalent.
    /// </summary>
    /// <param name="sec">Seconds amount.</param>
    /// <returns>Ticks amount.</returns>
    public static int ToTicks(this float sec)
    {
        return (int) (sec * 60);
    }

    public static int MillisToTicks(this int millis)
    {
        return (millis / 1000f).ToTicks();
    }

    public static float MillisToSec(this int millis)
    {
        return millis / 1000f;
    }

    /// <summary>
    /// Check if any button combination in <paramref name="keybinds"/> equals given <paramref name="buttons"/>, ignoring
    /// order of pressed buttons.
    /// </summary>
    /// <param name="keybinds">The keybinds.</param>
    /// <param name="buttons">The pressed buttons.</param>
    /// <returns>Whether <paramref name="buttons"/> are included in <paramref name="keybinds"/>.</returns>
    public static bool AnyEquals(this KeybindList keybinds, List<SButton> buttons)
    {
        return keybinds.AnyEquals(buttons.ToArray());
    }
    
    /// <summary>
    /// Check if any button combination in <paramref name="keybinds"/> equals given <paramref name="buttons"/>, ignoring
    /// order of pressed buttons.
    /// </summary>
    /// <param name="keybinds">The keybinds.</param>
    /// <param name="buttons">The pressed buttons.</param>
    /// <returns>Whether <paramref name="buttons"/> are included in <paramref name="keybinds"/>.</returns>
    public static bool AnyEquals(this KeybindList keybinds, params SButton[] buttons)
    {
        foreach (var keybind in keybinds.Keybinds)
        {
            if (keybind.Buttons.ToHashSet().SequenceEqual(buttons))
            {
                return true;
            }
        }
        return false;
    }
    
    /// <summary>
    /// Execute <paramref name="action"/>, catching <typeparam name="T"></typeparam> exceptions and printing exception message into <paramref name="log"/>, using WARN level.
    /// </summary>
    /// <param name="log"><see cref="ModLog"/> instance.</param>
    /// <param name="action">Action to execute.</param>
    /// <typeparam name="T">Exception type that should be caught.</typeparam>
    public static void TryWithWarning<T>(ModLog log, Action action) where T : Exception
    {
        try
        {
            action();
        }
        catch (T e)
        {
            log.Warn(e.Message);
        }
    }
    
    /// <summary>
    /// Execute <paramref name="action"/>, catching <typeparam name="T"></typeparam> exceptions and printing <paramref name="warning"/> into <paramref name="log"/>, using WARN level.
    /// </summary>
    /// <param name="log"><see cref="ModLog"/> instance.</param>
    /// <param name="action">Action to execute.</param>
    /// <param name="warning">Warning to be logged.</param>
    /// <typeparam name="T">Exception type that should be caught.</typeparam>
    public static void TryWithWarning<T>(ModLog log, Action action, string warning) where T : Exception
    {
        try
        {
            action();
        }
        catch (T)
        {
            log.Warn(warning);
        }
    }
    
    /// <summary>
    /// Raise monster buff trigger for local player.
    /// </summary>
    /// <param name="trigger">The monster buff trigger to raise.</param>
    /// <param name="buffId">The monster buff for which to raise trigger.</param>
    /// <param name="monster">The monster for which to raise trigger.</param>
    /// <param name="loc">The location for which to raise trigger.</param>
    public static void RaiseMonsterBuffTrigger(string trigger, string buffId, Monster monster, GameLocation loc)
    {
        var item = ItemRegistry.Create("(O)168");
        var buff = MonsterBuff.Create(buffId);
        item.PackMonsterInfo(monster);
        item.PackMonsterBuffInfo(buff);
        TriggerActionManager.Raise(
            trigger: trigger,
            triggerArgs: new object[] { monster },
            location: loc,
            player: Game1.player,
            targetItem: item
        );
    }

    /// <summary>
    /// Raise <see cref="Triggers.MonsterDied"/> for local player./>
    /// </summary>
    /// <param name="monster">The monster for which to raise trigger.</param>
    /// <param name="loc">The location for which to raise trigger.</param>
    public static void RaiseMonsterDeathTrigger(Monster monster, GameLocation loc)
    {
        var item = ItemRegistry.Create("(O)168");
        item.PackMonsterInfo(monster);
        TriggerActionManager.Raise(
            trigger: Triggers.MonsterDied,
            triggerArgs: new object[] { monster },
            location: loc,
            player: Game1.player,
            targetItem: item
        );
    }

    public static void RaiseEffectAreaTrigger(string trigger, GameLocation loc, Monster? monster = null)
    {
        
    }
    
    /// <summary>
    /// Try to find monster with given <paramref name="monsterId"/> on <paramref name="loc"/>.
    /// </summary>
    /// <param name="monsterId">The monster to match with ones from modData.</param>
    /// <param name="loc">The location where monster should be searched.</param>
    /// <param name="monster">The found monster, if any.</param>
    /// <returns>Whether monster with given id was found.</returns>
    public static bool TryFindMonster(string monsterId, string loc, [MaybeNullWhen(false)] out Monster monster)
    {
        var location = Game1.getLocationFromName(loc);
        var result = location.characters.OfType<Monster>().FirstOrDefault(m => 
            m.modData.TryGetValue("Id".PrependId(), out var id) && id == monsterId);
        if (result is not null)
        {
            monster = result;
            return true;
        }

        monster = null;
        return false;
    }

    public static string GetCharacterId(this Character character)
    {
        return character switch
        {
            Monster monster => monster.modData.GetValueOrDefault("Id".PrependId()) ??
                                          $"{Game1.player.UniqueMultiplayerID}_{MonsterExtensionEnabler.GetNextMonsterId()}",
            Farmer farmer => farmer.UniqueMultiplayerID.ToString(),
            _ => throw new ArgumentException($"Character has unsupported type {character.GetType()}")
        };
    }
    
    public static string GetCharacterType(this Character character)
    {
        return character switch
        {
            Monster => "monster",
            Farmer => "player",
            _ => throw new ArgumentException($"Character has unsupported type {character.GetType()}")
        };
    }

    /// <summary>
    /// Just for personal use, write IL instructions into <paramref name="path"/>.
    /// </summary>
    /// <param name="matcher"></param>
    /// <param name="path"></param>
    public static void FileIL(this CodeMatcher matcher, string path = "/desktop/test.txt")
    {
        foreach (var codeInstruction in matcher.Instructions())
        {
            File.AppendAllText(path, codeInstruction + "\n");
        }
    }

    /// <summary>
    /// Match argument or local variable index of operand when matching instructions, so they are matched independently of
    /// index type used in operand.
    /// </summary>
    /// <param name="codeInstruction">The code instructions whose index should be checked.</param>
    /// <param name="index">The index to be matched against.</param>
    /// <returns>Whether code instruction has <paramref name="index"/>.</returns>
    /// <exception cref="ArgumentException">Unsupported type of operand.</exception>
    public static bool MatchByIndex(this CodeInstruction codeInstruction, int index)
    {
        if (codeInstruction.operand is int idx) return idx == index;
        if (codeInstruction.operand is byte bIdx) return bIdx == (byte) index;
        if (codeInstruction.operand is LocalBuilder lb) return lb.LocalIndex == index;
        throw new ArgumentException($"Operand {codeInstruction.operand.GetType()} is not supported");
    }

    /// <summary>
    /// Randomise a semi-random float between <paramref name="min"/> and <paramref name="max"/> inclusively.
    /// Essentially splits difference between them into 100 equal segments and chooses a random number of subsequent segments to add to minimum.
    /// </summary>
    /// <param name="min">The minimum possible value.</param>
    /// <param name="max">The maximum possible value.</param>
    /// <param name="r">The <see cref="Random"/> to use.</param>
    /// <returns>A random float number between provided numbers.</returns>
    public static float InclusiveFloatSemiRandom(float min, float max, Random r)
    {
        var diff = max - min;
        var random = r.Next(0, 101);
        var delta = diff / 100;
        return MathF.Min(max, min + delta * random);
    }

    /// <summary>
    /// Try to get player's current weapon, if any.
    /// </summary>
    /// <param name="weapon">Player current weapon, if any.</param>
    /// <returns>Whether player's active item is a weapon.</returns>
    public static bool TryGetCurrentWeapon([MaybeNullWhen(false)] out MeleeWeapon weapon)
    {
        if (Game1.player.ActiveItem is MeleeWeapon activeWeapon)
        {
            weapon = activeWeapon;
            return true;
        }
        weapon = null;
        return false;
    }

    /// <summary>
    /// Prepend mod id and <c>_</c> delimiter to given <paramref name="str"/>.
    /// </summary>
    /// <param name="str">String to prepend id to.</param>
    /// <returns><paramref name="str"/> with prepended mod id.</returns>
    public static string PrependId(this string str) => str.Prepend($"{Id}_");
    
    /// <summary>
    /// Prepend given <paramref name="prefix"/> to given <paramref name="str"/>.
    /// </summary>
    /// <param name="str">String to prepend prefix to.</param>
    /// <param name="prefix">Prefix to prepend.</param>
    /// <returns><paramref name="str"/> with prepended prefix.</returns>
    public static string Prepend(this string str, string prefix) => $"{prefix}{str}";

    public static void AddExtraBuffEffects(this Buff buff, ExtraBuffAttributesData data)
    {
        BuffExtensionEnabler.AddArmourClass(buff, (int) data.ArmorClass);
        BuffExtensionEnabler.AddFlatCritChance(buff, data.FlatCriticalChance);
        BuffExtensionEnabler.AddFlatCritMult(buff, data.FlatCriticalMultiplier);
    }

    /// <summary>
    /// Execute given <paramref name="action"/> and log error if run unsuccessfully.
    /// </summary>
    /// <param name="action">The trigger action to run.</param>
    /// <param name="from">On behalf of what data was <paramref name="action"/> run, used in logging.</param>
    public static void RunAndLogAction(string action, string from)
    {
        if (!TriggerActionManager.TryRunAction(action, out var error, out var exception))
            Log.Error($"Failed to run action {action} from {from}: {error}'", exception);
    }
    
    /// <summary>
    /// Check that the <paramref name="value"/> is considered indefinite (that is, equal to <c>-2</c>). If it is not,
    /// modify it.
    /// </summary>
    /// <param name="value">The value to check.</param>
    /// <param name="modify">The function to modify value.</param>
    /// <returns><see cref="int.MaxValue"/> if <paramref name="value"/> is <c>-2</c>, otherwise it modified.</returns>
    public static int CheckIfIndefiniteAndModify<T>(this T value, Func<T, int> modify)
    {
        return value is Indefinite ? int.MaxValue : modify(value);
    }

    public static void ForEachBuffAttribute(this BuffAttributesData data, Action<BuffType, float> action)
    {
        action(BuffType.Attack, data.Attack);
        action(BuffType.AttackMultiplier, data.AttackMultiplier);
        action(BuffType.CombatLevel, data.CombatLevel);
        action(BuffType.CriticalChanceMultiplier, data.CriticalChanceMultiplier);
        action(BuffType.CriticalPowerMultiplier, data.CriticalPowerMultiplier);
        action(BuffType.Defense, data.Defense);
        action(BuffType.FarmingLevel, data.FarmingLevel);
        action(BuffType.FishingLevel, data.FishingLevel);
        action(BuffType.Immunity, data.Immunity);
        action(BuffType.KnockbackMultiplier, data.KnockbackMultiplier);
        action(BuffType.LuckLevel, data.LuckLevel);
        action(BuffType.MagneticRadius, data.MagneticRadius);
        action(BuffType.MaxStamina, data.MaxStamina);
        action(BuffType.MiningLevel, data.MiningLevel);
        action(BuffType.Speed, data.Speed);
        action(BuffType.WeaponPrecisionMultiplier, data.WeaponPrecisionMultiplier);
        action(BuffType.WeaponSpeedMultiplier, data.WeaponSpeedMultiplier);
    }
    
    public static void ForEachBuffAttribute(this ExtraBuffAttributesData data, Action<BuffType, float> action)
    {
        action(BuffType.ArmourClass, data.ArmorClass);
        action(BuffType.FlatCritChanceMultiplier, data.FlatCriticalChance);
        action(BuffType.FlatCritPowerMultiplier, data.FlatCriticalMultiplier);
    }

    public static void DrawNumber(this SpriteBatch batch, char number, Vector2 position, float scale)
    {
        var num = int.Parse(number.ToString());
        batch.Draw(
            texture: CursorsTexture,
            position: position,
            sourceRectangle: new Rectangle(368 + num * DigitWidth, 56, DigitWidth, DigitHeight),
            scale: scale
        );
    }

    /// <summary>
    /// Utility call to <see cref="SpriteBatch.Draw(Texture2D, Vector2, Rectangle?, Color, float, Vector2, float, SpriteEffects, float"/> with most arguments with default values.
    /// </summary>
    /// <param name="batch">Sprite batch that should be drawn upon.</param>
    /// <param name="texture">See aforementioned method.</param>
    /// <param name="position">See aforementioned method.</param>
    /// <param name="sourceRectangle">See aforementioned method.</param>
    /// <param name="color">See aforementioned method.</param>
    /// <param name="rotation">See aforementioned method.</param>
    /// <param name="origin">See aforementioned method.</param>
    /// <param name="scale">See aforementioned method.</param>
    /// <param name="effects">See aforementioned method.</param>
    /// <param name="layerDepth">See aforementioned method.</param>
    public static void Draw(
        this SpriteBatch batch,
        Texture2D texture,
        Vector2 position,
        Rectangle? sourceRectangle,
        Color? color = null,
        float rotation = 0f,
        Vector2? origin = null,
        float scale = 1f,
        SpriteEffects? effects = null,
        float layerDepth = 1f)
    {
        batch.Draw(
            texture,
            position,
            sourceRectangle,
            color ?? Color.White,
            rotation,
            origin ?? Vector2.Zero,
            scale,
            effects ?? SpriteEffects.None,
            layerDepth);
    }

    /// <summary>
    /// Utility call to <see cref="SpriteBatch.Draw(Texture2D, Vector2, Rectangle?, Color, float, Vector2, Vector2, SpriteEffects, float"/> with most arguments with default values.
    /// </summary>
    /// <param name="batch">Sprite batch that should be drawn upon.</param>
    /// <param name="texture">See aforementioned method.</param>
    /// <param name="position">See aforementioned method.</param>
    /// <param name="sourceRectangle">See aforementioned method.</param>
    /// <param name="color">See aforementioned method.</param>
    /// <param name="rotation">See aforementioned method.</param>
    /// <param name="origin">See aforementioned method.</param>
    /// <param name="scale">See aforementioned method.</param>
    /// <param name="effects">See aforementioned method.</param>
    /// <param name="layerDepth">See aforementioned method.</param>
    public static void Draw(
        this SpriteBatch batch,
        Texture2D texture,
        Vector2 position,
        Rectangle? sourceRectangle,
        Color? color = null,
        float rotation = 0f,
        Vector2? origin = null,
        Vector2? scale = null,
        SpriteEffects? effects = null,
        float layerDepth = 1f)
    {
        batch.Draw(
            texture,
            position,
            sourceRectangle,
            color ?? Color.White,
            rotation,
            origin ?? Vector2.Zero,
            scale ?? Vector2.One,
            effects ?? SpriteEffects.None,
            layerDepth);
    }

    public static Color? GetColor(string rgb)
    {
        try
        {
            var rgbArray = ArgUtility.SplitBySpace(rgb);
            return new Color(
                byte.Parse(rgbArray[0]), byte.Parse(rgbArray[1]), byte.Parse(rgbArray[2])
            );
        }
        catch (Exception e) when (e is FormatException or OverflowException or IndexOutOfRangeException)
        {
            return null;
        }
    }

    public static void GetTokenizableValues(Monster monster, string tokenizedMin, string tokenizedMax, out int min, out int max)
    {
        var item = ItemRegistry.Create("(O)168");
        item.PackMonsterInfo(monster);
        var context = new ContextTokenContext(Game1.player, item);
        var minValueStr = ContextTokenParser.Resolve(tokenizedMin, context);
        min = (int)float.Parse(TokenParser.ParseText(minValueStr));
        var maxValueStr = ContextTokenParser.Resolve(tokenizedMax, context);
        max = (int)float.Parse(TokenParser.ParseText(maxValueStr));
    }

    public static StringBuilder OnNewLine(this StringBuilder sb, string text) => sb.AppendLine().Append(text);

    /// <summary>
    /// If <paramref name="condition"/> is <c>true</c>, replace given <paramref name="value"/> with <paramref name="resultFactory"/> result.
    /// </summary>
    /// <param name="value">The value to conditionally replace.</param>
    /// <param name="condition">The condition to replace given value.</param>
    /// <param name="resultFactory">The factory for replace value, receives <paramref name="value"/> and returns modified value.</param>
    /// <typeparam name="T">The type of value to replace.</typeparam>
    /// <returns><paramref name="resultFactory"/> result if <paramref name="condition"/> is satisfied, <paramref name="value"/> otherwise.</returns>
    public static T If<T>(this T value, bool condition, Func<T, T> resultFactory)
    {
        return condition ? resultFactory(value) : value;
    }

    public static bool TryFind<T>(this IEnumerable<T> enumerable, Func<T, bool> predicate, [MaybeNullWhen(false)]out T result)
    {
        foreach (var value in enumerable)
        {
            if (predicate.Invoke(value))
            {
                result = value;
                return true;
            }
        }
        result = default;
        return false;
    }
}
