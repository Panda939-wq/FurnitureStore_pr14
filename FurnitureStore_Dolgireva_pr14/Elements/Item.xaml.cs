using System;
using System.Collections.Generic;
using System.IO;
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

namespace FurnitureStore_Dolgireva_pr14.Elements
{
    /// <summary>
    /// Логика взаимодействия для Item.xaml
    /// </summary>
    public partial class Item : UserControl
    {
        private Classes.Item _currentItem;
        public Item(Classes.Item item)
        {
            InitializeComponent();
            _currentItem = item;

            if (item != null )
            {
                if (!string.IsNullOrEmpty(item.src))
                {
                    
                    string assemblyName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;
                    string imageUri = $"pack://application:,,,/{assemblyName};component/Image/{item.src}";
                    image.Source = new BitmapImage(new Uri(imageUri, UriKind.Absolute));
                }
                else
                {
                    
                    string assemblyName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;
                    string imageUri = $"pack://application:,,,/{assemblyName};component/Image/background.jpg";
                    image.Source = new BitmapImage(new Uri(imageUri, UriKind.Absolute));
                }

                price.Content = item.price;
                name.Content = item.name;
                quantityTextBox.Text = item.Quantity.ToString();

            }
        }

        private void PlusButton_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(quantityTextBox.Text, out int currentQty))
            {
                currentQty++;
                quantityTextBox.Text = currentQty.ToString();
            }
        }

       
        private void MinusButton_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(quantityTextBox.Text, out int currentQty))
            {
                if (currentQty > 0) 
                {
                    currentQty--;
                    quantityTextBox.Text = currentQty.ToString();
                }
            }
        }


        private void AddToCartButton_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(quantityTextBox.Text, out int qtyToAdd))
            {
                if (qtyToAdd > 0)
                {
                    _currentItem.Quantity += qtyToAdd;
                    addToCartButton.Content = $"В КОРЗИНЕ: {_currentItem.Quantity}";

                    var parentPage = FindParent<Pages.Main>(this);

                    if (parentPage != null)
                    {
                        parentPage.UpdateCartButton(); 
                    }
                }
            }
        }

   
      
        public static T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            DependencyObject parentObject = System.Windows.Media.VisualTreeHelper.GetParent(child);
            if (parentObject == null) return null;
            if (parentObject is T parent) return parent;
            return FindParent<T>(parentObject);
        }
    }
}
