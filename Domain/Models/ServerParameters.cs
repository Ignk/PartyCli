namespace Domain.Models
{
    public class ServerParameters
    {
        public string Country { get; set; }
        public string Protocol { get; set; }

        public ServerParameters(string country, string protocol)
        {
            Country = country;
            Protocol = protocol;
        }
    }
}
