using System;

namespace Domain.Entities
{
    public class Supplier
    {
        public int id { get; set; }
        public string? name { get; set; }
        public string email { get; set; } = "";
        public string phone { get; set; } = "";

        public Supplier(int id, string name,string email,string phone)
        {
            this.id = id;
            this.name = name;
            this.email = email;
            this.phone = phone;
        }
    }   
}
