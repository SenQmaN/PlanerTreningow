using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using PlanerTreningow.Uslugi;
using PlanerTreningow.Widoki;

namespace PlanerTreningow.Okna
{
    public partial class Okno_Glowne : Window
    {
        private readonly DispatcherTimer Zegar_Stopki;

        // Konstruktory
        public Okno_Glowne()
        {
            InitializeComponent();

            Tekst_Zalogowany_Uzytkownik.Text = $"Zalogowano: {Sesja.Zalogowany_Uzytkownik.Podsumowanie} ({Sesja.Zalogowany_Uzytkownik.Login})";

            // Konfiguracja i uruchomienie zegara dla stopki
            Aktualizuj_Czas_W_Stopce();
            Zegar_Stopki = new DispatcherTimer();
            Zegar_Stopki.Interval = TimeSpan.FromSeconds(1);
            Zegar_Stopki.Tick += Stopka_Zegar;
            Zegar_Stopki.Start();

            // Wczytanie danych pierwszej zakładki po otwarciu okna
            Loaded += Okno_Zaladowane;
        }

        // Funkcje pomocnicze
        private void Aktualizuj_Czas_W_Stopce()
        {
            Tekst_Aktualna_Data_I_Godzina.Text = $"{DateTime.Now:dd.MM.yyyy HH:mm:ss}";
        }

        private void Odswiez_Biezaca_Zakladke()
        {
            if (Zakladki.SelectedItem is TabItem Wybrana_Zakladka && Wybrana_Zakladka.Content is I_Widok Widok)
            {
                try
                {
                    Widok.Odswiez();
                }
                catch (Exception Blad)
                {
                    MessageBox.Show($"Błąd podczas odczytu danych z bazy:\n\n{Blad.Message}", $"Błąd: {Widok.Tytul}", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Zdarzenia
        private void Okno_Zaladowane(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            Odswiez_Biezaca_Zakladke();
        }

        private void Stopka_Zegar(object? Zdarzenie, EventArgs Argumenty)
        {
            Aktualizuj_Czas_W_Stopce();
        }

        private void Zmiana_Zakladki(object Zdarzenie, SelectionChangedEventArgs Argumenty)
        {
            // Zdarzenie wywołują też tabele i listy w zakładkach, reagujemy tylko na zmianę zakładki
            if (Argumenty.OriginalSource != Zakladki)
            {
                return;
            }

            Odswiez_Biezaca_Zakladke();
        }

        private void Odswiez_Dane(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            Odswiez_Biezaca_Zakladke();
        }

        private void Wyloguj(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            Zegar_Stopki.Stop();
            Sesja.Wyloguj();

            Okno_Logowania Nowe_Okno = new Okno_Logowania();
            Application.Current.MainWindow = Nowe_Okno;
            Nowe_Okno.Show();
            Close();
        }

        private void Zakoncz_Program(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            Close();
        }

        private void Pokaz_O_Programie(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            Pomocnik_Formularza.Pokaz_Informacje("Planer Treningów\n\nAplikacja do planowania i monitorowania treningów.\nProjekt z przedmiotu Programowanie Obiektowe.");
        }
    }
}
