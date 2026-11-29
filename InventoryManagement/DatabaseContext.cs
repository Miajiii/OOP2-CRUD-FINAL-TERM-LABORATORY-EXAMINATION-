using System.Data;
using System.Data.SqlClient;

namespace InventoryManagement
{
    public class DatabaseContext
    {
        private readonly string connectionString;

        public DatabaseContext()
        {
            connectionString = DbConfig.GetConnectionString();
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(connectionString);
        }

        public DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection con = CreateConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection con = CreateConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    con.Open();
                    int affectedRows = cmd.ExecuteNonQuery();
                    con.Close();
                    return affectedRows;
                }
            }
        }
    }
}
