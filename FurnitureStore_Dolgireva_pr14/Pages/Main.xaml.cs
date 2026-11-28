using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace FurnitureStore_Dolgireva_pr14.Pages
{
    /// <summary>
    /// Логика взаимодействия для Main.xaml
    /// </summary>
    public partial class Main : Page
    {
        public Main()
        {
            InitializeComponent();
            items.Add(new Item("Шкаф", 20000, ""));
            LoadItemd();
        }

        public void LoadItemd()
        {
            parent.Children.Clear();

            foreach(Item item in items)
            {
                parent.Children.Add(new Elements.Item(item));
            }
        }
    }
}
