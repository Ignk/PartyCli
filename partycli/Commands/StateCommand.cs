using CLI.Abstracions;
using Core.Abstractions.Services;
using Core.Mappers;
using Microsoft.Extensions.Logging;
using partycli.Helpers;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace partycli.Commands
{
    public class StateCommand : BaseCommand
    {
        public override string Name => "state";
        public override string Description => "To get or set the state of CLI";
        public override string Usage => "state [--set <state_name>] ";
        public override IEnumerable<string> Examples => new List<string> { "state", "state --set none", "state --set server_list", "state --set config" };
        protected override IEnumerable<string> SupportedOptions => new List<string> { "--set" };
        protected override IEnumerable<string> SupportedFlags => new List<string> ();
        protected new readonly ILogger<StateCommand> _logger;
        private readonly IStateService _stateService;
        private readonly IConsoleService _consoleService;

        public StateCommand(
            IStateService stateService,
            IConsoleService consoleService,
            ILogger<StateCommand> logger) : base(logger)
        {
            _stateService = stateService;
            _consoleService = consoleService;
            _logger = logger;
        }

        protected override async Task ExecuteCoreAsync(string[] args, CancellationToken cancellationToken = default)
        {
            var stateName = CommandHelper.GetOption(args, "--set");

            if(stateName == null)
            {
                var currentState = await _stateService.GetState();
                _logger.LogInformation("Current state: {state}", currentState);
                _consoleService.WriteLine($"Current state: {currentState.ToString()}");
                return;
            }

            var state = StateMapper.MapState(stateName);
            if (state == null)
            {
                _consoleService.WriteLine($"Invalid state name: {stateName}");
                return;
            }

            await _stateService.SetState(state.Value);
            _consoleService.WriteLine($"State set to: {state.Value.ToString()}");
        }
    }
}
