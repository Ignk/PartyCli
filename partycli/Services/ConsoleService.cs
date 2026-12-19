using CLI.Abstracions;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace partycli.Services
{
    public class ConsoleService : IConsoleService
    {
        public void DisplayServerList(IEnumerable<ServerModel> serverList)
        {
            if(serverList == null || !serverList.Any())
            {
                Console.WriteLine("No servers found.");
                return;
            }

            Console.WriteLine("Server list: ");

            foreach (var server in serverList)
            {
                Console.WriteLine("Name: " + server.Name + " | Load: " + server.Load + " | Status: " + server.Status);
            }
          
            Console.WriteLine("Total servers: " + serverList.Count());
        }

        public void WriteLine(string message)
        {
            Console.WriteLine(message);
        }
    }
}
