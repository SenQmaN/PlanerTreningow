namespace PlanerTreningow.Modele
{
    // Wiersz tabeli ze statystykami jednego ćwiczenia
    public class Statystyka_Cwiczenia
    {
        public string Nazwa_Cwiczenia { get; }
        public string Typ_Cwiczenia { get; }
        public int Liczba_Treningow { get; }
        public int Liczba_Serii { get; }
        public string Wynik_Laczny { get; }
        public string Rekord { get; }

        public Statystyka_Cwiczenia(string nazwa_cwiczenia, string typ_cwiczenia, int liczba_treningow, int liczba_serii, string wynik_laczny, string rekord)
        {
            Nazwa_Cwiczenia = nazwa_cwiczenia;
            Typ_Cwiczenia = typ_cwiczenia;
            Liczba_Treningow = liczba_treningow;
            Liczba_Serii = liczba_serii;
            Wynik_Laczny = wynik_laczny;
            Rekord = rekord;
        }
    }

    // Wiersz tabeli z postępem realizacji celu
    public class Postep_Celu
    {
        // Pola
        private readonly decimal? _Procent;

        // Właściwości
        public string Opis_Celu { get; }
        public string Status { get; }
        public string Aktualna_Wartosc { get; }

        public string Procent_Realizacji
        {
            get
            {
                if (_Procent == null)
                {
                    return "brak danych";
                }

                return $"{_Procent:0} %";
            }
        }

        // Konstruktory
        public Postep_Celu(string opis_celu, string status, string aktualna_wartosc, decimal? procent)
        {
            Opis_Celu = opis_celu;
            Status = status;
            Aktualna_Wartosc = aktualna_wartosc;

            if (procent != null)
            {
                _Procent = Math.Clamp(procent.Value, 0M, 100M);
            }
        }
    }
}
