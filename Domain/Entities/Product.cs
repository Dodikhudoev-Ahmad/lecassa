using System;

namespace Domain.Entities
{
    public class Product
    {
        public int id { get; set; }
        public string name { get; set; } = "";
        public decimal price { get; set; }
        public int quantity { get; set; }


        public Product( int id, string name,decimal price,int quantity )
        {
            this.id = id;
            this.name = name;
            this.price = price;
            this.quantity = quantity;
        }
    }
}
