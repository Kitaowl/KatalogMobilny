using System.Collections.ObjectModel;

namespace KatalogMobilny;

public partial class ProductListPage : ContentPage
{
    private ObservableCollection<Produkt> produkty = new ObservableCollection<Produkt>
    {
        new Produkt("Procesor AMD Ryzen 5", 899, "Procesory", 4),
        new Produkt("Karta graficzna RTX 4060", 1649, "Karty graficzne", 0),
        new Produkt("Pamięć RAM 16 GB", 229, "Pamięci RAM", 12),
        new Produkt("Dysk SSD 1 TB", 349, "Dyski SSD", 7)
    };

    public ProductListPage()
    {
        InitializeComponent();
        ProductCollectionView.ItemsSource = produkty;
        RefreshCount();
    }

    private void ProductSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Produkt selectedProduct)
        {
            SelectedProductLabel.Text = $"Wybrano produkt: {selectedProduct.Nazwa}";
        }
        else
        {
            SelectedProductLabel.Text = "Wybrany produkt: Brak";
        }
    }

    private void AddProduct(object sender, EventArgs e)
    {
        int licznik = produkty.Count + 1;
        produkty.Add(new Produkt($"Nowy produkt {licznik}", 0, "Kategoria", 0));
        RefreshCount();
    }
    
    private async void DeleteProduct(object sender, EventArgs e)
    {
        if (ProductCollectionView.SelectedItem is Produkt selectedProduct)
        {
            produkty.Remove(selectedProduct);
            ProductCollectionView.SelectedItem = null;
            RefreshCount();
        }
        else
        {
            await DisplayAlertAsync("Usuń", "Najpierw wybierz produkt z listy", "OK");
        }
    }

    private void RefreshCount()
    {
        double wartosc = Produkt.ObliczWartoscMagazynu(produkty.ToList());
        ProductCountLabel.Text = $"Produktów: {produkty.Count}, wartość magazynu: {wartosc:f2} zł";
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        if (ProductCollectionView.SelectedItem is Produkt selectedProduct)
        {
            selectedProduct.Cena += 10;
            RefreshCount();
        }
    }
}