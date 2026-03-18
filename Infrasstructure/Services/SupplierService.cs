using System;
using Domain.Entities;

namespace Infrasstructure.Services
{
    public class SupplierService
    {
        private List<Supplier> suppliers = new List<Supplier>();
        public void Create(Supplier supplier)
        {
            if ( supplier.phone.Length >= 9 )
            {
                System.Console.WriteLine();
            }
            suppliers.Add(supplier);
            
        }
        public List<Supplier> GetAll()
        {
            return suppliers;
        }
        public void UpdateStudent(Supplier supplier)
        {
            var product1 = suppliers.Find( s => s.id == supplier.id);
            supplier.id = supplier.id;
            supplier.name = supplier.name;
        }
        public void Delete(int Id)
        {
            var supplier =  suppliers.Find( s =>s.id == Id);
            suppliers.Remove(supplier);
        }
    }
}
