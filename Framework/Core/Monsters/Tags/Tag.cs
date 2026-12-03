using System.Diagnostics.CodeAnalysis;
using CombatExtended.Framework.Core.Damage;
using CombatExtended.Framework.Data;
using CombatExtended.Framework.Data.Monsters;
using StardewValley;
using StardewValley.Monsters;
using StardewValley.TokenizableStrings;

namespace CombatExtended.Framework.Core.Monsters.Tags;

/// <summary>
/// The monster tag class to classify them and apply resistances based on them.
/// </summary>
public class Tag
{
    /// <summary>
    /// The unique ID for this tag.
    /// </summary>
    public string Id { get; set; } = "";

    /// <summary>
    /// The priority of this tag.
    /// <remarks>Tags with lesser priority will be applied first, allowing to override them for other tags.</remarks>
    /// </summary>
    public int Priority { get; set; } = -9999;
    
    /// <summary>
    /// The display name of this tag, if any.
    /// </summary>
    public string? DisplayName { get; set; }

    /// <summary>
    /// The resulting <see cref="CombinedResistance"/> that should be applied with this tag./>
    /// </summary>
    public CombinedResistance Resistance { get; set; } = new (new Dictionary<string, Resistance>());
    
    public static List<Tag> GetTags(Monster monster)
    {
        return GetTags(monster.Name);
    }

    public static List<Tag> GetTags(string monsterName)
    {
        if (!MonsterExtensionDataAsset.Data.ContainsKey(monsterName) || MonsterExtensionDataAsset.Data[monsterName].Tags == null)
            return new List<Tag>();
        var tags = ArgUtility.SplitBySpace(MonsterExtensionDataAsset.Tags[monsterName]);
        return tags
            .Select(id =>
            {
                if (string.IsNullOrEmpty(id)) return null;
                var res = GetTag(id);
                if (res == null)
                {
                    Log.Warn($"Unknown tag {id} for {monsterName} was ignored");
                }
                return res;
            })
            .OfType<Tag>()
            .ToList();
    }
    
    public static bool TryGetTags(string monsterId, [NotNullWhen(true)] out List<Tag>? tags)
    {
        if (!MonsterExtensionDataAsset.Data.ContainsKey(monsterId) || MonsterExtensionDataAsset.Data[monsterId].Tags == null)
        {
            tags = null;
            return false;
        }

        tags = GetTags(monsterId);
        return true;
    }
    
    private static Tag? GetTag(string id)
    {
        if (TagDataAsset.Data.TryGetValue(id, out var tagData))
        {
            return MapToTag(tagData);
        }
        return null;
    }

    public static Tag MapToTag(TagData tagData)
    {
        var tag = new Tag { Id = tagData.Id, Resistance = CombinedResistance.FromTag(tagData) };
        if (int.TryParse(tagData.Priority, out var priority)) tag.Priority = priority;
        if (tagData.DisplayName is not null)
            tag.DisplayName = TokenParser.ParseText(tagData.DisplayName);
        return tag;
    }
}