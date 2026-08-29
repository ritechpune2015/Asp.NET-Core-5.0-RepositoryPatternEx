using Microsoft.Extensions.Localization;
using RepositoryPatternEx.Models;
using System.Collections.Generic;

namespace RepositoryPatternEx.Repositories
{
    public class ProductRepo:IProductRepo
    {
        List<Product> products = new List<Product>();

        public ProductRepo() { 
          products= new List<Product>() { 
           new Product(){ ProductID=1,ProductName="Mouse",MfgName="Intex",Price=550},
           new Product(){ ProductID=2,ProductName="Keyboard",MfgName="Logitech",Price=850},
           new Product(){ ProductID=3,ProductName="Monitor",MfgName="LG",Price=5550},
           new Product(){ ProductID=4,ProductName="HardDisk",MfgName="Segate",Price=12550}
          };
        }

        public List<Product> GetProducts()
        {
            return products;
        }
        public void AddProduct(Product rec)
        {
            products.Add(rec);
        }
    }
}
