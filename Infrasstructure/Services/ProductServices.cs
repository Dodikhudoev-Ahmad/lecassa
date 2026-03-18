using System;
using System.Data.Common;
using Domain.Entities;

namespace Infrasstructure.Services
{
    public class ProductServices
    {
        private List<Product> products = new List<Product>();
        public void Create(Product product)
        {
            if (product.name == null)
            {
                System.Console.WriteLine("Name is required");
                return;
            }
            if (product.price < 0)
            {
                System.Console.WriteLine("Price should be positive");
                return;
            }
            if (product.quantity <= 0)
            {
                System.Console.WriteLine("Quantity should be greater");
            }
            products.Add(product);
        }
        public List<Product> GetAll()
        {
            return products;
        }
        public void UpdateStudent(Product product)
        {
            var product1 = products.Find( s => s.id == product.id);
            product.id = product.id;
            product.name = product.name;
            product.price = product.price;
            product.quantity = product.quantity;
        }
        public void Delete(int Id)
        {
            var product =  products.Find( s =>s.id == Id);
            products.Remove(product);
        }
    }
}
