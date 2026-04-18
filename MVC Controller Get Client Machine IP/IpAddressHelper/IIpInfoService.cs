namespace AmrozeWebApp.IpAddressHelper
{
    public interface IIpInfoService
    {
        Task<IpLocationInfo> GetIpLocationInfoAsync(string ipAddress);
        Task<bool> IsInternalNetworkAsync(string ipAddress);
    }

    public class IpInfoService : IIpInfoService
    {
        private readonly ILogger<IpInfoService> _logger;

        public IpInfoService(ILogger<IpInfoService> logger)
        {
            _logger = logger;
        }

        public async Task<IpLocationInfo> GetIpLocationInfoAsync(string ipAddress)
        {
            try
            {
                // This is a basic implementation
                // For production, you might want to integrate with IP geolocation services
                var ip = System.Net.IPAddress.Parse(ipAddress);

                return new IpLocationInfo
                {
                    IpAddress = ipAddress,
                    IsPrivate = IsPrivateIpAddress(ipAddress),
                    NetworkType = GetNetworkType(ipAddress),
                    Timestamp = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting IP info for {ipAddress}");
                return new IpLocationInfo
                {
                    IpAddress = ipAddress,
                    Error = ex.Message
                };
            }
        }

        public async Task<bool> IsInternalNetworkAsync(string ipAddress)
        {
            return IsPrivateIpAddress(ipAddress);
        }

        private bool IsPrivateIpAddress(string ipAddress)
        {
            try
            {
                var ip = System.Net.IPAddress.Parse(ipAddress);

                // Check for private IP ranges
                if (System.Net.IPAddress.IsLoopback(ip))
                    return true;

                var bytes = ip.GetAddressBytes();

                // Private IP ranges
                switch (bytes[0])
                {
                    case 10:
                        return true; // 10.0.0.0/8
                    case 172:
                        return bytes[1] >= 16 && bytes[1] <= 31; // 172.16.0.0/12
                    case 192:
                        return bytes[1] == 168; // 192.168.0.0/16
                    case 169:
                        return bytes[1] == 254; // 169.254.0.0/16 (link-local)
                    default:
                        return false;
                }
            }
            catch
            {
                return false;
            }
        }

        private string GetNetworkType(string ipAddress)
        {
            if (IsPrivateIpAddress(ipAddress))
                return "Intranet";
            else
                return "Internet";
        }
    }

    public class IpLocationInfo
    {
        public string IpAddress { get; set; }
        public bool IsPrivate { get; set; }
        public string NetworkType { get; set; }
        public DateTime Timestamp { get; set; }
        public string Error { get; set; }
    }
}
