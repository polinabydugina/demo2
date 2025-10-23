using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using demo2.Data;
using System.Linq;

namespace demo2;

public partial class AddProduct : Window
{
    public AddProduct()
    {
        InitializeComponent();
        LoadProductTypes();
    }
    private void LoadProductTypes()
    {
        using var context = new AppDbContext();

        var types = context.ProductTypes
            .Select(pt => new { pt.Id, pt.Name })
            .ToList();

        TypeComboBox.ItemsSource = types;
        TypeComboBox.SelectedIndex = 0; 
    }
    private void Button_Click(object? sender, RoutedEventArgs e)
    {
        using var context = new AppDbContext();

        var selectedType = TypeComboBox.SelectedItem;
        if (selectedType == null)
        {
            Close();
            return;
        }
        dynamic selected = selectedType;

        Product product = new Product()
        {
            Name = Name.Text,
            ProductTypeId = (int)selected.Id,
            Width = WidthNumericUpDown.Value ?? 0

        };

        context.Products.Add(product);
        context.SaveChanges();
        var listPrWind = new MainWindow();
        listPrWind.Show();
        Close();
    }

    private void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var listPrWind = new MainWindow();
        listPrWind.Show();
        Close();
    }
}