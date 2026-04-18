using Microsoft.AspNetCore.Mvc.Filters;

namespace AmrozeWebApp.IpAddressHelper
{
    public class LoginIpCaptureFilter : IAsyncActionFilter
    {
        private readonly ILogger<LoginIpCaptureFilter> _logger;

        public LoginIpCaptureFilter(ILogger<LoginIpCaptureFilter> logger)
        {
            _logger = logger;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Check if this is a login action
            var controllerName = context.RouteData.Values["controller"]?.ToString();
            var actionName = context.RouteData.Values["action"]?.ToString();

            if (IsLoginAction(controllerName, actionName))
            {
                var ipAddress = IpAddressHelper.GetClientIpAddress(context.HttpContext);

                // Log the IP address
                _logger.LogInformation($"Login attempt from IP: {ipAddress} at {DateTime.UtcNow}");

                // You can also store this in HttpContext for use in your controller
                context.HttpContext.Items["ClientIPAddress"] = ipAddress;
            }

            await next();
        }

        private bool IsLoginAction(string controller, string action)
        {
            // Adjust these based on your actual login action names
            return (controller?.ToLower() == "account" || controller?.ToLower() == "auth") &&
                   (action?.ToLower().Contains("login") == true ||
                    action?.ToLower().Contains("signin") == true);
        }
    }
}
