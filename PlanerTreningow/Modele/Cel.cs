namespace PlanerTreningow.Modele
{
    // Cel treningowy użytkownika, cel wagowy nie dotyczy żadnego ćwiczenia
    public class Cel : Encja
    {
        public static readonly string[] Typy_Celow = { "Ciężar", "Powtórzenia", "Czas", "Waga ciała" };
        public static readonly string[] Statusy = { "W trakcie", "Osiągnięty", "Porzucony" };
        public const string Typ_Waga_Ciala = "Waga ciała";

        // Pola
        private string _Typ_Celu = "Ciężar";
        private decimal _Wartosc_Docelowa = 1M;
        private string _Status = "W trakcie";
        private DateTime? _Termin_Realizacji;

        // Właściwości
        public int Id_Uzytkownika { get; set; }
        public int? Id_Cwiczenia { get; set; }
        public string Nazwa_Cwiczenia { get; set; } = "";

        public string Typ_Celu
        {
            get
            {
                return _Typ_Celu;
            }

            set
            {
                if (!Typy_Celow.Contains(value))
                {
                    throw new ArgumentOutOfRangeException(nameof(Typ_Celu), "Nieznany typ celu!");
                }

                _Typ_Celu = value;
            }
        }

        public decimal Wartosc_Docelowa
        {
            get
            {
                return _Wartosc_Docelowa;
            }

            set
            {
                if (value <= 0M)
                {
                    throw new ArgumentOutOfRangeException(nameof(Wartosc_Docelowa), "Wartość docelowa musi być większa od zera!");
                }

                _Wartosc_Docelowa = value;
            }
        }

        public DateTime Data_Rozpoczecia { get; set; } = DateTime.Today;

        public DateTime? Termin_Realizacji
        {
            get
            {
                return _Termin_Realizacji;
            }

            set
            {
                if (value != null && value < Data_Rozpoczecia)
                {
                    throw new ArgumentOutOfRangeException(nameof(Termin_Realizacji), "Termin realizacji nie może być wcześniejszy niż data rozpoczęcia!");
                }

                _Termin_Realizacji = value;
            }
        }

        public string Status
        {
            get
            {
                return _Status;
            }

            set
            {
                if (!Statusy.Contains(value))
                {
                    throw new ArgumentOutOfRangeException(nameof(Status), "Nieznany status celu!");
                }

                _Status = value;
            }
        }

        public string Jednostka
        {
            get
            {
                if (Typ_Celu == "Powtórzenia")
                {
                    return "powt.";
                }
                else if (Typ_Celu == "Czas")
                {
                    return "min";
                }

                return "kg";
            }
        }

        public string Opis_Celu
        {
            get
            {
                if (Id_Cwiczenia == null)
                {
                    return $"{Typ_Celu}: {Wartosc_Docelowa:0.##} {Jednostka}";
                }

                return $"{Nazwa_Cwiczenia}, {Typ_Celu.ToLower()}: {Wartosc_Docelowa:0.##} {Jednostka}";
            }
        }

        public override string Podsumowanie
        {
            get
            {
                return $"{Opis_Celu} ({Status})";
            }
        }

        // Konstruktory
        public Cel(int id_uzytkownika, int? id_cwiczenia, string typ_celu, decimal wartosc_docelowa, DateTime data_rozpoczecia, DateTime? termin_realizacji, string status, int id = 0) : base(id)
        {
            Id_Uzytkownika = id_uzytkownika;
            Id_Cwiczenia = id_cwiczenia;
            Typ_Celu = typ_celu;
            Wartosc_Docelowa = wartosc_docelowa;
            Data_Rozpoczecia = data_rozpoczecia;
            Termin_Realizacji = termin_realizacji;
            Status = status;
            Sprawdz_Cwiczenie();
        }

        // Metody
        // Cel wagowy nie ma ćwiczenia, pozostałe cele muszą je mieć
        public void Sprawdz_Cwiczenie()
        {
            if (Typ_Celu == Typ_Waga_Ciala && Id_Cwiczenia != null)
            {
                throw new ArgumentException("Cel wagowy nie może być przypisany do ćwiczenia!");
            }

            if (Typ_Celu != Typ_Waga_Ciala && Id_Cwiczenia == null)
            {
                throw new ArgumentException("Wybierz ćwiczenie, którego dotyczy cel!");
            }
        }
    }
}
