using System.Data;

namespace InventoryManagement
{
    public class InventoryService
    {
        private readonly ProductRepository repository;

        public InventoryService()
        {
            repository = new ProductRepository();
        }

        public DataTable GetInventoryRecords()
        {
            return repository.SelectAll();
        }

        public bool SaveProduct(Product product)
        {
            if (product.ProductID > 0)
            {
                return repository.Update(product) > 0;
            }
            else
            {
                return repository.Insert(product) > 0;
            }
        }

        public bool RemoveProduct(int productId)
        {
            return repository.Delete(productId) > 0;
        }

        public DataTable SearchInventory(string searchKeyword)
        {
            return repository.Filter(searchKeyword);
        }
    }
}
