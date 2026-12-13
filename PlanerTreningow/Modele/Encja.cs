namespace PlanerTreningow.Modele
{
    // Klasa abstrakcyjna, wspólna podstawa wszystkich obiektów zapisywanych w bazie
    public abstract class Encja
    {
        // Pola
        private int _Id;

        // Właściwości
        public int Id
        {
            get
            {
                return _Id;
            }

            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(Id), "Identyfikator nie może być ujemny!");
                }

                _Id = value;
            }
        }

        // Obiekt z Id równym 0 nie został jeszcze zapisany w bazie
        public bool Czy_Nowy
        {
            get
            {
                return Id == 0;
            }
        }

        // Właściwości abstrakcyjne
        public abstract string Podsumowanie { get; }

        // Konstruktory
        protected Encja(int id = 0)
        {
            Id = id;
        }

        // Metody
        public override string ToString()
        {
            return Podsumowanie;
        }

        // Funkcje pomocnicze dla klas pochodnych
        protected static string Sprawdz_Tekst(string? wartosc, string nazwa_pola, int maksymalna_dlugosc)
        {
            string Temp_Wartosc = (wartosc ?? "").Trim();

            if (Temp_Wartosc.Length == 0)
            {
                throw new ArgumentException($"Pole \"{nazwa_pola}\" nie może być puste!", nazwa_pola);
            }

            if (Temp_Wartosc.Length > maksymalna_dlugosc)
            {
                throw new ArgumentException($"Pole \"{nazwa_pola}\" może mieć najwyżej {maksymalna_dlugosc} znaków!", nazwa_pola);
            }

            return Temp_Wartosc;
        }

        protected static string? Sprawdz_Tekst_Opcjonalny(string? wartosc, string nazwa_pola, int maksymalna_dlugosc)
        {
            string Temp_Wartosc = (wartosc ?? "").Trim();

            if (Temp_Wartosc.Length == 0)
            {
                return null;
            }

            if (Temp_Wartosc.Length > maksymalna_dlugosc)
            {
                throw new ArgumentException($"Pole \"{nazwa_pola}\" może mieć najwyżej {maksymalna_dlugosc} znaków!", nazwa_pola);
            }

            return Temp_Wartosc;
        }
    }
}
