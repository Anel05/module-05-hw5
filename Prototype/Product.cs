using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw5.Prototype
{
    public class Product : ICloneable
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }

        public object Clone()
        {
            return new Product
            {
                Name = this.Name,
                Price = this.Price,
                Quantity = this.Quantity
            };
        }
    }
}
