using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CLI.Abstracions
{
    public interface ICommand
    {
        string Name { get; }
        string Description { get; }
        string Usage { get; }
        IEnumerable<string> Examples { get; }

        Task ExecuteAsync(string[] args, CancellationToken cancellationToken = default);
    }
}
