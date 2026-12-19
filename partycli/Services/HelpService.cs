using CLI.Abstracions;
using System.Collections.Generic;
using System.Linq;

namespace partycli.Services
{
    public class HelpService : IHelpService
    {
        private readonly IConsoleService _console;

        public HelpService(IConsoleService console)
        {
            _console = console;
        }

        public void ShowHelp(IReadOnlyDictionary<string, ICommand> commands, string commandName = null)
        {
            if (!string.IsNullOrWhiteSpace(commandName))
            {
                if (commands.TryGetValue(commandName, out var command))
                    ShowCommandHelp(command);
                else
                    ShowUnknownCommand(commandName);

                return;
            }

            _console.WriteLine("Available commands:");
            _console.WriteLine(string.Empty);

            foreach (var command in commands.Values.OrderBy(c => c.Name))
            {
                _console.WriteLine(
                    $"  {command.Name,-20} {command.Description}");
            }

            _console.WriteLine($"  {"help",-20} Displays available commands.");
            _console.WriteLine($"  {"exit",-20} Exits the application.");

            _console.WriteLine(string.Empty);
            _console.WriteLine("Use 'help <command>' for more information.");
        }

        public void ShowCommandHelp(ICommand command)
        {
            _console.WriteLine(command.Description);
            _console.WriteLine(string.Empty);

            _console.WriteLine("Usage:");
            _console.WriteLine($"  {command.Usage}");
            _console.WriteLine(string.Empty);

            _console.WriteLine("Examples:");

            foreach (var example in command.Examples)
            {
                _console.WriteLine($"  {example}");
            }
        }

        public void ShowUnknownCommand(string commandName)
        {
            _console.WriteLine($"Unknown command: {commandName}");
            _console.WriteLine("Use 'help' to see available commands.");
        }
    }
}
