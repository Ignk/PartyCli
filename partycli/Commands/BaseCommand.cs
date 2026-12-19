using CLI.Abstracions;
using Microsoft.Extensions.Logging;
using partycli.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace partycli.Commands
{
    public abstract class BaseCommand : ICommand
    {
        public abstract string Name { get; }
        public abstract string Description { get; }
        public abstract string Usage { get; }
        public abstract IEnumerable<string> Examples { get; }
        protected abstract IEnumerable<string> SupportedOptions { get; }
        protected abstract IEnumerable<string> SupportedFlags { get; }
        protected readonly ILogger<BaseCommand> _logger;

        internal protected BaseCommand(ILogger<BaseCommand> logger)
        {
            _logger = logger;
        }

        protected abstract Task ExecuteCoreAsync(string[] args, CancellationToken cancellationToken);

        Task ICommand.ExecuteAsync(string[] args, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Executing {commandName} with arguments: {args}", Name, string.Join(" ", args));
            ValidateArguments(args);

            return ExecuteCoreAsync(args, cancellationToken);
        }

        private void ValidateArguments(string[] args)
        {
            var processedOptions = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            for (var i = 0; i < args.Length; i++)
            {
                var argument = args[i];

                if (!argument.StartsWith("--", StringComparison.Ordinal))
                {
                    throw new ArgumentException($"Unexpected argument: {argument}");
                }

                if (!processedOptions.Add(argument))
                {
                    throw new ArgumentException($"Duplicate option: {argument}");
                }

                if (SupportedFlags.Contains(argument, StringComparer.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (!SupportedOptions.Contains(argument, StringComparer.OrdinalIgnoreCase))
                {
                    throw new ArgumentException($"Unknown option: {argument}");
                }

                if (i + 1 >= args.Length || 
                    string.IsNullOrWhiteSpace(args[i + 1]) ||
                    args[i + 1].StartsWith("--", StringComparison.Ordinal))
                {
                    throw new ArgumentException($"Missing value for {argument}.");
                }

                i++;
            }
        }
    }
}
