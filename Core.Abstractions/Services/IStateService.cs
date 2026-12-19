using Domain.Enums;
using System.Threading.Tasks;

namespace Core.Abstractions.Services
{
    public interface IStateService
    {
        Task SetState(State state);
        Task<State> GetState();
    }
}
