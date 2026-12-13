namespace PlanerTreningow.Modele
{
    // Klasa abstrakcyjna ćwiczenia, szczegóły zależą od rodzaju ćwiczenia
    public abstract class Cwiczenie : Encja
    {
        // Pola
        private string _Nazwa = "";
        private string? _Opis;
        private byte _Poziom_Trudnosci = 1;

        // Właściwości
        public int Id_Kategorii { get; set; }
        public string Nazwa_Kategorii { get; set; } = "";

        public string Nazwa
        {
            get
            {
                return _Nazwa;
            }

            set
            {
                _Nazwa = Sprawdz_Tekst(value, "Nazwa", 100);
            }
        }

        public string? Opis
        {
            get
            {
                return _Opis;
            }

            set
            {
                _Opis = Sprawdz_Tekst_Opcjonalny(value, "Opis", 500);
            }
        }

        public byte Poziom_Trudnosci
        {
            get
            {
                return _Poziom_Trudnosci;
            }

            set
            {
                if (value < 1 || value > 5)
                {
                    throw new ArgumentOutOfRangeException(nameof(Poziom_Trudnosci), "Poziom trudności musi mieścić się w przedziale 1–5!");
                }

                _Poziom_Trudnosci = value;
            }
        }

        // Identyfikatory sprzętu potrzebnego do ćwiczenia, relacja M:N
        public List<int> Id_Sprzetu { get; set; } = new List<int>();
        public string Lista_Sprzetu { get; set; } = "";

        // Właściwości abstrakcyjne
        public abstract string Typ_Cwiczenia { get; }
        public abstract string Jednostka_Wyniku { get; }

        public override string Podsumowanie
        {
            get
            {
                return Nazwa;
            }
        }

        // Konstruktory
        protected Cwiczenie(int id_kategorii, string nazwa, string? opis, byte poziom_trudnosci, int id = 0) : base(id)
        {
            Id_Kategorii = id_kategorii;
            Nazwa = nazwa;
            Opis = opis;
            Poziom_Trudnosci = poziom_trudnosci;
        }

        // Metody abstrakcyjne
        // Wynik ćwiczenia na podstawie serii, np. objętość treningowa albo łączny czas
        public abstract decimal Oblicz_Wynik(IEnumerable<Wykonana_Seria> serie);

        // Najlepsza pojedyncza seria opisana tekstem
        public abstract string Opisz_Rekord(IEnumerable<Wykonana_Seria> serie);

        // Sprawdzenie, czy seria ma dane wymagane dla tego rodzaju ćwiczenia
        public abstract void Sprawdz_Serie(Wykonana_Seria seria);

        // Metody wirtualne
        // Wynik razem z jednostką, klasy pochodne mogą opisać go inaczej
        public virtual string Opisz_Wynik(IEnumerable<Wykonana_Seria> serie)
        {
            return $"{Oblicz_Wynik(serie):0.##} {Jednostka_Wyniku}";
        }

        // Tworzenie właściwego obiektu na podstawie typu zapisanego w bazie
        public static Cwiczenie Utworz(string typ_cwiczenia, int id_kategorii, string nazwa, string? opis, byte poziom_trudnosci, int id = 0)
        {
            if (typ_cwiczenia == Cwiczenie_Silowe.Nazwa_Typu)
            {
                return new Cwiczenie_Silowe(id_kategorii, nazwa, opis, poziom_trudnosci, id);
            }
            else if (typ_cwiczenia == Cwiczenie_Cardio.Nazwa_Typu)
            {
                return new Cwiczenie_Cardio(id_kategorii, nazwa, opis, poziom_trudnosci, id);
            }

            throw new ArgumentException($"Nieznany typ ćwiczenia: {typ_cwiczenia}", nameof(typ_cwiczenia));
        }
    }

    public class Cwiczenie_Silowe : Cwiczenie
    {
        public const string Nazwa_Typu = "Siłowe";

        // Właściwości
        public override string Typ_Cwiczenia
        {
            get
            {
                return Nazwa_Typu;
            }
        }

        public override string Jednostka_Wyniku
        {
            get
            {
                return "kg";
            }
        }

        // Konstruktory
        public Cwiczenie_Silowe(int id_kategorii, string nazwa, string? opis, byte poziom_trudnosci, int id = 0) : base(id_kategorii, nazwa, opis, poziom_trudnosci, id)
        {
        }

        // Metody
        // Objętość treningowa: suma powtórzeń razy ciężar
        public override decimal Oblicz_Wynik(IEnumerable<Wykonana_Seria> serie)
        {
            decimal Suma = 0M;

            foreach (Wykonana_Seria Seria in serie)
            {
                Suma += (Seria.Liczba_Powtorzen ?? 0) * (Seria.Ciezar_Kg ?? 0M);
            }

            return Suma;
        }

        // Ćwiczenia z masą własnego ciała nie mają objętości w kg, wtedy liczą się powtórzenia
        public override string Opisz_Wynik(IEnumerable<Wykonana_Seria> serie)
        {
            if (Oblicz_Wynik(serie) == 0M)
            {
                return $"{serie.Sum(Seria => Seria.Liczba_Powtorzen ?? 0)} powt.";
            }

            return base.Opisz_Wynik(serie);
        }

        // Rekord to największy ciężar, a bez ciężaru największa liczba powtórzeń
        public override string Opisz_Rekord(IEnumerable<Wykonana_Seria> serie)
        {
            Wykonana_Seria? Najlepsza_Seria = serie
                .OrderByDescending(Seria => Seria.Ciezar_Kg ?? 0M)
                .ThenByDescending(Seria => Seria.Liczba_Powtorzen ?? 0)
                .FirstOrDefault();

            if (Najlepsza_Seria == null)
            {
                return "";
            }

            return Najlepsza_Seria.Podsumowanie;
        }

        public override void Sprawdz_Serie(Wykonana_Seria seria)
        {
            if (seria.Liczba_Powtorzen == null)
            {
                throw new ArgumentException("Seria ćwiczenia siłowego musi mieć liczbę powtórzeń!");
            }
        }
    }

    public class Cwiczenie_Cardio : Cwiczenie
    {
        public const string Nazwa_Typu = "Cardio";

        // Właściwości
        public override string Typ_Cwiczenia
        {
            get
            {
                return Nazwa_Typu;
            }
        }

        public override string Jednostka_Wyniku
        {
            get
            {
                return "min";
            }
        }

        // Konstruktory
        public Cwiczenie_Cardio(int id_kategorii, string nazwa, string? opis, byte poziom_trudnosci, int id = 0) : base(id_kategorii, nazwa, opis, poziom_trudnosci, id)
        {
        }

        // Metody
        // Łączny czas ćwiczenia w minutach
        public override decimal Oblicz_Wynik(IEnumerable<Wykonana_Seria> serie)
        {
            int Suma_Sekund = 0;

            foreach (Wykonana_Seria Seria in serie)
            {
                Suma_Sekund += Seria.Czas_Sekundy ?? 0;
            }

            return Math.Round(Suma_Sekund / 60M, 1);
        }

        // Rekord to najdłuższa pojedyncza seria
        public override string Opisz_Rekord(IEnumerable<Wykonana_Seria> serie)
        {
            Wykonana_Seria? Najlepsza_Seria = serie.OrderByDescending(Seria => Seria.Czas_Sekundy ?? 0).FirstOrDefault();

            if (Najlepsza_Seria == null)
            {
                return "";
            }

            return Najlepsza_Seria.Podsumowanie;
        }

        public override void Sprawdz_Serie(Wykonana_Seria seria)
        {
            if (seria.Czas_Sekundy == null)
            {
                throw new ArgumentException("Seria ćwiczenia cardio musi mieć czas trwania!");
            }
        }
    }
}
