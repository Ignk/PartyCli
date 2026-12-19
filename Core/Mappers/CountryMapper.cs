using System;

namespace Core.Mappers
{
    public static class CountryMapper
    {
        public static int? MapCountryNameToId(string countryName)
        {
            if (string.IsNullOrEmpty(countryName))
            {
                return null;
            }

            switch (countryName.ToLowerInvariant())
            {
                case null:
                    return null;
                case "france":
                    return 74;
                case "albania":
                    return 2;
                case "argentina":
                    return 10;
                default:
                    throw new ArgumentException($"Unknown country name: {countryName}");
            }
        }
    }
}
