namespace PlanerTreningow.Modele
{
    public class Pomiar_Ciala : Encja
    {
        // Pola
        private decimal _Waga_Kg = 20M;
        private decimal? _Obwod_Talii_Cm;
        private decimal? _Obwod_Klatki_Cm;
        private decimal? _Obwod_Ramienia_Cm;
        private decimal? _Procent_Tkanki_Tluszczowej;

        // Właściwości
        public int Id_Uzytkownika { get; set; }
        public DateTime Data_Pomiaru { get; set; } = DateTime.Today;

        public decimal Waga_Kg
        {
            get
            {
                return _Waga_Kg;
            }

            set
            {
                if (value < 20M || value > 400M)
                {
                    throw new ArgumentOutOfRangeException(nameof(Waga_Kg), "Waga musi mieścić się w przedziale 20–400 kg!");
                }

                _Waga_Kg = value;
            }
        }

        public decimal? Obwod_Talii_Cm
        {
            get
            {
                return _Obwod_Talii_Cm;
            }

            set
            {
                _Obwod_Talii_Cm = Sprawdz_Obwod(value, "Obwód talii");
            }
        }

        public decimal? Obwod_Klatki_Cm
        {
            get
            {
                return _Obwod_Klatki_Cm;
            }

            set
            {
                _Obwod_Klatki_Cm = Sprawdz_Obwod(value, "Obwód klatki");
            }
        }

        public decimal? Obwod_Ramienia_Cm
        {
            get
            {
                return _Obwod_Ramienia_Cm;
            }

            set
            {
                _Obwod_Ramienia_Cm = Sprawdz_Obwod(value, "Obwód ramienia");
            }
        }

        public decimal? Procent_Tkanki_Tluszczowej
        {
            get
            {
                return _Procent_Tkanki_Tluszczowej;
            }

            set
            {
                if (value != null && (value < 1M || value > 70M))
                {
                    throw new ArgumentOutOfRangeException(nameof(Procent_Tkanki_Tluszczowej), "Procent tkanki tłuszczowej musi mieścić się w przedziale 1–70!");
                }

                _Procent_Tkanki_Tluszczowej = value;
            }
        }

        public override string Podsumowanie
        {
            get
            {
                return $"{Data_Pomiaru:dd.MM.yyyy}: {Waga_Kg:0.##} kg";
            }
        }

        // Konstruktory
        public Pomiar_Ciala(int id_uzytkownika, DateTime data_pomiaru, decimal waga_kg, int id = 0) : base(id)
        {
            Id_Uzytkownika = id_uzytkownika;
            Data_Pomiaru = data_pomiaru;
            Waga_Kg = waga_kg;
        }

        // Metody
        // Wskaźnik BMI liczony ze wzrostu użytkownika
        public decimal? Oblicz_Bmi(short? wzrost_cm)
        {
            if (wzrost_cm == null || wzrost_cm <= 0)
            {
                return null;
            }

            decimal Wzrost_M = wzrost_cm.Value / 100M;
            return Math.Round(Waga_Kg / (Wzrost_M * Wzrost_M), 1);
        }

        // Funkcje pomocnicze
        private static decimal? Sprawdz_Obwod(decimal? wartosc, string nazwa_pola)
        {
            if (wartosc != null && (wartosc <= 0M || wartosc > 300M))
            {
                throw new ArgumentOutOfRangeException(nazwa_pola, $"{nazwa_pola} musi mieścić się w przedziale 1–300 cm!");
            }

            return wartosc;
        }
    }
}
