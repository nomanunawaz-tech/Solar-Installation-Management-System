using FinalProject_G29.Models;
using MySqlConnector;

namespace FinalProject_G29.DAL
{
    public class UserDAL
    {
        public List<User> GetAll()
        {
            var list = new List<User>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "SELECT user_id, full_name, email, phone, password_hash, role, is_active, created_at, " +
                "updated_at, last_login, failed_login_attempts, account_locked_until FROM user", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public User? GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "SELECT user_id, full_name, email, phone, password_hash, role, is_active, created_at, " +
                "updated_at, last_login, failed_login_attempts, account_locked_until FROM user WHERE user_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public User? GetByEmail(string email)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "SELECT user_id, full_name, email, phone, password_hash, role, is_active, created_at, " +
                "updated_at, last_login, failed_login_attempts, account_locked_until FROM user WHERE email=@email", conn);
            cmd.Parameters.AddWithValue("@email", email);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public User? Authenticate(string email, string passwordHash)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "SELECT user_id, full_name, email, phone, password_hash, role, is_active, created_at, " +
                "updated_at, last_login, failed_login_attempts, account_locked_until FROM user " +
                "WHERE email=@email AND password_hash=@password_hash AND is_active=1", conn);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@password_hash", passwordHash);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public void UpdateLastLogin(int userId)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE user SET last_login=NOW(), failed_login_attempts=0 WHERE user_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
        }

        public int Insert(User u)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO user (full_name, email, phone, password_hash, role, is_active) " +
                "VALUES (@full_name, @email, @phone, @password_hash, @role, @is_active); SELECT LAST_INSERT_ID();", conn);
            cmd.Parameters.AddWithValue("@full_name", u.FullName);
            cmd.Parameters.AddWithValue("@email", u.Email);
            cmd.Parameters.AddWithValue("@phone", DalHelper.DbValue(u.Phone));
            cmd.Parameters.AddWithValue("@password_hash", u.PasswordHash);
            cmd.Parameters.AddWithValue("@role", u.Role);
            cmd.Parameters.AddWithValue("@is_active", u.IsActive);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Update(User u)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE user SET full_name=@full_name, email=@email, phone=@phone, password_hash=@password_hash, " +
                "role=@role, is_active=@is_active WHERE user_id=@user_id", conn);
            cmd.Parameters.AddWithValue("@user_id", u.UserId);
            cmd.Parameters.AddWithValue("@full_name", u.FullName);
            cmd.Parameters.AddWithValue("@email", u.Email);
            cmd.Parameters.AddWithValue("@phone", DalHelper.DbValue(u.Phone));
            cmd.Parameters.AddWithValue("@password_hash", u.PasswordHash);
            cmd.Parameters.AddWithValue("@role", u.Role);
            cmd.Parameters.AddWithValue("@is_active", u.IsActive);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM user WHERE user_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private static User Map(MySqlDataReader r)
        {
            return new User
            {
                UserId = r.GetInt32("user_id"),
                FullName = r.GetString("full_name"),
                Email = r.GetString("email"),
                Phone = DalHelper.ReadStringNull(r, "phone"),
                PasswordHash = r.GetString("password_hash"),
                Role = r.GetString("role"),
                IsActive = DalHelper.ReadBool(r, "is_active"),
                CreatedAt = r.GetDateTime("created_at"),
                UpdatedAt = r.GetDateTime("updated_at"),
                LastLogin = DalHelper.ReadDateTimeNull(r, "last_login"),
                FailedLoginAttempts = r.GetInt32("failed_login_attempts"),
                AccountLockedUntil = DalHelper.ReadDateTimeNull(r, "account_locked_until")
            };
        }
    }
}
