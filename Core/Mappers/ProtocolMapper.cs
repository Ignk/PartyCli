using System;

namespace Core.Mappers
{
    public static class ProtocolMapper
    {
        public static int? MapProtocolNameToId(string protocolName)
        {
            if(string.IsNullOrEmpty(protocolName))
            {
                return null;
            }

            switch (protocolName.ToLowerInvariant())
            {
                case "udp":
                    return 3;
                case "tcp":
                    return 5;
                case "nordlynx":
                    return 35;
                default:
                    throw new ArgumentException($"Unknown protocol name: {protocolName}");
            }
        }
    }
}
