using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using PlanerTreningow.Dane;
using PlanerTreningow.Modele;
using PlanerTreningow.Uslugi;

namespace PlanerTreningow.Widoki
{
    public partial class Widok_Treningow : UserControl, I_Widok
    {
        private const string Trening_Wolny = "Trening wolny";

        private readonly Repozytorium_Treningow Treningi = new Repozytorium_Treningow();
        private readonly Repozytorium_Serii Serie = new Repozytorium_Serii();
        private readonly Repozytorium_Planow Plany = new Repozytorium_Planow();
        private readonly Repozytorium_Cwiczen Cwiczenia = new Repozytorium_Cwiczen();

        private readonly ObservableCollection<Trening> Lista_Treningow = new ObservableCollection<Trening>();
        private readonly ObservableCollection<Wykonana_Seria> Lista_Serii = new ObservableCollection<Wykonana_Seria>();
        private List<Cwiczenie> Wszystkie_Cwiczenia = new List<Cwiczenie>();

        public string Tytul
        {
            get
            {
                return "Treningi";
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
        public Widok_Treningow()
        {
            InitializeComponent();
            Tabela_Treningow.ItemsSource = Lista_Treningow;
            Tabela_Serii.ItemsSource = Lista_Serii;
        }

        // Metody
        public void Odswiez()
        {
            Wszystkie_Cwiczenia = Cwiczenia.Pobierz_Wszystkie();
            Lista_Cwiczen.ItemsSource = Wszystkie_Cwiczenia;

            // Pierwsza pozycja listy oznacza trening bez planu
            List<object> Temp_Plany = new List<object> { Trening_Wolny };
            Temp_Plany.AddRange(Plany.Pobierz_Dla_Uzytkownika(Id_Uzytkownika));
            Lista_Planow.ItemsSource = Temp_Plany;

            Lista_Treningow.Clear();
            foreach (Trening Temp_Trening in Treningi.Pobierz_Dla_Uzytkownika(Id_Uzytkownika))
            {
                Lista_Treningow.Add(Temp_Trening);
            }

            Resetuj_Trening();
        }

        // Funkcje pomocnicze
        private void Resetuj_Trening()
        {
            Tabela_Treningow.SelectedItem = null;
            Data_Treningu.SelectedDate = DateTime.Today;
            Tekst_Godzina.Text = DateTime.Now.ToString("HH:mm");

            // Domyślnie podpowiadamy aktywny plan
            Lista_Planow.SelectedItem = ((List<object>)Lista_Planow.ItemsSource).OfType<Plan_Treningowy>().FirstOrDefault(Plan => Plan.Czy_Aktywny) ?? (object)Trening_Wolny;

            Tekst_Czas_Trwania.Text = "";
            Lista_Samopoczucia.SelectedIndex = 0;
            Tekst_Notatki.Text = "";
            Wczytaj_Serie(null);
        }

        private void Wczytaj_Serie(Trening? trening)
        {
            Lista_Serii.Clear();
            Panel_Serii.IsEnabled = trening != null;

            if (trening == null)
            {
                Naglowek_Serii.Text = "Serie: zaznacz trening powyżej";
            }
            else
            {
                Naglowek_Serii.Text = $"Serie treningu z {trening.Data_Treningu:dd.MM.yyyy HH:mm}";

                foreach (Wykonana_Seria Temp_Seria in Serie.Pobierz_Dla_Treningu(trening.Id))
                {
                    Lista_Serii.Add(Temp_Seria);
                }
            }

            Pokaz_Wynik_Treningu();
            Resetuj_Serie();
        }

        // Wynik każdego ćwiczenia liczy obiekt odpowiedniej klasy, siłowe w kg, cardio w minutach
        private void Pokaz_Wynik_Treningu()
        {
            List<string> Wyniki = new List<string>();

            foreach (IGrouping<int, Wykonana_Seria> Grupa in Lista_Serii.GroupBy(Seria => Seria.Id_Cwiczenia))
            {
                Cwiczenie? Temp_Cwiczenie = Wszystkie_Cwiczenia.FirstOrDefault(Cwiczenie => Cwiczenie.Id == Grupa.Key);

                if (Temp_Cwiczenie != null)
                {
                    Wyniki.Add($"{Temp_Cwiczenie.Nazwa}: {Temp_Cwiczenie.Opisz_Wynik(Grupa)}");
                }
            }

            if (Wyniki.Count == 0)
            {
                Tekst_Wynik_Treningu.Text = "";
            }
            else
            {
                Tekst_Wynik_Treningu.Text = "Wynik treningu: " + string.Join("; ", Wyniki);
            }
        }

        private void Resetuj_Serie()
        {
            Tabela_Serii.SelectedItem = null;
            Lista_Cwiczen.SelectedIndex = -1;
            Tekst_Numer_Serii.Text = "1";
            Tekst_Powtorzenia.Text = "";
            Tekst_Ciezar.Text = "";
            Tekst_Czas_Sekundy.Text = "";
        }

        private Trening Utworz_Trening_Z_Formularza(int id = 0)
        {
            if (Data_Treningu.SelectedDate == null)
            {
                throw new ArgumentException("Wybierz datę treningu!");
            }

            if (!TimeSpan.TryParseExact(Tekst_Godzina.Text.Trim(), "h\\:mm", CultureInfo.InvariantCulture, out TimeSpan Temp_Godzina))
            {
                throw new ArgumentException("Godzina musi mieć format GG:MM, np. 18:30!");
            }

            int? Temp_Id_Planu = null;
            if (Lista_Planow.SelectedItem is Plan_Treningowy Wybrany_Plan)
            {
                Temp_Id_Planu = Wybrany_Plan.Id;
            }

            short Temp_Czas = Pomocnik_Formularza.Na_Short(Pomocnik_Formularza.Liczba_Calkowita(Tekst_Czas_Trwania, "Czas", true), "Czas") ?? 0;

            byte? Temp_Samopoczucie = null;
            if (Lista_Samopoczucia.SelectedIndex > 0)
            {
                Temp_Samopoczucie = (byte)Lista_Samopoczucia.SelectedIndex;
            }

            return new Trening(Id_Uzytkownika, Temp_Id_Planu, Data_Treningu.SelectedDate.Value.Date + Temp_Godzina, Temp_Czas, Temp_Samopoczucie, Tekst_Notatki.Text, id);
        }

        private Wykonana_Seria Utworz_Serie_Z_Formularza(int id_treningu, int id = 0)
        {
            if (Lista_Cwiczen.SelectedItem is not Cwiczenie Wybrane_Cwiczenie)
            {
                throw new ArgumentException("Wybierz ćwiczenie!");
            }

            byte Temp_Numer = Pomocnik_Formularza.Na_Byte(Pomocnik_Formularza.Liczba_Calkowita(Tekst_Numer_Serii, "Numer serii", true), "Numer serii") ?? 1;
            short? Temp_Powtorzenia = null;
            decimal? Temp_Ciezar = null;
            int? Temp_Czas = null;

            if (Wybrane_Cwiczenie is Cwiczenie_Cardio)
            {
                Temp_Czas = Pomocnik_Formularza.Liczba_Calkowita(Tekst_Czas_Sekundy, "Czas", true);
            }
            else
            {
                Temp_Powtorzenia = Pomocnik_Formularza.Na_Short(Pomocnik_Formularza.Liczba_Calkowita(Tekst_Powtorzenia, "Powtórzenia", true), "Powtórzenia");
                Temp_Ciezar = Pomocnik_Formularza.Liczba_Dziesietna(Tekst_Ciezar, "Ciężar", false);
            }

            Wykonana_Seria Nowa_Seria = new Wykonana_Seria(id_treningu, Wybrane_Cwiczenie.Id, Temp_Numer, Temp_Powtorzenia, Temp_Ciezar, Temp_Czas, id);
            Nowa_Seria.Nazwa_Cwiczenia = Wybrane_Cwiczenie.Nazwa;

            // Każdy rodzaj ćwiczenia sam sprawdza, czy seria ma potrzebne dane
            Wybrane_Cwiczenie.Sprawdz_Serie(Nowa_Seria);
            return Nowa_Seria;
        }

        // Zdarzenia: treningi
        private void Zmiana_Zaznaczenia_Treningu(object Zdarzenie, SelectionChangedEventArgs Argumenty)
        {
            if (Tabela_Treningow.SelectedItem is not Trening Zaznaczony_Trening)
            {
                return;
            }

            Data_Treningu.SelectedDate = Zaznaczony_Trening.Data_Treningu.Date;
            Tekst_Godzina.Text = Zaznaczony_Trening.Data_Treningu.ToString("HH:mm");

            List<object> Temp_Plany = (List<object>)Lista_Planow.ItemsSource;
            Lista_Planow.SelectedItem = Temp_Plany.OfType<Plan_Treningowy>().FirstOrDefault(Plan => Plan.Id == Zaznaczony_Trening.Id_Planu) ?? (object)Trening_Wolny;

            Tekst_Czas_Trwania.Text = Zaznaczony_Trening.Czas_Trwania_Min.ToString();
            Lista_Samopoczucia.SelectedIndex = Zaznaczony_Trening.Samopoczucie ?? 0;
            Tekst_Notatki.Text = Zaznaczony_Trening.Notatki ?? "";

            try
            {
                Wczytaj_Serie(Zaznaczony_Trening);
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        private void Dodaj_Trening(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            try
            {
                Trening Nowy_Trening = Utworz_Trening_Z_Formularza();
                Treningi.Dodaj(Nowy_Trening);
                Odswiez();

                // Zaznaczamy nowy trening, żeby od razu dopisać serie
                Tabela_Treningow.SelectedItem = Lista_Treningow.FirstOrDefault(Trening => Trening.Id == Nowy_Trening.Id);
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        private void Edytuj_Trening(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            if (Tabela_Treningow.SelectedItem is not Trening Wybrany_Trening)
            {
                Pomocnik_Formularza.Pokaz_Informacje("Najpierw zaznacz trening w tabeli.");
                return;
            }

            try
            {
                Trening Zmieniony_Trening = Utworz_Trening_Z_Formularza(Wybrany_Trening.Id);
                Treningi.Zaktualizuj(Zmieniony_Trening);
                Odswiez();
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        private void Usun_Trening(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            if (Tabela_Treningow.SelectedItem is not Trening Wybrany_Trening)
            {
                Pomocnik_Formularza.Pokaz_Informacje("Najpierw zaznacz trening w tabeli.");
                return;
            }

            if (!Pomocnik_Formularza.Potwierdz_Usuniecie($"trening z {Wybrany_Trening.Data_Treningu:dd.MM.yyyy HH:mm} razem z jego seriami"))
            {
                return;
            }

            try
            {
                Treningi.Usun(Wybrany_Trening.Id);
                Odswiez();
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        private void Wyczysc_Trening(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            Resetuj_Trening();
        }

        // Zdarzenia: serie
        private void Zmiana_Cwiczenia_Serii(object Zdarzenie, SelectionChangedEventArgs Argumenty)
        {
            // Pokazujemy pola odpowiednie dla rodzaju ćwiczenia
            if (Lista_Cwiczen.SelectedItem is Cwiczenie_Cardio)
            {
                Panel_Silowe.Visibility = Visibility.Collapsed;
                Panel_Cardio.Visibility = Visibility.Visible;
            }
            else
            {
                Panel_Silowe.Visibility = Visibility.Visible;
                Panel_Cardio.Visibility = Visibility.Collapsed;
            }

            // Dla nowej serii podpowiadamy kolejny numer
            if (Tabela_Serii.SelectedItem == null && Lista_Cwiczen.SelectedItem is Cwiczenie Wybrane_Cwiczenie)
            {
                int Liczba_Serii = Lista_Serii.Count(Seria => Seria.Id_Cwiczenia == Wybrane_Cwiczenie.Id);
                Tekst_Numer_Serii.Text = (Liczba_Serii + 1).ToString();
            }
        }

        private void Zmiana_Zaznaczenia_Serii(object Zdarzenie, SelectionChangedEventArgs Argumenty)
        {
            if (Tabela_Serii.SelectedItem is not Wykonana_Seria Zaznaczona_Seria)
            {
                return;
            }

            Lista_Cwiczen.SelectedItem = Wszystkie_Cwiczenia.FirstOrDefault(Cwiczenie => Cwiczenie.Id == Zaznaczona_Seria.Id_Cwiczenia);
            Tekst_Numer_Serii.Text = Zaznaczona_Seria.Numer_Serii.ToString();
            Tekst_Powtorzenia.Text = Zaznaczona_Seria.Liczba_Powtorzen?.ToString() ?? "";
            Tekst_Ciezar.Text = Pomocnik_Formularza.Tekst_Liczby(Zaznaczona_Seria.Ciezar_Kg);
            Tekst_Czas_Sekundy.Text = Zaznaczona_Seria.Czas_Sekundy?.ToString() ?? "";
        }

        private void Dodaj_Serie(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            if (Tabela_Treningow.SelectedItem is not Trening Wybrany_Trening)
            {
                return;
            }

            try
            {
                Wykonana_Seria Nowa_Seria = Utworz_Serie_Z_Formularza(Wybrany_Trening.Id);
                Serie.Dodaj(Nowa_Seria);

                // Zostawiamy wybrane ćwiczenie i podpowiadamy numer następnej serii
                Cwiczenie? Ostatnie_Cwiczenie = Lista_Cwiczen.SelectedItem as Cwiczenie;
                Wczytaj_Serie(Wybrany_Trening);
                Lista_Cwiczen.SelectedItem = Ostatnie_Cwiczenie;
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        private void Edytuj_Serie(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            if (Tabela_Treningow.SelectedItem is not Trening Wybrany_Trening || Tabela_Serii.SelectedItem is not Wykonana_Seria Wybrana_Seria)
            {
                Pomocnik_Formularza.Pokaz_Informacje("Najpierw zaznacz serię w tabeli.");
                return;
            }

            try
            {
                Wykonana_Seria Zmieniona_Seria = Utworz_Serie_Z_Formularza(Wybrany_Trening.Id, Wybrana_Seria.Id);
                Serie.Zaktualizuj(Zmieniona_Seria);
                Wczytaj_Serie(Wybrany_Trening);
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        private void Usun_Serie(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            if (Tabela_Treningow.SelectedItem is not Trening Wybrany_Trening || Tabela_Serii.SelectedItem is not Wykonana_Seria Wybrana_Seria)
            {
                Pomocnik_Formularza.Pokaz_Informacje("Najpierw zaznacz serię w tabeli.");
                return;
            }

            if (!Pomocnik_Formularza.Potwierdz_Usuniecie($"serię {Wybrana_Seria.Numer_Serii}: {Wybrana_Seria.Nazwa_Cwiczenia}"))
            {
                return;
            }

            try
            {
                Serie.Usun(Wybrana_Seria.Id);
                Wczytaj_Serie(Wybrany_Trening);
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        private void Wyczysc_Serie(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            Resetuj_Serie();
        }
    }
}
