using System.Data;
using System.Data.SqlClient;

namespace InventoryManagement
{
    public class ProductRepository
    {
        private readonly DatabaseContext dbContext;

        public ProductRepository()
        {
            dbContext = new DatabaseContext();
        }

        public DataTable SelectAll()
        {
            string query = "SELECT ProductID, ProductName, Category, Quantity, UnitPrice, Supplier, Status FROM Products ORDER BY ProductID DESC";
            return dbContext.ExecuteQuery(query);
        }

        public int Insert(Product product)
        {
            string query = "INSERT INTO Products (ProductName, Category, Quantity, UnitPrice, Supplier, Status) " +
                           "VALUES (@Name, @Category, @Quantity, @Price, @Supplier, @Status)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Name", product.ProductName ?? ""),
                new SqlParameter("@Category", product.Category ?? ""),
                new SqlParameter("@Quantity", product.Quantity),
                new SqlParameter("@Price", product.UnitPrice),
                new SqlParameter("@Supplier", product.Supplier ?? ""),
                new SqlParameter("@Status", product.Status ?? "In Stock")
            };

            return dbContext.ExecuteNonQuery(query, parameters);
        }

        public int Update(Product product)
        {
            string query = "UPDATE Products SET ProductName=@Name, Category=@Category, Quantity=@Quantity, " +
                           "UnitPrice=@Price, Supplier=@Supplier, Status=@Status WHERE ProductID=@ID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ID", product.ProductID),
                new SqlParameter("@Name", product.ProductName ?? ""),
                new SqlParameter("@Category", product.Category ?? ""),
                new SqlParameter("@Quantity", product.Quantity),
                new SqlParameter("@Price", product.UnitPrice),
                new SqlParameter("@Supplier", product.Supplier ?? ""),
                new SqlParameter("@Status", product.Status ?? "In Stock")
            };

            return dbContext.ExecuteNonQuery(query, parameters);
        }

        public int Delete(int productId)
        {
            string query = "DELETE FROM Products WHERE ProductID=@ID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ID", productId)
            };

            return dbContext.ExecuteNonQuery(query, parameters);
        }

        public DataTable Filter(string keyword)
        {
            string query = "SELECT ProductID, ProductName, Category, Quantity, UnitPrice, Supplier, Status " +
                           "FROM Products WHERE ProductName LIKE @Search OR Category LIKE @Search OR Supplier LIKE @Search ORDER BY ProductID DESC";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Search", "%" + keyword + "%")
            };

            return dbContext.ExecuteQuery(query, parameters);
        }
    }
}
