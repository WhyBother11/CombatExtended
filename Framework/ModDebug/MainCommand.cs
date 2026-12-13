using System.Reflection;
using CombatExtended.Framework.ModDebug.Commands;
using CombatExtended.Framework.Util;

namespace CombatExtended.Framework.ModDebug;

[Registrable]
[Command]
public class MainCommand : ICommandAware, ICommand
{
    #nullable disable
    private static MainCommand Instance { get; set; }
    #nullable enable

    public string Name => "wb11.ce";
    
    public string Documentation =>
        $@"
The general point of entry for CombatExtended console commands.

Usage: wb11.ce <command> [args]

- command: the command to execute. {_eligibleCommands} Use 'help' to get more information on each command.
- args: the arguments for the <command>. Varies by the command.                                  
        ";

    private string _eligibleCommands = "Can be one of: 'overlay', 'help'.";
    
    public Dictionary<string, ICommand> Commands { get; set; }
    
    public MainCommand(Dictionary<string, ICommand> commands)
    {
        Commands = commands;
    }

    public void Execute(string command, string[] args)
    {
        if (args.Length is 0)
        {
            Log.Info("Incorrect usage. 'wb11.ce' documentation: ");
            Log.Info(Documentation);
            return;
        }
        if (Commands.TryGetValue(args[0], out var subCommand))
        {
            var subCommandArgs = args.Skip(1).ToArray();
            subCommand.Execute(subCommand.Name, subCommandArgs);
        } else
        {
            Log.Error($"Unknown command: '{args[0]}'.");
            Log.Error(_eligibleCommands);
        }
    }


    public static void Register()
    {
        var dict = new Dictionary<string, ICommand>();
        var commands = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t.IsDefined(typeof(Command)))
            .Select(t =>
            {
                var isCommand = typeof(ICommand).IsAssignableFrom(t);
                if (typeof(ICommandAware).IsAssignableFrom(t) && isCommand)
                {
                    return t
                        .GetConstructor(new[] { typeof(Dictionary<string, ICommand>) })
                        ?.Invoke(new object[] { dict });
                }
                if (isCommand) 
                    return t.GetConstructor(Array.Empty<Type>())?.Invoke(Array.Empty<object>());
                return null;
            }).OfType<ICommand>();
        foreach (var command in commands)
        {
            dict[command.Name] = command;
        }
        Instance = (MainCommand)dict["wb11.ce"];
        Helper.ConsoleCommands.Add("wb11.ce", Instance.Documentation, Instance.Execute);
    }
}
