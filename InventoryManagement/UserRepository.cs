using System;
using System.Data;
using System.Data.SqlClient;

namespace InventoryManagement
{
    public class UserRepository
    {
        private readonly DatabaseContext dbContext;

        public UserRepository()
        {
            dbContext = new DatabaseContext();
        }

        public void EnsureUsersTableExists()
        {
            string query = @"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
                BEGIN
                    CREATE TABLE Users (
                        UserID       INT PRIMARY KEY IDENTITY(1,1),
                        FullName     NVARCHAR(100) NOT NULL,
                        Username     NVARCHAR(50) NOT NULL UNIQUE,
                        PasswordHash NVARCHAR(256) NOT NULL,
                        Role         NVARCHAR(30) NOT NULL DEFAULT 'Staff',
                        CreatedAt    DATETIME DEFAULT GETDATE()
                    );
                END";

            dbContext.ExecuteNonQuery(query);
        }

        public bool UsernameExists(string username)
        {
            string query = "SELECT COUNT(1) FROM Users WHERE LOWER(Username) = LOWER(@Username)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Username", username.Trim())
            };

            DataTable dt = dbContext.ExecuteQuery(query, parameters);
            return dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0][0]) > 0;
        }

        public int Insert(User user)
        {
            string query = "INSERT INTO Users (FullName, Username, PasswordHash, Role) " +
                           "VALUES (@FullName, @Username, @PasswordHash, @Role)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@FullName", user.FullName.Trim()),
                new SqlParameter("@Username", user.Username.Trim()),
                new SqlParameter("@PasswordHash", user.PasswordHash),
                new SqlParameter("@Role", string.IsNullOrWhiteSpace(user.Role) ? "Staff" : user.Role.Trim())
            };

            return dbContext.ExecuteNonQuery(query, parameters);
        }

        public User GetByUsername(string username)
        {
            string query = "SELECT UserID, FullName, Username, PasswordHash, Role, CreatedAt " +
                           "FROM Users WHERE LOWER(Username) = LOWER(@Username)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Username", username.Trim())
            };

            DataTable dt = dbContext.ExecuteQuery(query, parameters);
            if (dt.Rows.Count == 0)
            {
                return null;
            }

            DataRow row = dt.Rows[0];
            return new User
            {
                UserID = Convert.ToInt32(row["UserID"]),
                FullName = row["FullName"].ToString(),
                Username = row["Username"].ToString(),
                PasswordHash = row["PasswordHash"].ToString(),
                Role = row["Role"].ToString(),
                CreatedAt = row["CreatedAt"] != DBNull.Value ? Convert.ToDateTime(row["CreatedAt"]) : DateTime.MinValue
            };
        }
    }
}
