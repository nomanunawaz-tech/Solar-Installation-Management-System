using FinalProject_G29.Models;

namespace FinalProject_G29.DAL
{
    public class UserRepository : BaseRepository<User>
    {
        public UserRepository(SimsDbContext context) : base(context) { }

        public User? GetByEmail(string email)
        {
            return Find(u => u.Email == email).FirstOrDefault();
        }

        public List<User> GetActiveUsers()
        {
            return Find(u => u.IsActive).ToList();
        }

        public List<User> GetByRole(string role)
        {
            return Find(u => u.Role == role && u.IsActive).ToList();
        }

        public void ResetFailedLoginAttempts(int userId)
        {
            var user = GetById(userId);
            if (user != null)
            {
                user.FailedLoginAttempts = 0;
                user.LastLogin = DateTime.Now;
                Update(user);
            }
        }

        public void IncrementFailedLoginAttempts(int userId)
        {
            var user = GetById(userId);
            if (user != null)
            {
                user.FailedLoginAttempts++;
                Update(user);
            }
        }

        public bool IsAccountLocked(int userId, int maxAttempts = 5)
        {
            var user = GetById(userId);
            return user != null && user.FailedLoginAttempts >= maxAttempts;
        }
    }
}
