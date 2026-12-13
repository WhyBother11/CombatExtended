namespace CombatExtended.Framework.ModDebug.Commands;

public interface ICommandAware
{
    public Dictionary<string, ICommand> Commands { get; set; }
}
