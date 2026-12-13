using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using PlanerTreningow.Dane;
using PlanerTreningow.Modele;
using PlanerTreningow.Uslugi;

namespace PlanerTreningow.Widoki
{
    public partial class Widok_Planow : UserControl, I_Widok
    {
        private readonly Repozytorium_Planow Plany = new Repozytorium_Planow();
        private readonly Repozytorium_Pozycji_Planu Pozycje = new Repozytorium_Pozycji_Planu();
        private readonly Repozytorium_Cwiczen Cwiczenia = new Repozytorium_Cwiczen();

        private readonly ObservableCollection<Plan_Treningowy> Lista_Planow = new ObservableCollection<Plan_Treningowy>();
        private readonly ObservableCollection<Pozycja_Planu> Lista_Pozycji = new ObservableCollection<Pozycja_Planu>();

        public string Tytul
        {
            get
            {
                return "Plany treningowe";
            }
        }

        private static int Id_Uzytkownika
        {
            get
            {
                return Sesja.Zalogowany_Uzytkownik.Id;
            }
        }

        // Konstruktory
        public Widok_Planow()
        {
            InitializeComponent();
            Tabela_Planow.ItemsSource = Lista_Planow;
            Tabela_Pozycji.ItemsSource = Lista_Pozycji;
            Lista_Dni.ItemsSource = Pozycja_Planu.Nazwy_Dni;
        }

        // Metody
        public void Odswiez()
        {
            Lista_Cwiczen.ItemsSource = Cwiczenia.Pobierz_Wszystkie();

            Lista_Planow.Clear();
            foreach (Plan_Treningowy Temp_Plan in Plany.Pobierz_Dla_Uzytkownika(Id_Uzytkownika))
            {
                Lista_Planow.Add(Temp_Plan);
            }

            Resetuj_Plan();
        }

        // Funkcje pomocnicze
        private void Resetuj_Plan()
        {
            Tabela_Planow.SelectedItem = null;
            Tekst_Nazwa_Planu.Text = "";
            Tekst_Opis_Planu.Text = "";
            Pole_Czy_Aktywny.IsChecked = false;
            Wczytaj_Pozycje(null);
        }

        private void Wczytaj_Pozycje(Plan_Treningowy? plan)
        {
            Lista_Pozycji.Clear();
            Panel_Pozycji.IsEnabled = plan != null;

            if (plan == null)
            {
                Naglowek_Pozycji.Text = "Ćwiczenia w planie: zaznacz plan powyżej";
            }
            else
            {
                Naglowek_Pozycji.Text = $"Ćwiczenia w planie: {plan.Nazwa}";

                foreach (Pozycja_Planu Temp_Pozycja in Pozycje.Pobierz_Dla_Planu(plan.Id))
                {
                    Lista_Pozycji.Add(Temp_Pozycja);
                }
            }

            Resetuj_Pozycje();
        }

        private void Resetuj_Pozycje()
        {
            Tabela_Pozycji.SelectedItem = null;
            Lista_Cwiczen.SelectedIndex = -1;
            Lista_Dni.SelectedIndex = 0;
            Tekst_Kolejnosc.Text = (Lista_Pozycji.Count + 1).ToString();
            Tekst_Liczba_Serii.Text = "";
            Tekst_Liczba_Powtorzen.Text = "";
            Tekst_Czas_Minuty.Text = "";
        }

        private Pozycja_Planu Utworz_Pozycje_Z_Formularza(int id_planu, int id = 0)
        {
            if (Lista_Cwiczen.SelectedItem is not Cwiczenie Wybrane_Cwiczenie)
            {
                throw new ArgumentException("Wybierz ćwiczenie!");
            }

            byte Temp_Kolejnosc = Pomocnik_Formularza.Na_Byte(Pomocnik_Formularza.Liczba_Calkowita(Tekst_Kolejnosc, "Kolejność", true), "Kolejność") ?? 1;
            byte? Temp_Serie = Pomocnik_Formularza.Na_Byte(Pomocnik_Formularza.Liczba_Calkowita(Tekst_Liczba_Serii, "Serie", false), "Serie");
            short? Temp_Powtorzenia = Pomocnik_Formularza.Na_Short(Pomocnik_Formularza.Liczba_Calkowita(Tekst_Liczba_Powtorzen, "Powtórzenia", false), "Powtórzenia");
            short? Temp_Czas = Pomocnik_Formularza.Na_Short(Pomocnik_Formularza.Liczba_Calkowita(Tekst_Czas_Minuty, "Czas", false), "Czas");

            Pozycja_Planu Nowa_Pozycja = new Pozycja_Planu(id_planu, Wybrane_Cwiczenie.Id, (byte)(Lista_Dni.SelectedIndex + 1), Temp_Kolejnosc, Temp_Serie, Temp_Powtorzenia, Temp_Czas, id);
            Nowa_Pozycja.Nazwa_Cwiczenia = Wybrane_Cwiczenie.Nazwa;
            return Nowa_Pozycja;
        }

        // Zdarzenia: plany
        private void Zmiana_Zaznaczenia_Planu(object Zdarzenie, SelectionChangedEventArgs Argumenty)
        {
            if (Tabela_Planow.SelectedItem is not Plan_Treningowy Zaznaczony_Plan)
            {
                return;
            }

            Tekst_Nazwa_Planu.Text = Zaznaczony_Plan.Nazwa;
            Tekst_Opis_Planu.Text = Zaznaczony_Plan.Opis ?? "";
            Pole_Czy_Aktywny.IsChecked = Zaznaczony_Plan.Czy_Aktywny;

            try
            {
                Wczytaj_Pozycje(Zaznaczony_Plan);
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        private void Dodaj_Plan(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            try
            {
                Plan_Treningowy Nowy_Plan = new Plan_Treningowy(Id_Uzytkownika, Tekst_Nazwa_Planu.Text, Tekst_Opis_Planu.Text, Pole_Czy_Aktywny.IsChecked == true);
                Plany.Dodaj(Nowy_Plan);
                Odswiez();

                // Po dodaniu od razu zaznaczamy nowy plan, żeby można było dopisać ćwiczenia
                Tabela_Planow.SelectedItem = Lista_Planow.FirstOrDefault(Plan => Plan.Id == Nowy_Plan.Id);
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        private void Edytuj_Plan(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            if (Tabela_Planow.SelectedItem is not Plan_Treningowy Wybrany_Plan)
            {
                Pomocnik_Formularza.Pokaz_Informacje("Najpierw zaznacz plan w tabeli.");
                return;
            }

            try
            {
                Wybrany_Plan.Nazwa = Tekst_Nazwa_Planu.Text;
                Wybrany_Plan.Opis = Tekst_Opis_Planu.Text;
                Wybrany_Plan.Czy_Aktywny = Pole_Czy_Aktywny.IsChecked == true;

                Plany.Zaktualizuj(Wybrany_Plan);
                Odswiez();
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
                Odswiez();
            }
        }

        private void Usun_Plan(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            if (Tabela_Planow.SelectedItem is not Plan_Treningowy Wybrany_Plan)
            {
                Pomocnik_Formularza.Pokaz_Informacje("Najpierw zaznacz plan w tabeli.");
                return;
            }

            if (!Pomocnik_Formularza.Potwierdz_Usuniecie($"plan \"{Wybrany_Plan.Nazwa}\" razem z jego ćwiczeniami. Treningi wykonane według planu zostaną zachowane jako treningi wolne"))
            {
                return;
            }

            try
            {
                Plany.Usun(Wybrany_Plan.Id);
                Odswiez();
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        private void Wyczysc_Plan(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            Resetuj_Plan();
        }

        // Zdarzenia: pozycje planu
        private void Zmiana_Zaznaczenia_Pozycji(object Zdarzenie, SelectionChangedEventArgs Argumenty)
        {
            if (Tabela_Pozycji.SelectedItem is not Pozycja_Planu Zaznaczona_Pozycja)
            {
                return;
            }

            Lista_Cwiczen.SelectedItem = ((List<Cwiczenie>)Lista_Cwiczen.ItemsSource).FirstOrDefault(Cwiczenie => Cwiczenie.Id == Zaznaczona_Pozycja.Id_Cwiczenia);
            Lista_Dni.SelectedIndex = Zaznaczona_Pozycja.Dzien_Tygodnia - 1;
            Tekst_Kolejnosc.Text = Zaznaczona_Pozycja.Kolejnosc.ToString();
            Tekst_Liczba_Serii.Text = Zaznaczona_Pozycja.Liczba_Serii?.ToString() ?? "";
            Tekst_Liczba_Powtorzen.Text = Zaznaczona_Pozycja.Liczba_Powtorzen?.ToString() ?? "";
            Tekst_Czas_Minuty.Text = Zaznaczona_Pozycja.Czas_Minuty?.ToString() ?? "";
        }

        private void Dodaj_Pozycje(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            if (Tabela_Planow.SelectedItem is not Plan_Treningowy Wybrany_Plan)
            {
                return;
            }

            try
            {
                Pozycja_Planu Nowa_Pozycja = Utworz_Pozycje_Z_Formularza(Wybrany_Plan.Id);
                Pozycje.Dodaj(Nowa_Pozycja);
                Wczytaj_Pozycje(Wybrany_Plan);
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        private void Edytuj_Pozycje(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            if (Tabela_Planow.SelectedItem is not Plan_Treningowy Wybrany_Plan || Tabela_Pozycji.SelectedItem is not Pozycja_Planu Wybrana_Pozycja)
            {
                Pomocnik_Formularza.Pokaz_Informacje("Najpierw zaznacz ćwiczenie w planie.");
                return;
            }

            try
            {
                Pozycja_Planu Zmieniona_Pozycja = Utworz_Pozycje_Z_Formularza(Wybrany_Plan.Id, Wybrana_Pozycja.Id);
                Pozycje.Zaktualizuj(Zmieniona_Pozycja);
                Wczytaj_Pozycje(Wybrany_Plan);
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        private void Usun_Pozycje(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            if (Tabela_Planow.SelectedItem is not Plan_Treningowy Wybrany_Plan || Tabela_Pozycji.SelectedItem is not Pozycja_Planu Wybrana_Pozycja)
            {
                Pomocnik_Formularza.Pokaz_Informacje("Najpierw zaznacz ćwiczenie w planie.");
                return;
            }

            if (!Pomocnik_Formularza.Potwierdz_Usuniecie($"{Wybrana_Pozycja.Nazwa_Cwiczenia} z planu"))
            {
                return;
            }

            try
            {
                Pozycje.Usun(Wybrana_Pozycja.Id);
                Wczytaj_Pozycje(Wybrany_Plan);
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        private void Wyczysc_Pozycje(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            Resetuj_Pozycje();
        }
    }
}
