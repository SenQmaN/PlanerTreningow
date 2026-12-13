using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using PlanerTreningow.Dane;
using PlanerTreningow.Modele;
using PlanerTreningow.Uslugi;

namespace PlanerTreningow.Widoki
{
    public partial class Widok_Celow : UserControl, I_Widok
    {
        private readonly Repozytorium_Celow Repozytorium = new Repozytorium_Celow();
        private readonly Repozytorium_Cwiczen Cwiczenia = new Repozytorium_Cwiczen();
        private readonly ObservableCollection<Cel> Cele = new ObservableCollection<Cel>();
        private List<Cwiczenie> Wszystkie_Cwiczenia = new List<Cwiczenie>();

        public string Tytul
        {
            get
            {
                return "Cele";
            }
        }

        // Konstruktory
        public Widok_Celow()
        {
            InitializeComponent();
            Tabela_Celow.ItemsSource = Cele;
            Lista_Typow_Celow.ItemsSource = Cel.Typy_Celow;
            Lista_Statusow.ItemsSource = Cel.Statusy;
        }

        // Metody
        public void Odswiez()
        {
            Wszystkie_Cwiczenia = Cwiczenia.Pobierz_Wszystkie();
            Lista_Cwiczen.ItemsSource = Wszystkie_Cwiczenia;

            Cele.Clear();
            foreach (Cel Temp_Cel in Repozytorium.Pobierz_Dla_Uzytkownika(Sesja.Zalogowany_Uzytkownik.Id))
            {
                Cele.Add(Temp_Cel);
            }

            Resetuj_Formularz();
        }

        // Funkcje pomocnicze
        private void Resetuj_Formularz()
        {
            Tabela_Celow.SelectedItem = null;
            Lista_Typow_Celow.SelectedIndex = 0;
            Lista_Cwiczen.SelectedIndex = -1;
            Tekst_Wartosc.Text = "";
            Data_Rozpoczecia.SelectedDate = DateTime.Today;
            Termin_Realizacji.SelectedDate = null;
            Lista_Statusow.SelectedIndex = 0;
        }

        private Cel Utworz_Cel_Z_Formularza(int id = 0)
        {
            string Temp_Typ = Lista_Typow_Celow.SelectedItem as string ?? "";

            int? Temp_Id_Cwiczenia = null;
            if (Temp_Typ != Cel.Typ_Waga_Ciala && Lista_Cwiczen.SelectedItem is Cwiczenie Wybrane_Cwiczenie)
            {
                Temp_Id_Cwiczenia = Wybrane_Cwiczenie.Id;
            }

            decimal Temp_Wartosc = Pomocnik_Formularza.Liczba_Dziesietna(Tekst_Wartosc, "Wartość docelowa", true) ?? 0M;
            DateTime Temp_Data_Rozpoczecia = Data_Rozpoczecia.SelectedDate ?? DateTime.Today;
            string Temp_Status = Lista_Statusow.SelectedItem as string ?? Cel.Statusy[0];

            return new Cel(Sesja.Zalogowany_Uzytkownik.Id, Temp_Id_Cwiczenia, Temp_Typ, Temp_Wartosc, Temp_Data_Rozpoczecia, Termin_Realizacji.SelectedDate, Temp_Status, id);
        }

        // Zdarzenia
        private void Zmiana_Typu_Celu(object Zdarzenie, SelectionChangedEventArgs Argumenty)
        {
            string Temp_Typ = Lista_Typow_Celow.SelectedItem as string ?? "";
            bool Czy_Wagowy = Temp_Typ == Cel.Typ_Waga_Ciala;

            // Cel wagowy nie dotyczy żadnego ćwiczenia
            Lista_Cwiczen.IsEnabled = !Czy_Wagowy;
            if (Czy_Wagowy)
            {
                Lista_Cwiczen.SelectedIndex = -1;
            }

            if (Temp_Typ == "Powtórzenia")
            {
                Etykieta_Wartosci.Content = "Wartość docelowa, powtórzenia:";
            }
            else if (Temp_Typ == "Czas")
            {
                Etykieta_Wartosci.Content = "Wartość docelowa, minuty:";
            }
            else
            {
                Etykieta_Wartosci.Content = "Wartość docelowa, kg:";
            }
        }

        private void Zmiana_Zaznaczenia_W_Tabeli(object Zdarzenie, SelectionChangedEventArgs Argumenty)
        {
            if (Tabela_Celow.SelectedItem is not Cel Zaznaczony_Cel)
            {
                return;
            }

            Lista_Typow_Celow.SelectedItem = Zaznaczony_Cel.Typ_Celu;
            Lista_Cwiczen.SelectedItem = Wszystkie_Cwiczenia.FirstOrDefault(Cwiczenie => Cwiczenie.Id == Zaznaczony_Cel.Id_Cwiczenia);
            Tekst_Wartosc.Text = Pomocnik_Formularza.Tekst_Liczby(Zaznaczony_Cel.Wartosc_Docelowa);
            Data_Rozpoczecia.SelectedDate = Zaznaczony_Cel.Data_Rozpoczecia;
            Termin_Realizacji.SelectedDate = Zaznaczony_Cel.Termin_Realizacji;
            Lista_Statusow.SelectedItem = Zaznaczony_Cel.Status;
        }

        private void Dodaj_Cel(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            try
            {
                Repozytorium.Dodaj(Utworz_Cel_Z_Formularza());
                Odswiez();
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        private void Edytuj_Cel(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            if (Tabela_Celow.SelectedItem is not Cel Wybrany_Cel)
            {
                Pomocnik_Formularza.Pokaz_Informacje("Najpierw zaznacz cel w tabeli.");
                return;
            }

            try
            {
                Repozytorium.Zaktualizuj(Utworz_Cel_Z_Formularza(Wybrany_Cel.Id));
                Odswiez();
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        private void Usun_Cel(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            if (Tabela_Celow.SelectedItem is not Cel Wybrany_Cel)
            {
                Pomocnik_Formularza.Pokaz_Informacje("Najpierw zaznacz cel w tabeli.");
                return;
            }

            if (!Pomocnik_Formularza.Potwierdz_Usuniecie($"cel \"{Wybrany_Cel.Opis_Celu}\""))
            {
                return;
            }

            try
            {
                Repozytorium.Usun(Wybrany_Cel.Id);
                Odswiez();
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
