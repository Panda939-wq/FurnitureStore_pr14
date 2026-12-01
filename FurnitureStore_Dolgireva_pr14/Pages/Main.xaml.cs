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
using System.IO;

namespace FurnitureStore_Dolgireva_pr14.Pages
{
    /// <summary>
    /// Логика взаимодействия для Main.xaml
    /// </summary>
    public partial class Main : Page
    {

        public static List<Classes.Item> items = new List<Classes.Item>();
        public Main()
        {
            InitializeComponent();
            items.Add(new Classes.Item("Шкаф", 20000, "Stena.jpeg"));
            items.Add(new Classes.Item("Стол", 4000, "Stol.jpg"));
            items.Add(new Classes.Item("Диван", 25000, "divan.jpg"));
            items.Add(new Classes.Item("Диван", 22000, "Divan2.jpg"));
            items.Add(new Classes.Item("Диван", 21000, "divan3.jpg"));
            LoadItemd();
        }

        public void LoadItemd()
        {
            parent.Children.Clear();

            foreach(Classes.Item item in items)
            {
                parent.Children.Add(new Elements.Item(item));
            }
        }

        public void UpdateCartButton()
        {
            int totalSum = 0;
            int totalCount = 0;

            foreach (var item in items)
            {
                if (item.Quantity > 0)
                {
                    totalSum += item.price * item.Quantity;
                    totalCount += item.Quantity;
                }
            }

            // Ищем кнопку НА ЭТОЙ ЖЕ СТРАНИЦЕ
            if (this.FindName("cartButton") is Button btn)
            {
                btn.Content = $"Корзина ({totalCount} шт.) - {totalSum} руб.";
            }
            else
            {
                // Если кнопка не найдена, значит вы забыли дать ей имя в XAML
                MessageBox.Show("Ошибка: Кнопка cartButton не найдена в XAML страницы!");
            }
        }

        private void Korzina(object sender, RoutedEventArgs e)
        {

        }
    }
}
