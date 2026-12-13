namespace PlanerTreningow.Modele
{
    // Pojedyncza seria wykonana podczas treningu
    public class Wykonana_Seria : Encja
    {
        // Pola
        private byte _Numer_Serii = 1;
        private short? _Liczba_Powtorzen;
        private decimal? _Ciezar_Kg;
        private int? _Czas_Sekundy;

        // Właściwości
        public int Id_Treningu { get; set; }
        public int Id_Cwiczenia { get; set; }
        public string Nazwa_Cwiczenia { get; set; } = "";

        public byte Numer_Serii
        {
            get
            {
                return _Numer_Serii;
            }

            set
            {
                if (value < 1)
                {
                    throw new ArgumentOutOfRangeException(nameof(Numer_Serii), "Numer serii musi być większy od zera!");
                }

                _Numer_Serii = value;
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

        public decimal? Ciezar_Kg
        {
            get
            {
                return _Ciezar_Kg;
            }

            set
            {
                if (value != null && value < 0M)
                {
                    throw new ArgumentOutOfRangeException(nameof(Ciezar_Kg), "Ciężar nie może być ujemny!");
                }

                _Ciezar_Kg = value;
            }
        }

        public int? Czas_Sekundy
        {
            get
            {
                return _Czas_Sekundy;
            }

            set
            {
                if (value != null && value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(Czas_Sekundy), "Czas musi być większy od zera!");
                }

                _Czas_Sekundy = value;
            }
        }

        public override string Podsumowanie
        {
            get
            {
                if (Czas_Sekundy != null)
                {
                    return $"{Czas_Sekundy / 60} min {Czas_Sekundy % 60} s";
                }

                if (Ciezar_Kg != null && Ciezar_Kg > 0M)
                {
                    return $"{Liczba_Powtorzen} x {Ciezar_Kg:0.##} kg";
                }

                return $"{Liczba_Powtorzen} powt.";
            }
        }

        // Konstruktory
        public Wykonana_Seria(int id_treningu, int id_cwiczenia, byte numer_serii, short? liczba_powtorzen, decimal? ciezar_kg, int? czas_sekundy, int id = 0) : base(id)
        {
            Id_Treningu = id_treningu;
            Id_Cwiczenia = id_cwiczenia;
            Numer_Serii = numer_serii;
            Liczba_Powtorzen = liczba_powtorzen;
            Ciezar_Kg = ciezar_kg;
            Czas_Sekundy = czas_sekundy;
        }
    }
}
