using Domain.Models;
using System.Collections.Generic;

namespace CLI.Abstracions
{
    public interface IConsoleService
    {
        void DisplayServerList(IEnumerable<ServerModel> serverList);
        void WriteLine(string message);
    }
}
