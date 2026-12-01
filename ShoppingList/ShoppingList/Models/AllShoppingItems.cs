using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingList.Models
{
    class AllShoppingItems
    {
        public ObservableCollection<ShoppingItem> Items { get; set; } = new();

        public void AddItem(ShoppingItem item)
        {
            Items.Add(item);
        }
        public void RemoveItem(ShoppingItem item) 
        {
            Items.Remove(item);
        }

        public void SaveItems()
        {
            
        }
        public void LoadItems()
        {

        }
        public void SortItem()
        {

        }
    }
}
