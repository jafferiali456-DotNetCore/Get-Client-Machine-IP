namespace AmrozeWebApp.IpAddressHelper
{
    public static class IpAddressHelper
    {
        public static string GetClientIpAddress(HttpContext context)
        {
            if (context == null) return null;

            // Try to get IP from various headers first (for reverse proxy scenarios)
            var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedFor))
            {
                // X-Forwarded-For can contain multiple IPs, take the first one
                var firstIp = forwardedFor.Split(',').FirstOrDefault()?.Trim();
                if (IsValidIpAddress(firstIp))
                {
                    return firstIp;
                }
            }

            var realIp = context.Request.Headers["X-Real-IP"].FirstOrDefault();
            if (!string.IsNullOrEmpty(realIp) && IsValidIpAddress(realIp))
            {
                return realIp.Trim();
            }

            var forwardedHost = context.Request.Headers["X-Forwarded-Host"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedHost) && IsValidIpAddress(forwardedHost))
            {
                return forwardedHost.Trim();
            }

            // For direct connections or when no proxy headers are present
            var remoteIpAddress = context.Connection?.RemoteIpAddress?.ToString();

            // Handle IPv6 to IPv4 mapping
            if (remoteIpAddress != null && remoteIpAddress.StartsWith("::ffff:"))
            {
                remoteIpAddress = remoteIpAddress.Substring(7);
            }

            // If the IP is "::1", it's localhost (IPv6), return "127.0.0.1" instead
            if (remoteIpAddress == "::1")
            {
                remoteIpAddress = "127.0.0.1";
            }

            return remoteIpAddress;
        }

        private static bool IsValidIpAddress(string ipString)
        {
            if (string.IsNullOrWhiteSpace(ipString)) return false;

            // Remove port if present
            if (ipString.Contains(':'))
            {
                ipString = ipString.Split(':')[0];
            }

            return System.Net.IPAddress.TryParse(ipString, out _);
        }
    }
}
