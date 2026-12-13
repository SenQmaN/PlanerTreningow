namespace PlanerTreningow.Modele
{
    // Ćwiczenie wpisane do planu na konkretny dzień tygodnia
    public class Pozycja_Planu : Encja
    {
        public static readonly string[] Nazwy_Dni = { "Poniedziałek", "Wtorek", "Środa", "Czwartek", "Piątek", "Sobota", "Niedziela" };

        // Pola
        private byte _Dzien_Tygodnia = 1;
        private byte _Kolejnosc = 1;
        private byte? _Liczba_Serii;
        private short? _Liczba_Powtorzen;
        private short? _Czas_Minuty;

        // Właściwości
        public int Id_Planu { get; set; }
        public int Id_Cwiczenia { get; set; }
        public string Nazwa_Cwiczenia { get; set; } = "";

        public byte Dzien_Tygodnia
        {
            get
            {
                return _Dzien_Tygodnia;
            }

            set
            {
                if (value < 1 || value > 7)
                {
                    throw new ArgumentOutOfRangeException(nameof(Dzien_Tygodnia), "Dzień tygodnia musi mieścić się w przedziale 1–7!");
                }

                _Dzien_Tygodnia = value;
            }
        }

        public byte Kolejnosc
        {
            get
            {
                return _Kolejnosc;
            }

            set
            {
                if (value < 1)
                {
                    throw new ArgumentOutOfRangeException(nameof(Kolejnosc), "Kolejność musi być większa od zera!");
                }

                _Kolejnosc = value;
            }
        }

        public byte? Liczba_Serii
        {
            get
            {
                return _Liczba_Serii;
            }

            set
            {
                if (value == 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(Liczba_Serii), "Liczba serii musi być większa od zera!");
                }

                _Liczba_Serii = value;
            }
        }

        public short? Liczba_Powtorzen
        {
            get
            {
                return _Liczba_Powtorzen;
            }

            set
            {
                if (value != null && value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(Liczba_Powtorzen), "Liczba powtórzeń musi być większa od zera!");
                }

                _Liczba_Powtorzen = value;
            }
        }

        public short? Czas_Minuty
        {
            get
            {
                return _Czas_Minuty;
            }

            set
            {
                if (value != null && value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(Czas_Minuty), "Czas musi być większy od zera!");
                }

                _Czas_Minuty = value;
            }
        }

        public string Nazwa_Dnia
        {
            get
            {
                return Nazwy_Dni[Dzien_Tygodnia - 1];
            }
        }

        public override string Podsumowanie
        {
            get
            {
                List<string> Czesci = new List<string>();

                if (Liczba_Serii != null && Liczba_Powtorzen != null)
                {
                    Czesci.Add($"{Liczba_Serii} x {Liczba_Powtorzen}");
                }
                else if (Liczba_Serii != null)
                {
                    Czesci.Add($"{Liczba_Serii} serie");
                }

                if (Czas_Minuty != null)
                {
                    Czesci.Add($"{Czas_Minuty} min");
                }

                return string.Join(", ", Czesci);
            }
        }

        // Konstruktory
        public Pozycja_Planu(int id_planu, int id_cwiczenia, byte dzien_tygodnia, byte kolejnosc, byte? liczba_serii, short? liczba_powtorzen, short? czas_minuty, int id = 0) : base(id)
        {
            Id_Planu = id_planu;
            Id_Cwiczenia = id_cwiczenia;
            Dzien_Tygodnia = dzien_tygodnia;
            Kolejnosc = kolejnosc;
            Liczba_Serii = liczba_serii;
            Liczba_Powtorzen = liczba_powtorzen;
            Czas_Minuty = czas_minuty;
            Sprawdz_Parametry();
        }

        // Metody
        // Pozycja siłowa ma serie i powtórzenia, pozycja cardio ma czas
        public void Sprawdz_Parametry()
        {
            if ((Liczba_Serii == null || Liczba_Powtorzen == null) && Czas_Minuty == null)
            {
                throw new ArgumentException("Podaj serie i powtórzenia albo czas w minutach!");
            }
        }
    }
}
