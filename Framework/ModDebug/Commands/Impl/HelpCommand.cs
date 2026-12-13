using CombatExtended.Framework.Util;
using StardewValley;

namespace CombatExtended.Framework.ModDebug.Commands.Impl;

[Command]
public class HelpCommand : ICommandAware, ICommand
{
    public string Documentation =>
        @"
Display detailed information on each CombatExtended command. 

Usage: wb11.ce help <command>

- command: the command whose detailed information should be displayed.
        ";

    public string Name => "help";

    public Dictionary<string, ICommand> Commands { get; set; }

    public HelpCommand(Dictionary<string, ICommand> commands)
    {
        Commands = commands;
    }

    public void Execute(string command, string[] args)
    {
        if (!ArgUtility.TryGet(args, 0, out var argCommand, out var error))
        {
            Log.Error(error);
            return;
        }
        if (Commands.TryGetValue(argCommand, out var subCommand))
        {
            Log.Info(subCommand.Documentation);
        } else Log.Error($"Unknown command: '{args[0]}'.");
    }
}
