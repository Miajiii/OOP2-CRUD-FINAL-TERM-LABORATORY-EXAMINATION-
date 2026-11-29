using System.Configuration;

namespace InventoryManagement
{
    public static class DbConfig
    {
        public static string GetConnectionString()
        {
            if (ConfigurationManager.ConnectionStrings["InventoryDB"] != null)
            {
                return ConfigurationManager.ConnectionStrings["InventoryDB"].ConnectionString;
            }

            return @"Data Source=.\MSSQL;Initial Catalog=InventoryManagementDB;Integrated Security=True;TrustServerCertificate=True;";
        }
    }
}
