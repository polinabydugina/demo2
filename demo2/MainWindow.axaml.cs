using Avalonia.Controls;
using demo2.Data;
using System.Collections.Generic;
using System.Linq;

namespace demo2
{
    public partial class MainWindow : Window
    {
        private object? selectedProduct;
        public MainWindow()
        {
            InitializeComponent();
            GetProduct();
            SpisokProd.SelectionChanged += SpisokProd_SelectionChanged;
        }
        private void SpisokProd_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            selectedProduct = SpisokProd.SelectedItem;
        }
        private void GetProduct()
        {
            using var context = new AppDbContext();

            var products = from p in context.Products
                           join pt in context.ProductTypes on p.ProductTypeId equals pt.Id
                           select new
                           {
                               Id = p.Id,
                               Name = p.Name,
                               ProductTypeName = pt.Name,
                               Width = p.Width
                           };

            SpisokProd.ItemsSource = products.ToList();
        }

        private void AddPrBt_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var AddPr = new AddProduct();
            AddPr.Show();
            Close();
        }

        private void EditPrBt_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (selectedProduct == null)
            {
          
                return;
            }
        }


        //    private void listUsWind_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        //    {
        //        var listUsWind = new ListUser();
        //        listUsWind.Show();
        //        Close();
        //    }

        //    private void KorzWind_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        //    {
        //        var KorzWind = new Korzina();
        //        KorzWind.Show();
        //        Close();
        //    }

        //    private void HistWind_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        //    {
        //        var HistWind = new History();
        //        HistWind.Show();
        //        Close();
        //    }

        //    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        //    {
        //        var AddPrWind = new AddProduct();
        //        AddPrWind.Show();
        //    }
        //}
    }
}