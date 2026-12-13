using System.Windows.Controls;
using PlanerTreningow.Dane;
using PlanerTreningow.Modele;
using PlanerTreningow.Uslugi;

namespace PlanerTreningow.Widoki
{
    public partial class Widok_Statystyk : UserControl, I_Widok
    {
        private readonly Repozytorium_Treningow Treningi = new Repozytorium_Treningow();
        private readonly Repozytorium_Serii Serie = new Repozytorium_Serii();
        private readonly Repozytorium_Cwiczen Cwiczenia = new Repozytorium_Cwiczen();
        private readonly Repozytorium_Celow Cele = new Repozytorium_Celow();
        private readonly Repozytorium_Pomiarow Pomiary = new Repozytorium_Pomiarow();

        public string Tytul
        {
            get
            {
                return "Statystyki";
            }
        }

        // Konstruktory
        public Widok_Statystyk()
        {
            InitializeComponent();
        }

        // Metody
        public void Odswiez()
        {
            int Id_Uzytkownika = Sesja.Zalogowany_Uzytkownik.Id;

            List<Trening> Lista_Treningow = Treningi.Pobierz_Dla_Uzytkownika(Id_Uzytkownika);
            List<Wykonana_Seria> Lista_Serii = Serie.Pobierz_Dla_Uzytkownika(Id_Uzytkownika);
            List<Cwiczenie> Lista_Cwiczen = Cwiczenia.Pobierz_Wszystkie();
            List<Pomiar_Ciala> Lista_Pomiarow = Pomiary.Pobierz_Dla_Uzytkownika(Id_Uzytkownika);

            Pokaz_Podsumowanie(Lista_Treningow);
            Tabela_Statystyk_Cwiczen.ItemsSource = Policz_Statystyki_Cwiczen(Lista_Serii, Lista_Cwiczen);
            Tabela_Postepu_Celow.ItemsSource = Policz_Postep_Celow(Cele.Pobierz_Dla_Uzytkownika(Id_Uzytkownika), Lista_Serii, Lista_Pomiarow);
        }

        // Funkcje pomocnicze
        private void Pokaz_Podsumowanie(List<Trening> treningi)
        {
            Tekst_Liczba_Treningow.Text = treningi.Count.ToString();
            Tekst_Ostatnie_30_Dni.Text = treningi.Count(Trening => Trening.Data_Treningu >= DateTime.Today.AddDays(-30)).ToString();

            int Suma_Minut = treningi.Sum(Trening => Trening.Czas_Trwania_Min);
            Tekst_Laczny_Czas.Text = $"{Suma_Minut / 60} h {Suma_Minut % 60} min";

            List<byte> Oceny = treningi.Where(Trening => Trening.Samopoczucie != null).Select(Trening => Trening.Samopoczucie!.Value).ToList();
            if (Oceny.Count > 0)
            {
                Tekst_Samopoczucie.Text = $"{Oceny.Average(Ocena => Ocena):0.0} / 5";
            }
            else
            {
                Tekst_Samopoczucie.Text = "–";
            }

            if (treningi.Count > 0)
            {
                Tekst_Ostatni_Trening.Text = treningi.Max(Trening => Trening.Data_Treningu).ToString("dd.MM.yyyy");
            }
            else
            {
                Tekst_Ostatni_Trening.Text = "–";
            }
        }

        // Wynik i rekord liczy obiekt właściwej klasy ćwiczenia, dzięki temu siłowe i cardio liczą się inaczej
        private static List<Statystyka_Cwiczenia> Policz_Statystyki_Cwiczen(List<Wykonana_Seria> serie, List<Cwiczenie> cwiczenia)
        {
            List<Statystyka_Cwiczenia> Wynik = new List<Statystyka_Cwiczenia>();

            foreach (IGrouping<int, Wykonana_Seria> Grupa in serie.GroupBy(Seria => Seria.Id_Cwiczenia))
            {
                Cwiczenie? Temp_Cwiczenie = cwiczenia.FirstOrDefault(Cwiczenie => Cwiczenie.Id == Grupa.Key);

                if (Temp_Cwiczenie == null)
                {
                    continue;
                }

                Wynik.Add(new Statystyka_Cwiczenia(
                    Temp_Cwiczenie.Nazwa,
                    Temp_Cwiczenie.Typ_Cwiczenia,
                    Grupa.Select(Seria => Seria.Id_Treningu).Distinct().Count(),
                    Grupa.Count(),
                    Temp_Cwiczenie.Opisz_Wynik(Grupa),
                    Temp_Cwiczenie.Opisz_Rekord(Grupa)));
            }

            return Wynik.OrderByDescending(Wiersz => Wiersz.Liczba_Treningow).ThenBy(Wiersz => Wiersz.Nazwa_Cwiczenia).ToList();
        }

        private static List<Postep_Celu> Policz_Postep_Celow(List<Cel> cele, List<Wykonana_Seria> serie, List<Pomiar_Ciala> pomiary)
        {
            List<Postep_Celu> Wynik = new List<Postep_Celu>();

            foreach (Cel Temp_Cel in cele)
            {
                decimal? Aktualnie = null;
                decimal? Procent = null;

                if (Temp_Cel.Typ_Celu == Cel.Typ_Waga_Ciala)
                {
                    // Postęp liczony od pomiaru najbliższego dacie rozpoczęcia
                    Pomiar_Ciala? Ostatni_Pomiar = pomiary.OrderByDescending(Pomiar => Pomiar.Data_Pomiaru).FirstOrDefault();
                    Pomiar_Ciala? Pomiar_Startowy = pomiary.Where(Pomiar => Pomiar.Data_Pomiaru <= Temp_Cel.Data_Rozpoczecia).OrderByDescending(Pomiar => Pomiar.Data_Pomiaru).FirstOrDefault()
                        ?? pomiary.OrderBy(Pomiar => Pomiar.Data_Pomiaru).FirstOrDefault();

                    if (Ostatni_Pomiar != null && Pomiar_Startowy != null)
                    {
                        Aktualnie = Ostatni_Pomiar.Waga_Kg;
                        decimal Do_Zmiany = Temp_Cel.Wartosc_Docelowa - Pomiar_Startowy.Waga_Kg;

                        if (Do_Zmiany == 0M)
                        {
                            Procent = 100M;
                        }
                        else
                        {
                            Procent = (Ostatni_Pomiar.Waga_Kg - Pomiar_Startowy.Waga_Kg) / Do_Zmiany * 100M;
                        }
                    }
                }
                else
                {
                    List<Wykonana_Seria> Serie_Cwiczenia = serie.Where(Seria => Seria.Id_Cwiczenia == Temp_Cel.Id_Cwiczenia).ToList();

                    if (Serie_Cwiczenia.Count > 0)
                    {
                        if (Temp_Cel.Typ_Celu == "Ciężar")
                        {
                            Aktualnie = Serie_Cwiczenia.Max(Seria => Seria.Ciezar_Kg ?? 0M);
                        }
                        else if (Temp_Cel.Typ_Celu == "Powtórzenia")
                        {
                            Aktualnie = Serie_Cwiczenia.Max(Seria => Seria.Liczba_Powtorzen ?? 0);
                        }
                        else
                        {
                            Aktualnie = Math.Round(Serie_Cwiczenia.Max(Seria => Seria.Czas_Sekundy ?? 0) / 60M, 1);
                        }

                        Procent = Aktualnie / Temp_Cel.Wartosc_Docelowa * 100M;
                    }
                }

                string Tekst_Aktualnie = "brak danych";
                if (Aktualnie != null)
                {
                    Tekst_Aktualnie = $"{Aktualnie:0.##} {Temp_Cel.Jednostka}";
                }

                Wynik.Add(new Postep_Celu(Temp_Cel.Opis_Celu, Temp_Cel.Status, Tekst_Aktualnie, Procent));
            }

            return Wynik;
        }
    }
}
