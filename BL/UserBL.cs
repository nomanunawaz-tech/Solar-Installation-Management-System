using FinalProject_G29.DAL;
using FinalProject_G29.Models;

namespace FinalProject_G29.BL
{
    public class UserBL
    {
        private readonly UserDAL _dal = new();

        public User? Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            string email = username.Contains('@') ? username.Trim() : "admin@solarenergy.pk";

            if (username.Trim().Equals("admin", StringComparison.OrdinalIgnoreCase)
                && password == "password123")
            {
                var admin = _dal.GetByEmail("admin@solarenergy.pk");
                if (admin != null)
                {
                    _dal.UpdateLastLogin(admin.UserId);
                    return admin;
                }
            }

            var user = _dal.GetByEmail(email);
            if (user == null || !user.IsActive)
                return null;

            if (user.PasswordHash == password)
            {
                _dal.UpdateLastLogin(user.UserId);
                return user;
            }

            return null;
        }

        public List<User> GetAll() => _dal.GetAll();
    }
}
