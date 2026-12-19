using CLI.Abstracions;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace partycli
{
    class Program
    {
        private static async Task<int> Main()
        {
            try
            {
                Configuration.ConfigureLogging();

                using (var serviceProvider = new ServiceCollection()
                    .ConfigureServices()
                    .BuildServiceProvider())
                {
                    var dispatcher = serviceProvider.GetRequiredService<ICommandDispatcher>();
                    await RunAsync(dispatcher);
                }

                return 0;
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Application terminated unexpectedly");
                Console.Error.WriteLine("Application failed to start or terminated unexpectedly.");

                return 1;
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static async Task RunAsync(ICommandDispatcher dispatcher)
        {
            Console.WriteLine("PartyCLI started. Type 'help' for available commands.");

            while (true)
            {
                Console.Write("> ");
                var input = Console.ReadLine()?.Trim();

                if (input == null || input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                if (string.IsNullOrWhiteSpace(input))
                { 
                    continue;
                }

                var args = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                using (var cts = new CancellationTokenSource())
                {
                    ConsoleCancelEventHandler handler = (sender, e) =>
                    {
                        e.Cancel = true;
                        cts.Cancel();
                    };

                    Console.CancelKeyPress += handler;

                    try
                    {
                        await dispatcher.ExecuteAsync(args, cts.Token);
                    }
                    catch (OperationCanceledException) when (cts.IsCancellationRequested)
                    {
                        Console.WriteLine("Command cancelled.");
                    }
                    finally
                    {
                        Console.CancelKeyPress -= handler;
                    }
                }
            }
        }
    }
}
