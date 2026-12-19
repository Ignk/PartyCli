using Domain.Enums;
using System;

namespace Core.Mappers
{
    public class StateMapper
    {
        public static State? MapState(string state)
        {
            if (string.IsNullOrEmpty(state))
            {
                return null;
            }

            switch (state.ToLowerInvariant())
            {
                case "none":
                    return State.None;
                case "server_list":
                    return State.ServerList;
                case "config":
                    return State.Config;
                default:
                    throw new ArgumentException($"Unknown state name: {state}");
            }
        }
    }
}
