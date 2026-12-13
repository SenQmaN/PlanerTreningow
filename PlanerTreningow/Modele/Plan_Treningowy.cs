namespace PlanerTreningow.Modele
{
    public class Plan_Treningowy : Encja
    {
        // Pola
        private string _Nazwa = "";
        private string? _Opis;

        // Właściwości
        public int Id_Uzytkownika { get; set; }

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

        public DateTime Data_Utworzenia { get; set; } = DateTime.Today;
        public bool Czy_Aktywny { get; set; }

        public string Status_Planu
        {
            get
            {
                if (Czy_Aktywny)
                {
                    return "Aktywny";
                }

                return "Nieaktywny";
            }
        }

        public override string Podsumowanie
        {
            get
            {
                return Nazwa;
            }
        }

        // Konstruktory
        public Plan_Treningowy(int id_uzytkownika, string nazwa, string? opis, bool czy_aktywny, int id = 0) : base(id)
        {
            Id_Uzytkownika = id_uzytkownika;
            Nazwa = nazwa;
            Opis = opis;
            Czy_Aktywny = czy_aktywny;
        }
    }
}
