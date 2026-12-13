namespace PlanerTreningow.Modele
{
    // Trening odbyty przez użytkownika, może być realizacją planu albo treningiem wolnym
    public class Trening : Encja
    {
        // Pola
        private short _Czas_Trwania_Min = 1;
        private byte? _Samopoczucie;
        private string? _Notatki;

        // Właściwości
        public int Id_Uzytkownika { get; set; }
        public int? Id_Planu { get; set; }
        public string Nazwa_Planu { get; set; } = "";
        public DateTime Data_Treningu { get; set; } = DateTime.Now;

        public short Czas_Trwania_Min
        {
            get
            {
                return _Czas_Trwania_Min;
            }

            set
            {
                if (value < 1 || value > 600)
                {
                    throw new ArgumentOutOfRangeException(nameof(Czas_Trwania_Min), "Czas trwania musi mieścić się w przedziale 1–600 minut!");
                }

                _Czas_Trwania_Min = value;
            }
        }

        public byte? Samopoczucie
        {
            get
            {
                return _Samopoczucie;
            }

            set
            {
                if (value != null && (value < 1 || value > 5))
                {
                    throw new ArgumentOutOfRangeException(nameof(Samopoczucie), "Samopoczucie musi mieścić się w przedziale 1–5!");
                }

                _Samopoczucie = value;
            }
        }

        public string? Notatki
        {
            get
            {
                return _Notatki;
            }

            set
            {
                _Notatki = Sprawdz_Tekst_Opcjonalny(value, "Notatki", 500);
            }
        }

        public string Rodzaj_Treningu
        {
            get
            {
                if (Id_Planu == null)
                {
                    return "Trening wolny";
                }

                return Nazwa_Planu;
            }
        }

        public override string Podsumowanie
        {
            get
            {
                return $"{Data_Treningu:dd.MM.yyyy HH:mm}, {Rodzaj_Treningu}, {Czas_Trwania_Min} min";
            }
        }

        // Konstruktory
        public Trening(int id_uzytkownika, int? id_planu, DateTime data_treningu, short czas_trwania_min, byte? samopoczucie, string? notatki, int id = 0) : base(id)
        {
            Id_Uzytkownika = id_uzytkownika;
            Id_Planu = id_planu;
            Data_Treningu = data_treningu;
            Czas_Trwania_Min = czas_trwania_min;
            Samopoczucie = samopoczucie;
            Notatki = notatki;
        }
    }
}
