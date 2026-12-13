using System.Windows;
using System.Windows.Controls;
using PlanerTreningow.Dane;
using PlanerTreningow.Modele;
using PlanerTreningow.Uslugi;

namespace PlanerTreningow.Okna
{
    public partial class Okno_Logowania : Window
    {
        private readonly Repozytorium_Uzytkownikow Uzytkownicy = new Repozytorium_Uzytkownikow();

        // Konstruktory
        public Okno_Logowania()
        {
            InitializeComponent();
            Tekst_Login.Focus();
        }

        // Zdarzenia
        private void Zaloguj(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            try
            {
                string Temp_Login = Tekst_Login.Text.Trim();
                string Temp_Haslo = Tekst_Haslo.Password;

                if (Temp_Login.Length == 0 || Temp_Haslo.Length == 0)
                {
                    Pomocnik_Formularza.Pokaz_Informacje("Podaj login i hasło.");
                    return;
                }

                Uzytkownik? Znaleziony_Uzytkownik = Uzytkownicy.Pobierz_Po_Loginie(Temp_Login);

                // Ten sam komunikat dla złego loginu i złego hasła
                if (Znaleziony_Uzytkownik == null || !Haszowanie_Hasel.Sprawdz_Haslo(Temp_Haslo, Znaleziony_Uzytkownik.Haslo_Hash))
                {
                    MessageBox.Show("Niepoprawny login lub hasło.", "Logowanie", MessageBoxButton.OK, MessageBoxImage.Warning);
                    Tekst_Haslo.Clear();
                    return;
                }

                Otworz_Okno_Glowne(Znaleziony_Uzytkownik);
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        private void Zarejestruj(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            try
            {
                string Temp_Haslo = Tekst_Nowe_Haslo.Password;

                if (Temp_Haslo != Tekst_Powtorz_Haslo.Password)
                {
                    Pomocnik_Formularza.Pokaz_Informacje("Podane hasła nie są takie same.");
                    return;
                }

                Haszowanie_Hasel.Sprawdz_Sile_Hasla(Temp_Haslo);

                Uzytkownik Nowy_Uzytkownik = new Uzytkownik(Tekst_Nowy_Login.Text, Tekst_Imie.Text, Tekst_Nazwisko.Text, Tekst_Email.Text);
                Nowy_Uzytkownik.Wzrost_Cm = Pomocnik_Formularza.Na_Short(Pomocnik_Formularza.Liczba_Calkowita(Tekst_Wzrost, "Wzrost", false), "Wzrost");
                Nowy_Uzytkownik.Data_Urodzenia = Data_Urodzenia.SelectedDate;

                if (Lista_Plci.SelectedItem is ComboBoxItem Wybrana_Plec && Wybrana_Plec.Tag is string Kod_Plci)
                {
                    Nowy_Uzytkownik.Plec = Kod_Plci;
                }

                if (Uzytkownicy.Pobierz_Po_Loginie(Nowy_Uzytkownik.Login) != null)
                {
                    Pomocnik_Formularza.Pokaz_Informacje("Ten login jest już zajęty.");
                    return;
                }

                Nowy_Uzytkownik.Haslo_Hash = Haszowanie_Hasel.Utworz_Skrot(Temp_Haslo);
                Uzytkownicy.Dodaj(Nowy_Uzytkownik);

                Pomocnik_Formularza.Pokaz_Informacje("Konto zostało utworzone.");
                Otworz_Okno_Glowne(Nowy_Uzytkownik);
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        // Funkcje pomocnicze
        private void Otworz_Okno_Glowne(Uzytkownik uzytkownik)
        {
            Sesja.Zaloguj(uzytkownik);

            Okno_Glowne Nowe_Okno = new Okno_Glowne();
            Application.Current.MainWindow = Nowe_Okno;
            Nowe_Okno.Show();
            Close();
        }
    }
}
