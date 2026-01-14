using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pizza_u_Gordova
{
    namespace PizzeriaUGordova
    {
        public class Pizza
        {
            public string Name { get; set; }
            public string Description { get; set; }
            public decimal BasePrice { get; set; }

            public override string ToString() => Name;
        }

        public class Order
        {
            public Pizza SelectedPizza { get; set; }
            public double SizeMultiplier { get; set; } = 1.0;   
            public List<string> Toppings { get; set; } = new List<string>();
            public decimal ToppingsPrice { get; set; } = 0;

            
            public decimal TotalPrice => (SelectedPizza.BasePrice + ToppingsPrice) * (decimal)SizeMultiplier;
        }

    }
}
