using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw5.Prototype
{
    public class Order : ICloneable
    {
        public List<Product> Products { get; set; } = new List<Product>();
        public List<Discount> Discounts { get; set; } = new List<Discount>();
        public double DeliveryCost { get; set; }
        public string PaymentMethod { get; set; }

        public object Clone()
        {
            Order clone = new Order
            {
                DeliveryCost = this.DeliveryCost,
                PaymentMethod = this.PaymentMethod
            };

            foreach (var product in Products)
                clone.Products.Add((Product)product.Clone());

            foreach (var discount in Discounts)
                clone.Discounts.Add((Discount)discount.Clone());

            return clone;
        }
    }
}
