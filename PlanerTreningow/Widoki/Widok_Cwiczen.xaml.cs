using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using PlanerTreningow.Dane;
using PlanerTreningow.Modele;
using PlanerTreningow.Uslugi;

namespace PlanerTreningow.Widoki
{
    public partial class Widok_Cwiczen : UserControl, I_Widok
    {
        private readonly Repozytorium_Cwiczen Repozytorium = new Repozytorium_Cwiczen();
        private readonly Repozytorium_Kategorii Kategorie = new Repozytorium_Kategorii();
        private readonly Repozytorium_Sprzetu Sprzet = new Repozytorium_Sprzetu();

        // Kolekcja z ćwiczeniami wyświetlanymi w tabeli
        private readonly ObservableCollection<Cwiczenie> Cwiczenia = new ObservableCollection<Cwiczenie>();

        public string Tytul
        {
            get
            {
                return "Ćwiczenia";
            }
        }

        // Konstruktory
        public Widok_Cwiczen()
        {
            InitializeComponent();
            Tabela_Cwiczen.ItemsSource = Cwiczenia;
        }

        // Metody
        public void Odswiez()
        {
            Lista_Kategorii.ItemsSource = Kategorie.Pobierz_Wszystkie();
            Lista_Sprzetu.ItemsSource = Sprzet.Pobierz_Wszystkie();

            Cwiczenia.Clear();
            foreach (Cwiczenie Temp_Cwiczenie in Repozytorium.Pobierz_Wszystkie())
            {
                Cwiczenia.Add(Temp_Cwiczenie);
            }

            Resetuj_Formularz();
        }

        // Funkcje pomocnicze
        private void Resetuj_Formularz()
        {
            Tabela_Cwiczen.SelectedItem = null;
            Lista_Typow_Cwiczen.IsEnabled = true;
            Lista_Typow_Cwiczen.SelectedIndex = 0;
            Tekst_Nazwa.Text = "";
            Tekst_Opis.Text = "";
            Lista_Kategorii.SelectedIndex = -1;
            Lista_Poziomow.SelectedIndex = 0;
            Lista_Sprzetu.UnselectAll();
        }

        private int Wybrana_Kategoria()
        {
            if (Lista_Kategorii.SelectedItem is not Kategoria_Cwiczenia Kategoria)
            {
                throw new ArgumentException("Wybierz kategorię ćwiczenia!");
            }

            return Kategoria.Id;
        }

        private byte Wybrany_Poziom()
        {
            return (byte)(Lista_Poziomow.SelectedIndex + 1);
        }

        private List<int> Wybrany_Sprzet()
        {
            List<int> Wynik = new List<int>();

            foreach (Sprzet Temp_Sprzet in Lista_Sprzetu.SelectedItems)
            {
                Wynik.Add(Temp_Sprzet.Id);
            }

            return Wynik;
        }

        // Zdarzenia
        private void Zmiana_Zaznaczenia_W_Tabeli(object Zdarzenie, SelectionChangedEventArgs Argumenty)
        {
            if (Tabela_Cwiczen.SelectedItem is not Cwiczenie Zaznaczone_Cwiczenie)
            {
                return;
            }

            // Typu nie można zmienić podczas edycji istniejącego ćwiczenia
            Lista_Typow_Cwiczen.IsEnabled = false;

            if (Zaznaczone_Cwiczenie is Cwiczenie_Cardio)
            {
                Lista_Typow_Cwiczen.SelectedIndex = 1;
            }
            else
            {
                Lista_Typow_Cwiczen.SelectedIndex = 0;
            }

            Tekst_Nazwa.Text = Zaznaczone_Cwiczenie.Nazwa;
            Tekst_Opis.Text = Zaznaczone_Cwiczenie.Opis ?? "";
            Lista_Poziomow.SelectedIndex = Zaznaczone_Cwiczenie.Poziom_Trudnosci - 1;
            Lista_Kategorii.SelectedItem = ((List<Kategoria_Cwiczenia>)Lista_Kategorii.ItemsSource).FirstOrDefault(Kategoria => Kategoria.Id == Zaznaczone_Cwiczenie.Id_Kategorii);

            Lista_Sprzetu.UnselectAll();
            foreach (Sprzet Temp_Sprzet in Lista_Sprzetu.Items)
            {
                if (Zaznaczone_Cwiczenie.Id_Sprzetu.Contains(Temp_Sprzet.Id))
                {
                    Lista_Sprzetu.SelectedItems.Add(Temp_Sprzet);
                }
            }
        }

        private void Dodaj_Cwiczenie(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            try
            {
                string Temp_Typ = ((ComboBoxItem)Lista_Typow_Cwiczen.SelectedItem).Content.ToString() ?? "";

                // Fabryka tworzy obiekt właściwej klasy pochodnej
                Cwiczenie Nowe_Cwiczenie = Cwiczenie.Utworz(Temp_Typ, Wybrana_Kategoria(), Tekst_Nazwa.Text, Tekst_Opis.Text, Wybrany_Poziom());
                Nowe_Cwiczenie.Id_Sprzetu = Wybrany_Sprzet();

                Repozytorium.Dodaj(Nowe_Cwiczenie);
                Odswiez();
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        private void Edytuj_Cwiczenie(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            if (Tabela_Cwiczen.SelectedItem is not Cwiczenie Wybrane_Cwiczenie)
            {
                Pomocnik_Formularza.Pokaz_Informacje("Najpierw zaznacz ćwiczenie w tabeli.");
                return;
            }

            try
            {
                Wybrane_Cwiczenie.Nazwa = Tekst_Nazwa.Text;
                Wybrane_Cwiczenie.Opis = Tekst_Opis.Text;
                Wybrane_Cwiczenie.Id_Kategorii = Wybrana_Kategoria();
                Wybrane_Cwiczenie.Poziom_Trudnosci = Wybrany_Poziom();
                Wybrane_Cwiczenie.Id_Sprzetu = Wybrany_Sprzet();

                Repozytorium.Zaktualizuj(Wybrane_Cwiczenie);
                Odswiez();
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
                Odswiez();
            }
        }

        private void Usun_Cwiczenie(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            if (Tabela_Cwiczen.SelectedItem is not Cwiczenie Wybrane_Cwiczenie)
            {
                Pomocnik_Formularza.Pokaz_Informacje("Najpierw zaznacz ćwiczenie w tabeli.");
                return;
            }

            if (!Pomocnik_Formularza.Potwierdz_Usuniecie(Wybrane_Cwiczenie.Nazwa))
            {
                return;
            }

            try
            {
                Repozytorium.Usun(Wybrane_Cwiczenie.Id);
                Cwiczenia.Remove(Wybrane_Cwiczenie);
                Resetuj_Formularz();
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        private void Wyczysc_Formularz(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            Resetuj_Formularz();
        }
    }
}
