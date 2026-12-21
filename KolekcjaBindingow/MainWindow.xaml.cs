using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KolekcjaBindingow
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    
    public partial class MainWindow : Window
    {
        private ObservableCollection<Produkt> _listaProduktow = null;
        public MainWindow()
        {
            InitializeComponent();
            PrepareBinding();
        }

        private void PrepareBinding()
        {
            _listaProduktow = new ObservableCollection<Produkt>();
            _listaProduktow.Add(new Produkt("DL-06", "Sobczyk", 8, "Katowice 1"));
            _listaProduktow.Add(new Produkt("UR-01", "pióro wieczne", 75, "Katowice 2"));
            _listaProduktow.Add(new Produkt("KG-08", "Kłys", 1121, "Katowice 1"));
            _listaProduktow.Add(new Produkt("SL-09", "długopis kulkowy", 288, "Katowice 2"));
            dtgLista.ItemsSource = _listaProduktow;
        }

        private void UsunProdukt_Click(object sender, RoutedEventArgs e)
        {
            var toDelete = (Produkt)dtgLista.SelectedItem;
            MessageBox.Show("Czy na pewno chcesz usunąć produkt\n" + toDelete.ToString());
            _listaProduktow.Remove(toDelete);
           
        }

        private void DodajProdukt_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(LiczbaSztuk.Text, out int liczbaSztuk))
            {
                _listaProduktow.Add(new Produkt(Symbol.Text, Nazwa.Text, liczbaSztuk, Magazyn.Text));
                Symbol.Text = string.Empty;
                Nazwa.Text = string.Empty;
                LiczbaSztuk.Text = string.Empty;
                Magazyn.Text = string.Empty;
            }
           
        }
    }
}