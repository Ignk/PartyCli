using System.Threading;
using System.Threading.Tasks;

namespace CLI.Abstracions
{
    public interface ICommandDispatcher
    {
        Task ExecuteAsync(string[] args, CancellationToken cancellationToken = default);
    }
}
