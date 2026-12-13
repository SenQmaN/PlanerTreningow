using PlanerTreningow.Modele;

namespace PlanerTreningow.Uslugi
{
    // Informacja o zalogowanym użytkowniku dostępna w całym programie
    public static class Sesja
    {
        private static Uzytkownik? _Zalogowany_Uzytkownik;

        public static Uzytkownik Zalogowany_Uzytkownik
        {
            get
            {
                if (_Zalogowany_Uzytkownik == null)
                {
                    throw new InvalidOperationException("Żaden użytkownik nie jest zalogowany!");
                }

                return _Zalogowany_Uzytkownik;
            }
        }

        public static bool Czy_Zalogowany
        {
            get
            {
                return _Zalogowany_Uzytkownik != null;
            }
        }

        public static void Zaloguj(Uzytkownik uzytkownik)
        {
            _Zalogowany_Uzytkownik = uzytkownik;
        }

        public static void Wyloguj()
        {
            _Zalogowany_Uzytkownik = null;
        }
    }
}
