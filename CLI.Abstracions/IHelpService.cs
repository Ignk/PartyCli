using System.Collections.Generic;

namespace CLI.Abstracions
{
    public interface IHelpService
    {
        void ShowHelp(IReadOnlyDictionary<string, ICommand> commands, string commandName = null);

        void ShowCommandHelp(ICommand command);

        void ShowUnknownCommand(string commandName);
    }
}
