using StardewValley;
using StardewValley.Monsters;

namespace CombatExtended.Framework.Managers.MonsterBuffs;

/// <summary>
/// Manager to handle monster buffs.
/// </summary>
public interface IMonsterBuffManager
{
    /// <summary>
    /// Register manager for event handling.
    /// </summary>
    public void Register();
    
    /// <summary>
    /// Stop this manager's event handling.
    /// </summary>
    public void Unregister();

    /// <summary>
    /// Apply given <paramref name="buffId"/> to <paramref name="monster"/> on behalf of <paramref name="applier"/>, if any.
    /// </summary>
    /// <param name="monster">The monster to apply buff to.</param>
    /// <param name="loc">The monster location.</param>
    /// <param name="buffId">ID of monster buff to be applied.</param>
    /// <param name="applier">Who applied <paramref name="buffId"/> (<c>player</c> or <c>monster</c>).</param>
    /// <param name="applierId">ID of whoever applied <paramref name="buffId"/>.</param>
    public void ApplyBuff(Monster monster, GameLocation loc, string buffId, string? applier = null, string? applierId = null);

    /// <summary>
    /// Remove given <paramref name="buffId"/> from <paramref name="monster"/>.
    /// </summary>
    /// <param name="monster">The monster to remove monster buff from.</param>
    /// <param name="loc">The monster location.</param>
    /// <param name="buffId">ID of monster buff to be removed.</param>
    public void RemoveBuff(Monster monster, GameLocation loc, string buffId);
}
