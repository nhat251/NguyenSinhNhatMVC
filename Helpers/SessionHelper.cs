using DataAccessObjects.Entities;
using System.Text.Json;

namespace NguyenSinhNhatMVC.Helpers
{
    public static class SessionHelper
    {
        private const string USER_SESSION_KEY = "CurrentUser";

        public static void SetCurrentUser(ISession session, SystemAccount user)
        {
            var userJson = JsonSerializer.Serialize(user);
            session.SetString(USER_SESSION_KEY, userJson);
        }

        public static SystemAccount? GetCurrentUser(ISession session)
        {
            var userJson = session.GetString(USER_SESSION_KEY);
            if (string.IsNullOrEmpty(userJson))
                return null;

            return JsonSerializer.Deserialize<SystemAccount>(userJson);
        }

        public static void ClearSession(ISession session)
        {
            session.Remove(USER_SESSION_KEY);
            session.Clear();
        }

        public static bool IsLoggedIn(ISession session)
        {
            return GetCurrentUser(session) != null;
        }

        public static bool IsAdmin(ISession session, int adminRole)
        {
            var user = GetCurrentUser(session);
            return user?.AccountRole == adminRole;
        }

        public static bool IsStaff(ISession session)
        {
            var user = GetCurrentUser(session);
            return user?.AccountRole == 1;
        }

        public static bool IsLecturer(ISession session)
        {
            var user = GetCurrentUser(session);
            return user?.AccountRole == 2;
        }

        public static bool CanPublish(ISession session, int adminRole)
        {
            return IsAdmin(session, adminRole);
        }
    }
}
