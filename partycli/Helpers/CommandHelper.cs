using System;

namespace partycli.Helpers
{
    public static class CommandHelper
    {
        public static string GetOption(string[] args, string option)
        {
            var index = Array.FindIndex(args, arg =>
                arg.Equals(option, StringComparison.OrdinalIgnoreCase));

            if (index < 0)
            { 
                return null;
            }

            if (index + 1 >= args.Length || args[index + 1].StartsWith("--"))
            { 
                throw new ArgumentException($"Missing value for {option}."); 
            }

            return args[index + 1];
        }
    }
}
