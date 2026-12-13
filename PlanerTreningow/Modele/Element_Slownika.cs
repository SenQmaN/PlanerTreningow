namespace PlanerTreningow.Modele
{
    // Klasa abstrakcyjna dla prostych słowników z nazwą i opisem
    public abstract class Element_Slownika : Encja
    {
        // Pola
        private string _Nazwa = "";
        private string? _Opis;

        // Właściwości
        public string Nazwa
        {
            get
            {
                return _Nazwa;
            }

            set
            {
                _Nazwa = Sprawdz_Tekst(value, "Nazwa", 60);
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
                _Opis = Sprawdz_Tekst_Opcjonalny(value, "Opis", 300);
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
        protected Element_Slownika(string nazwa, string? opis, int id = 0) : base(id)
        {
            Nazwa = nazwa;
            Opis = opis;
        }
    }

    public class Kategoria_Cwiczenia : Element_Slownika
    {
        // Konstruktory
        public Kategoria_Cwiczenia(string nazwa, string? opis, int id = 0) : base(nazwa, opis, id)
        {
        }
    }

    public class Sprzet : Element_Slownika
    {
        // Konstruktory
        public Sprzet(string nazwa, string? opis, int id = 0) : base(nazwa, opis, id)
        {
        }
    }
}
