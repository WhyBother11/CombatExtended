namespace CombatExtended.Framework.ModDebug.Commands;

public interface ICommand
{
    public string Documentation { get; }
    
    public string Name { get; }
    
    public void Execute(string command, string[] args);
}
