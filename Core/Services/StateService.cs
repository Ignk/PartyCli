using Core.Abstractions.Services;
using Domain.Enums;
using Microsoft.Extensions.Logging;
using Repository.Abstractions;
using System.Threading.Tasks;

namespace Core.Services
{
    public class StateService : IStateService
    {
        private readonly IRepository _repository;
        private readonly ILogger<StateService> _logger;

        public StateService(
            IRepository repository,
            ILogger<StateService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<State> GetState()
        {
            var state = await _repository.Get<State?>("state");

            if (state == null)
            {
                _logger.LogInformation("State not found in cache. Returning default state: {defaultState}", State.None);
                return State.None;
            }
            return state.Value;
        }

        public async Task SetState(State state)
        {
            _logger.LogInformation("Setting state to: {state}", state);
            await _repository.Set("state", state);
        }
    }
}
