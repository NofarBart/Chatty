using Microsoft.AspNetCore.SignalR;

namespace Chatty.Api.Hubs
{
    public class CustomUserIdProvider : IUserIdProvider
    {
        public string? GetUserId(HubConnectionContext connection)
        {
            var httpContext = connection.GetHttpContext();
            if (httpContext != null && httpContext.Request.Query.TryGetValue("userId", out var userId))
            {
                return userId.ToString();
            }

            return null;
        }
    }
}
