using FinalProject_G29.Models;

namespace FinalProject_G29.BL
{
    public static class AppSession
    {
        public static User? CurrentUser { get; set; }

        public static int? UserId => CurrentUser?.UserId;
    }
}
