using System.Windows;
using System.Windows.Controls;
using PlanerTreningow.Dane;
using PlanerTreningow.Modele;
using PlanerTreningow.Uslugi;

namespace PlanerTreningow.Widoki
{
    // Obie tabele korzystają z tych samych metod generycznych, bo mają taką samą budowę
    public partial class Widok_Slownikow : UserControl, I_Widok
    {
        private readonly Repozytorium_Kategorii Kategorie = new Repozytorium_Kategorii();
        private readonly Repozytorium_Sprzetu Sprzet = new Repozytorium_Sprzetu();

        public string Tytul
        {
            get
            {
                return "Kategorie i sprzęt";
            }
        }

        // Konstruktory
        public Widok_Slownikow()
        {
            InitializeComponent();
        }

        // Metody
        public void Odswiez()
        {
            Wczytaj(Kategorie, Tabela_Kategorii, Tekst_Nazwa_Kategorii, Tekst_Opis_Kategorii);
            Wczytaj(Sprzet, Tabela_Sprzetu, Tekst_Nazwa_Sprzetu, Tekst_Opis_Sprzetu);
        }

        // Funkcje pomocnicze
        private static void Wczytaj<T>(Repozytorium_Slownika<T> repozytorium, DataGrid tabela, TextBox nazwa, TextBox opis) where T : Element_Slownika
        {
            tabela.ItemsSource = repozytorium.Pobierz_Wszystkie();
            Wyczysc(tabela, nazwa, opis);
        }

        private static void Wyczysc(DataGrid tabela, TextBox nazwa, TextBox opis)
        {
            tabela.SelectedItem = null;
            nazwa.Text = "";
            opis.Text = "";
        }

        private static void Pokaz_Zaznaczony(DataGrid tabela, TextBox nazwa, TextBox opis)
        {
            if (tabela.SelectedItem is Element_Slownika Zaznaczony_Element)
            {
                nazwa.Text = Zaznaczony_Element.Nazwa;
                opis.Text = Zaznaczony_Element.Opis ?? "";
            }
        }

        private static void Dodaj<T>(Repozytorium_Slownika<T> repozytorium, Func<string, string?, T> utworz, DataGrid tabela, TextBox nazwa, TextBox opis) where T : Element_Slownika
        {
            try
            {
                repozytorium.Dodaj(utworz(nazwa.Text, opis.Text));
                Wczytaj(repozytorium, tabela, nazwa, opis);
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        private static void Edytuj<T>(Repozytorium_Slownika<T> repozytorium, DataGrid tabela, TextBox nazwa, TextBox opis) where T : Element_Slownika
        {
            if (tabela.SelectedItem is not T Wybrany_Element)
            {
                Pomocnik_Formularza.Pokaz_Informacje("Najpierw zaznacz pozycję w tabeli.");
                return;
            }

            try
            {
                Wybrany_Element.Nazwa = nazwa.Text;
                Wybrany_Element.Opis = opis.Text;
                repozytorium.Zaktualizuj(Wybrany_Element);
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }

            Wczytaj(repozytorium, tabela, nazwa, opis);
        }

        private static void Usun<T>(Repozytorium_Slownika<T> repozytorium, DataGrid tabela, TextBox nazwa, TextBox opis) where T : Element_Slownika
        {
            if (tabela.SelectedItem is not T Wybrany_Element)
            {
                Pomocnik_Formularza.Pokaz_Informacje("Najpierw zaznacz pozycję w tabeli.");
                return;
            }

            if (!Pomocnik_Formularza.Potwierdz_Usuniecie(Wybrany_Element.Nazwa))
            {
                return;
            }

            try
            {
                repozytorium.Usun(Wybrany_Element.Id);
                Wczytaj(repozytorium, tabela, nazwa, opis);
            }
            catch (Exception Blad)
            {
                Pomocnik_Formularza.Pokaz_Blad(Blad);
            }
        }

        // Zdarzenia: kategorie
        private void Zmiana_Zaznaczenia_Kategorii(object Zdarzenie, SelectionChangedEventArgs Argumenty)
        {
            Pokaz_Zaznaczony(Tabela_Kategorii, Tekst_Nazwa_Kategorii, Tekst_Opis_Kategorii);
        }

        private void Dodaj_Kategorie(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            Dodaj(Kategorie, (Nazwa, Opis) => new Kategoria_Cwiczenia(Nazwa, Opis), Tabela_Kategorii, Tekst_Nazwa_Kategorii, Tekst_Opis_Kategorii);
        }

        private void Edytuj_Kategorie(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            Edytuj(Kategorie, Tabela_Kategorii, Tekst_Nazwa_Kategorii, Tekst_Opis_Kategorii);
        }

        private void Usun_Kategorie(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            Usun(Kategorie, Tabela_Kategorii, Tekst_Nazwa_Kategorii, Tekst_Opis_Kategorii);
        }

        private void Wyczysc_Kategorie(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            Wyczysc(Tabela_Kategorii, Tekst_Nazwa_Kategorii, Tekst_Opis_Kategorii);
        }

        // Zdarzenia: sprzęt
        private void Zmiana_Zaznaczenia_Sprzetu(object Zdarzenie, SelectionChangedEventArgs Argumenty)
        {
            Pokaz_Zaznaczony(Tabela_Sprzetu, Tekst_Nazwa_Sprzetu, Tekst_Opis_Sprzetu);
        }

        private void Dodaj_Sprzet(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            Dodaj(Sprzet, (Nazwa, Opis) => new Sprzet(Nazwa, Opis), Tabela_Sprzetu, Tekst_Nazwa_Sprzetu, Tekst_Opis_Sprzetu);
        }

        private void Edytuj_Sprzet(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            Edytuj(Sprzet, Tabela_Sprzetu, Tekst_Nazwa_Sprzetu, Tekst_Opis_Sprzetu);
        }

        private void Usun_Sprzet(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            Usun(Sprzet, Tabela_Sprzetu, Tekst_Nazwa_Sprzetu, Tekst_Opis_Sprzetu);
        }

        private void Wyczysc_Sprzet(object Zdarzenie, RoutedEventArgs Argumenty)
        {
            Wyczysc(Tabela_Sprzetu, Tekst_Nazwa_Sprzetu, Tekst_Opis_Sprzetu);
        }
    }
}
