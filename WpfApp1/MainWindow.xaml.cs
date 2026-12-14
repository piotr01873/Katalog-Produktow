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
using System.Collections.ObjectModel;
using System.Net.Http.Headers;
using System.Collections.Generic;
using System.ComponentModel;
using System.Collections.Concurrent;

namespace KatalogProduktow4K
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //jeżeli potrzebujemy skorzystać z czegoś przez data binding, to musi publiczne i 
        //musi być własnością (property), a nie polem (field) - musi mieć get i set
        public ObservableCollection<Produkt> produkty { get; set; } = new ObservableCollection<Produkt>();
        private ICollectionView widok;
        public MainWindow()
        {
            InitializeComponent();
            KategorieComboBox.ItemsSource = new string[] { "Elektronika", "Odzież", "Książki", "Meble" };
            KategorieComboBox.SelectedIndex = 0;
            produkty.Add(new Produkt { Nazwa = "Laptop", Cena = 3500, Ilosc = 5, Kategoria = "Elektronika" });
            produkty.Add(new Produkt { Nazwa = "Koszula", Cena = 120, Ilosc = 10, Kategoria = "Odzież" });
            produkty.Add(new Produkt { Nazwa = "Słuchawki", Cena = 250, Ilosc = 0, Kategoria = "Elektronika" });
            produkty.Add(new Produkt { Nazwa = "Monitor", Cena = 900, Ilosc = 3, Kategoria = "Elektronika" });
            produkty.Add(new Produkt { Nazwa = "Kurtka", Cena = 450, Ilosc = 2, Kategoria = "Odzież" });
            produkty.Add(new Produkt { Nazwa = "Lalka (powieść)", Cena = 39, Ilosc = 25, Kategoria = "Książki" });
            produkty.Add(new Produkt { Nazwa = "Atlas świata", Cena = 89, Ilosc = 0, Kategoria = "Książki" });
            produkty.Add(new Produkt { Nazwa = "Krzesło biurowe", Cena = 650, Ilosc = 4, Kategoria = "Meble" });

            List<Produkt> tanieProdukty = new List<Produkt>();
            foreach (Produkt p in produkty)
            {
                if (p.Cena < 100)
                {
                    tanieProdukty.Add(p);
                }
            }
            //albo w formie LINQ:
            var tanieProduktyLinq = produkty.Where(p => p.Cena < 100).ToList();
            //mogę to jeszcze posortować po cenie rosnąco:
            var tanieProduktyLinqSorted = tanieProduktyLinq.OrderBy(p => p.Cena).ToList();
            //ListaProduktow.ItemsSource = produkty;
            //produkty z kategorii "Elektronika" do innej listy:
            var elektronikaProdukty = produkty.Where(p => p.Kategoria == "Elektronika").ToList();
            //jeśli nie wiesz czy w kolekcji coś jest to możesz użyć FirstOrDefault,
            //który zwróci null jeśli nie znajdzie elementu
            var pierwszyProdukt = produkty.FirstOrDefault(p => p.Kategoria == "Elektronika");
            //zamiast przypisywać itemsource możemmy ustalić kontekst danych dla całego okna,
            //wtedy wszystkie kontrolki w tym oknie mogą korzystać z tego kontekstu
            //i przez to czytać dane z właściwości tego okna (czyli z MainWindow)
            //takie jak public ObservableCollection<Produkt> produkty { get; set; }
            DataContext = this;
            widok = CollectionViewSource.GetDefaultView(produkty);
            widok.Filter = PasujeDoFiltra;
            FiltrKategoriiComboBox.ItemsSource = new string[] { "Wszystkie", "Elektronika", "Odzież", "Książki", "Meble" };
            FiltrKategoriiComboBox.SelectedIndex = 0;
            SortowanieComboBox.ItemsSource = new string[] { "Brak", "Alfabetycznie", "Cena rosnąco", "Cena malejąco" };
            SortowanieComboBox.SelectedIndex = 0;
        }

        private bool PasujeDoFiltra(object o)
        {
            if (o is not Produkt p) return false;
            string szukanaNazwa = SzukajTextBox.Text.Trim().ToLower();
            bool nazwaPasuje = string.IsNullOrEmpty(szukanaNazwa) || p.Nazwa.ToLower().Contains(szukanaNazwa);
            bool katergoriaPasuje = FiltrKategoriiComboBox.SelectedItem as string == "Wszystkie" || p.Kategoria == FiltrKategoriiComboBox.SelectedItem as string;
            return nazwaPasuje && katergoriaPasuje;
        }

        private void SzukajTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            widok?.Refresh();
        }
        private void FiltrKategoriiComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            widok?.Refresh();
        }
        private void Oblicz(object sender, RoutedEventArgs e)
        {
            // || cena < 0 — TryParse przepuści -5, więc ujemne trzeba odrzucić osobno
            if (!double.TryParse(CenaTextBox.Text, out double cena) || cena < 0)
            {
                WynikTextBlock.Text = "Niepoprawna wartość ceny";
                return;
            }
            if (!int.TryParse(IloscTextBox.Text, out int ilosc) || ilosc < 0)
            {
                WynikTextBlock.Text = "Niepoprawna wartość ilości";
                return;
            }

            // ItemsSource to tablica string, więc SelectedItem jest stringiem (albo null)
            string kategoria = KategorieComboBox.SelectedItem as string ?? "brak kategorii";

            double wartoscZamowienia = cena * ilosc;
            // IsChecked jest typu bool? (trzy stany), stąd porównanie z true
            if (PromocjaCheckBox.IsChecked == true)
            {
                wartoscZamowienia *= 0.9;   // promocja -10%
            }

            // F2 = dwa miejsca po przecinku, separator zgodny z ustawieniami systemu
            WynikTextBlock.Text = $"{NazwaTextBox.Text} ({kategoria}): {wartoscZamowienia:F2} zł";
        }

        private void DodajProdukt(object sender, RoutedEventArgs e)
        {
            string nazwa = NazwaTextBox.Text;
            double cena = double.Parse(CenaTextBox.Text);
            int ilosc = int.Parse(IloscTextBox.Text);
            string kategoria = KategorieComboBox.SelectedItem as string ?? "brak kategorii";

            produkty.Add(new Produkt { Nazwa = nazwa, Cena = cena, Ilosc = ilosc, Kategoria = kategoria });

        }

        private void UsunProdukt(object sender, RoutedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is Produkt wybranyProdukt)
            {
                MessageBoxResult wynik =
                    MessageBox.Show($"Czy na pewno chcesz usunąć produkt: {wybranyProdukt.Nazwa}?",
                    "Potwierdzenie", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (wynik == MessageBoxResult.Yes)
                {
                    produkty.Remove(wybranyProdukt);
                }
            }
            else
            {
                MessageBox.Show("Nie wybrano produktu do usunięcia.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PokazZaznaczony(object sender, SelectionChangedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is not Produkt p) return;
            //tego juz nie musimy sprawdzać, bo w if sprawdzamy czy jest to Produkt
            //Produkt p = ListaProduktow.SelectedItem as Produkt;
            NazwaTextBox.Text = p.Nazwa;
            CenaTextBox.Text = p.Cena.ToString("F2");
            IloscTextBox.Text = p.Ilosc.ToString();
        }

        private void Zapisz(object sender, RoutedEventArgs e)
        {
            //sprawdz czy mamy prawidłowo zaznaczony na liście produkt,
            //bo jeśli nie to nie zapisujemy
            if (ListaProduktow.SelectedItem is not Produkt p) return;
            //po drugie parsujemy cene i ilosc, bo to są stringi w TextBoxach
            if (!double.TryParse(CenaTextBox.Text, out double cena) || cena < 0) return;
            if (!int.TryParse(IloscTextBox.Text, out int ilosc) || ilosc < 0) return;
            string nazwa = NazwaTextBox.Text;
            //aktualizujemy właściwości obiektu Produkt, który jest w kolekcji ObservableCollection
            p.Nazwa = nazwa;
            p.Cena = cena;
            p.Ilosc = ilosc;
            WynikTextBlock.Text = $"Zapisano zmiany dla produktu: {p.Nazwa}";
        }
        private void LinqTest(object sender, RoutedEventArgs e)
        {
            //selectem zmieniamy produkt na jego nazwe
            //(wybieramy sobie nazwę z obiektu Produkt)
            //zmienna będzie zawierała wszystkie nazwy produktów,
            //których ilość jest równa 0
            //najpierw wybierz produkty które mają ilość równą 0
            List<Produkt> braki = produkty.Where(p => p.Ilosc == 0).ToList();
            //a następnie wybierz ich nazwy
            List<String> brakiNazwy = braki.Select(p => p.Nazwa).ToList();
            //połącz wszystkie nazwy produktów w jeden string, oddzielając je przecinkiem
            string brakNaStanie = String.Join(", ", brakiNazwy);

            //zabawka może być produktem, albo null jeśli nie znajdzie takiego produktu
            Produkt? zabawka = produkty.FirstOrDefault(p => p.Kategoria == "Zabawki");
            //zawsze jak uzyjemy FirstOrDefault to musimy sprawdzić czy wynik nie jest null,
            //bo może nie znaleść takiego produktu
            //do zabawkaNazwa zapisz nazwe z obiektu albo "brak" jeśli zabawka jest null
            string zabawkaNazwa = zabawka == null ? "brak" : zabawka.Nazwa;

            string finalnyTekst = String.Empty;
            finalnyTekst += "Braki na stanie: " + brakNaStanie + "\n";
            finalnyTekst += "Ilość elektroniki: " + produkty.Where(p => p.Kategoria == "Elektronika").Count() + "\n";
            finalnyTekst += "Droższe niż 5000 zł: " + produkty.Any(p => p.Cena > 5000) + "\n";
            finalnyTekst += "Pierwsza zabawka: " + zabawkaNazwa + "\n";

            MessageBox.Show(finalnyTekst, "Wyniki LINQ", MessageBoxButton.OK, MessageBoxImage.Information);

        }

        private void SortowanieComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (widok == null) return;
            switch (SortowanieComboBox.SelectedItem as string)
            {
                case "Alfabetycznie":
                    widok.SortDescriptions.Clear();
                    widok.SortDescriptions.Add(new SortDescription(nameof(Produkt.Nazwa), ListSortDirection.Ascending));
                    break;
                case "Cena rosnąco":
                    widok.SortDescriptions.Clear();
                    widok.SortDescriptions.Add(new SortDescription(nameof(Produkt.Cena), ListSortDirection.Ascending));
                    break;
                case "Cena malejąco":
                    widok.SortDescriptions.Clear();
                    widok.SortDescriptions.Add(new SortDescription(nameof(Produkt.Cena), ListSortDirection.Descending));
                    break;
                default:
                    widok.SortDescriptions.Clear();
                    break;
            }
        }
    }
}