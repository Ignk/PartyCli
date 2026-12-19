using CLI.Abstracions;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace partycli
{
    public class CommandDispatcher : ICommandDispatcher
    {
        private readonly Dictionary<string, ICommand> _commands;
        private readonly IHelpService _helpService;
        private readonly IConsoleService _consoleService;
        private readonly ILogger<CommandDispatcher> _logger;

        public CommandDispatcher(
            IEnumerable<ICommand> commands, 
            IHelpService helpService, 
            IConsoleService consoleService,
            ILogger<CommandDispatcher> logger)
        {
            _commands = commands.ToDictionary(command => command.Name, StringComparer.OrdinalIgnoreCase);
            _helpService = helpService;
            _consoleService = consoleService;
            _logger = logger;
        }

        public async Task ExecuteAsync(string[] args, CancellationToken cancellationToken = default)
        {
            try
            {
                await ExecuteCommandAsync(args, cancellationToken);
            }
            catch (ArgumentException ex)
            {
                _consoleService.WriteLine($"Invalid argument: {ex.Message}");
                _logger.LogError(ex, "An error occurred while executing the command with arguments: {args}", string.Join(" ", args));
            }
            catch (OperationCanceledException)
                 when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _consoleService.WriteLine($"An error occurred while executing the command.");
                _logger.LogError(ex, "An error occurred while executing the command with arguments: {args}", string.Join(" ", args));
            }
        }

        private async Task ExecuteCommandAsync(string[] args, CancellationToken cancellationToken)
        {
            if (args.Length == 0 || args[0].Equals("help", StringComparison.OrdinalIgnoreCase))
            {
                _helpService.ShowHelp(_commands, args.ElementAtOrDefault(1));
                return;
            }

            if (!_commands.TryGetValue(args[0], out var command))
            {
                _helpService.ShowUnknownCommand(args[0]);
                return;
            }

            if (args.Skip(1).Contains("--help"))
            {
                _helpService.ShowCommandHelp(command);
                return;
            }

            await command.ExecuteAsync(args.Skip(1).ToArray(), cancellationToken);
        }
    }

}