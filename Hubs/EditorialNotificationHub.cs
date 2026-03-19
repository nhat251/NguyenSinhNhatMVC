using Microsoft.AspNetCore.SignalR;
using NguyenSinhNhatMVC.Helpers;

namespace NguyenSinhNhatMVC.Hubs
{
    public class EditorialNotificationHub : Hub
    {
        private readonly IConfiguration _configuration;

        public EditorialNotificationHub(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task JoinPublishQueue()
        {
            var session = Context.GetHttpContext()?.Session;
            if (session == null)
            {
                return;
            }

            var adminRole = int.TryParse(_configuration["AdminAccount:Role"], out var parsedRole)
                ? parsedRole
                : 3;

            if (!SessionHelper.CanPublish(session, adminRole))
            {
                return;
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, EditorialNotificationConstants.PublishReviewersGroup);
        }
    }
}
