using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using PlanerTreningow.Dane;
using PlanerTreningow.Modele;
using PlanerTreningow.Uslugi;

namespace PlanerTreningow.Widoki
{
    public partial class Widok_Pomiarow : UserControl, I_Widok
    {
        private readonly Repozytorium_Pomiarow Repozytorium = new Repozytorium_Pomiarow();
        private readonly ObservableCollection<Pomiar_Ciala> Pomiary = new ObservableCollection<Pomiar_Ciala>();

        public string Tytul
        {
            get
            {
                return "Pomiary ciała";
            }
        }

        // Konstruktory
        public Widok_Pomiarow()
        {
            InitializeComponent();
            Tabela_Pomiarow.ItemsSource = Pomiary;
        }

        // Metody
        public void Odswiez()
        {
            Pomiary.Clear();
            foreach (Pomiar_Ciala Temp_Pomiar in Repozytorium.Pobierz_Dla_Uzytkownika(Sesja.Zalogowany_Uzytkownik.Id))
            {
                Pomiary.Add(Temp_Pomiar);
            }

            Pokaz_Podsumowanie();
            Resetuj_Formularz();
        }

        // Funkcje pomocnicze
        private void Pokaz_Podsumowanie()
        {
            if (Pomiary.Count == 0)
            {
                Tekst_Podsumowanie.Text = "Brak pomiarów.";
                return;
            }

            // Lista jest posortowana od najnowszego pomiaru
            Pomiar_Ciala Ostatni_Pomiar = Pomiary.First();
            Pomiar_Ciala Pierwszy_Pomiar = Pomiary.Last();
            decimal Zmiana_Wagi = Ostatni_Pomiar.Waga_Kg - Pierwszy_Pomiar.Waga_Kg;

            string Tekst = $"Ostatni pomiar: {Ostatni_Pomiar.Waga_Kg:0.##} kg";

            decimal? Bmi = Ostatni_Pomiar.Oblicz_Bmi(Sesja.Zalogowany_Uzytkownik.Wzrost_Cm);
            if (Bmi != null)
            {
                Tekst += $", BMI {Bmi:0.0}";
            }

            if (Pomiary.Count > 1)
            {
                Tekst += $". Zmiana od {Pierwszy_Pomiar.Data_Pomiaru:dd.MM.yyyy}: {Zmiana_Wagi:+0.##;-0.##;0} kg";
            }

            Tekst_Podsumowanie.Text = Tekst;
        }

        private void Resetuj_Formularz()
        {
            Tabela_Pomiarow.SelectedItem = null;
            Data_Pomiaru.SelectedDate = DateTime.Today;
            Tekst_Waga.Text = "";
            Tekst_Talia.Text = "";
            Tekst_Klatka.Text = "";
            Tekst_Ramie.Text = "";
            Tekst_Tkanka.Text = "";
        }

        private Pomiar_Ciala Utworz_Pomiar_Z_Formularza(int id = 0)
        {
            if (Data_Pomiaru.SelectedDate == null)
            {
                throw new ArgumentException("Wybierz datę pomiaru!");
            }

            decimal Temp_Waga = Pomocnik_Formularza.Liczba_Dziesietna(Tekst_Waga, "Waga", true) ?? 0M;

            Pomiar_Ciala Nowy_Pomiar = new Pomiar_Ciala(Sesja.Zalogowany_Uzytkownik.Id, Data_Pomiaru.SelectedDate.Value, Temp_Waga, id);
            Nowy_Pomiar.Obwod_Talii_Cm = Pomocnik_Formularza.Liczba_Dziesietna(Tekst_Talia, "Obwód talii", false);
            Nowy_Pomiar.Obwod_Klatki_Cm = Pomocnik_Formularza.Liczba_Dziesietna(Tekst_Klatka, "Obwód klatki", false);
            Nowy_Pomiar.Obwod_Ramienia_Cm = Pomocnik_Formularza.Liczba_Dziesietna(Tekst_Ramie, "Obwód ramienia", false);
            Nowy_Pomiar.Procent_Tkanki_Tluszczowej = Pomocnik_Formularza.Liczba_Dziesietna(Tekst_Tkanka, "Tkanka tłuszczowa", false);
            return Nowy_Pomiar;
        }

        // Zdarzenia
        private void Zmiana_Zaznaczenia_W_Tabeli(object Zdarzenie, SelectionChangedEventArgs Argumenty)
        {
            if (Tabela_Pomiarow.SelectedItem is not Pomiar_Ciala Zaznaczony_Pomiar)
            {
                return;
            }

            Data_Pomiaru.SelectedDate = Zaznaczony_Pomiar.Data_Pomiaru;
            Tekst_Waga.Text = Pomocnik_Formularza.Tekst_Liczby(Zaznaczony_Pomiar.Waga_Kg);
            Tekst_Talia.Text = Pomocnik_Formularza.Tekst_Liczby(Zaznaczony_Pomiar.Obwod_Talii_Cm);
            Tekst_Klatka.Text = Pomocnik_Formularza.Tekst_Liczby(Zaznaczony_Pomiar.Obwod_Klatki_Cm);
            Tekst_Ramie.Text = Pomocnik_Formularza.Tekst_Liczby(Zaznaczony_Pomiar.Obwod_Ramienia_Cm);
            Tekst_Tkanka.Text = Pomocnik_Formularza.Tekst_Liczby(Zaznaczony_Pomiar.Procent_Tkanki_Tluszczowej);
        }

        private void Dodaj_Pomiar(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            try
            {
                Repozytorium.Dodaj(Utworz_Pomiar_Z_Formularza());
                Odswiez();
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        private void Edytuj_Pomiar(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            if (Tabela_Pomiarow.SelectedItem is not Pomiar_Ciala Wybrany_Pomiar)
            {
                Pomocnik_Formularza.Pokaz_Informacje("Najpierw zaznacz pomiar w tabeli.");
                return;
            }

            try
            {
                Repozytorium.Zaktualizuj(Utworz_Pomiar_Z_Formularza(Wybrany_Pomiar.Id));
                Odswiez();
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        private void Usun_Pomiar(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            if (Tabela_Pomiarow.SelectedItem is not Pomiar_Ciala Wybrany_Pomiar)
            {
                Pomocnik_Formularza.Pokaz_Informacje("Najpierw zaznacz pomiar w tabeli.");
                return;
            }

            if (!Pomocnik_Formularza.Potwierdz_Usuniecie($"pomiar z {Wybrany_Pomiar.Data_Pomiaru:dd.MM.yyyy}"))
            {
                return;
            }

            try
            {
                Repozytorium.Usun(Wybrany_Pomiar.Id);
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
