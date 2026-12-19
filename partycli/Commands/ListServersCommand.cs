using CLI.Abstracions;
using Core.Abstractions.Services;
using Domain.Models;
using Microsoft.Extensions.Logging;
using partycli.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace partycli.Commands
{
    public class ListServersCommand : BaseCommand
    {
        public override string Name => "server_list";
        public override string Description => "To get and save all servers";
        public override string Usage => "server_list [--country <name>] [--protocol <name>] [--local]";
        public override IEnumerable<string> Examples => new List<string> { "server_list", "server_list --country france", "server_list --protocol TCP", "server_list --local" };
        protected override IEnumerable<string> SupportedOptions => new List<string> { "--country", "--protocol", "--local" };
        protected override IEnumerable<string> SupportedFlags => new List<string> { "--local" };
        protected new readonly ILogger<ListServersCommand> _logger;
        private readonly IConsoleService _consoleService;
        private readonly IListServersService _listServersService;
        private readonly IStateService _stateService;

        public ListServersCommand(
            IConsoleService consoleService, 
            IListServersService listServersService,
            IStateService stateService,
            ILogger<ListServersCommand> logger) : base(logger)
        {
            _consoleService = consoleService;
            _listServersService = listServersService;
            _stateService = stateService;
            _logger = logger;
        }

        protected override async Task ExecuteCoreAsync(string[] args, CancellationToken cancellationToken = default)
        {
            var state = await _stateService.GetState();

            if (state != Domain.Enums.State.ServerList)
            {
                _consoleService.WriteLine("CLI must be on server list state to execute this command.");
                _logger.LogWarning("CLI is not in the correct state to execute ListServersCommand. Current state: {state}", state);
                return;
            }

            var country = CommandHelper.GetOption(args, "--country");
            var protocol = CommandHelper.GetOption(args, "--protocol");
            var local = args.Contains("--local", StringComparer.OrdinalIgnoreCase);

            var parameters = new ServerParameters(country, protocol);
            var servers = await _listServersService.GetServersListAsync(parameters, local, cancellationToken);
            _consoleService.DisplayServerList(servers);
        }
    }
}
