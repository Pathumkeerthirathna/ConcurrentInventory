using ConcurrentInventory.Domain.Common;
using System;

namespace ConcurrentInventory.Domain.Products
{
    public class Product : AggregateRoot<Guid>
    {
       
        private Product(string sKU, string name, bool isActive):base(Guid.NewGuid())
        {
            SKU = sKU;
            Name = name;
            IsActive = isActive;
        }

        public static Product Create(string SKU,string Name)
        {

            SKU = SKU?.Trim() ?? string.Empty;
            Name = Name?.Trim() ?? string.Empty;

            ValidateSKU(SKU);
            ValidateName(Name);

            return new Product(SKU,Name, true);
        }

        private static void ValidateSKU(string sku)
        {
            if (string.IsNullOrWhiteSpace(sku))
                throw new ArgumentException(
                    "SKU cannot be empty.",
                    nameof(sku));
        }

        private static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "Product name cannot be empty.",
                    nameof(name));
        }

        public void Activate()
        {
            if (IsActive == true)
                return;

            IsActive = true;
        }

        public void Deactivate()
        {
            if (IsActive == false)
                return;

            IsActive = false;
        }

        public void Update(string sku, string name)
        {
            ValidateSKU(sku);
            ValidateName(name);

            SKU = sku.Trim();
            Name = name.Trim();
        }

        public string SKU { get; private set; }

        public string Name { get; private set; }

        public bool IsActive { get; private set; }




    }
}
