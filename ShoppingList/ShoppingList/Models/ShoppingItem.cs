using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingList.Models
{
    class ShoppingItem
    {
        Guid id { get; set; }

        string name { get; set; }

        string unit { get; set; }

        double quantity { get; set; }

        bool isPurchased { get; set; }
    }
}
