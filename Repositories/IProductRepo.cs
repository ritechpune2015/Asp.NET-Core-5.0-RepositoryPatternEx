using RepositoryPatternEx.Models;
using System.Collections.Generic;

namespace RepositoryPatternEx.Repositories
{
    public interface IProductRepo
    {
        List<Product> GetProducts();
        void AddProduct(Product product);
    }
}
