using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw5.Prototype
{
    public class Discount : ICloneable
    {
        public string Description { get; set; }
        public double Amount { get; set; }

        public object Clone()
        {
            return new Discount
            {
                Description = this.Description,
                Amount = this.Amount
            };
        }
    }
}
