namespace PlanerTreningow.Modele
{
    public class Uzytkownik : Encja
    {
        // Pola
        private string _Login = "";
        private string _Imie = "";
        private string _Nazwisko = "";
        private string _Email = "";
        private string? _Plec;
        private short? _Wzrost_Cm;

        // Właściwości
        public string Login
        {
            get
            {
                return _Login;
            }

            set
            {
                string Temp_Login = Sprawdz_Tekst(value, "Login", 50);

                if (Temp_Login.Length < 3)
                {
                    throw new ArgumentException("Login musi mieć co najmniej 3 znaki!", nameof(Login));
                }

                _Login = Temp_Login;
            }
        }

        public string Haslo_Hash { get; set; } = "";

        public string Imie
        {
            get
            {
                return _Imie;
            }

            set
            {
                _Imie = Sprawdz_Tekst(value, "Imię", 50);
            }
        }

        public string Nazwisko
        {
            get
            {
                return _Nazwisko;
            }

            set
            {
                _Nazwisko = Sprawdz_Tekst(value, "Nazwisko", 80);
            }
        }

        public string Email
        {
            get
            {
                return _Email;
            }

            set
            {
                string Temp_Email = Sprawdz_Tekst(value, "E-mail", 120);

                int Pozycja_Malpy = Temp_Email.IndexOf('@');
                if (Pozycja_Malpy < 1 || Temp_Email.LastIndexOf('.') < Pozycja_Malpy + 2)
                {
                    throw new ArgumentException("Niepoprawny adres e-mail!", nameof(Email));
                }

                _Email = Temp_Email;
            }
        }

        public DateTime? Data_Urodzenia { get; set; }

        public string? Plec
        {
            get
            {
                return _Plec;
            }

            set
            {
                if (value != null && value != "K" && value != "M")
                {
                    throw new ArgumentOutOfRangeException(nameof(Plec), "Płeć może mieć wartość K lub M!");
                }

                _Plec = value;
            }
        }

        public short? Wzrost_Cm
        {
            get
            {
                return _Wzrost_Cm;
            }

            set
            {
                if (value != null && (value < 100 || value > 250))
                {
                    throw new ArgumentOutOfRangeException(nameof(Wzrost_Cm), "Wzrost musi mieścić się w przedziale 100–250 cm!");
                }

                _Wzrost_Cm = value;
            }
        }

        public DateTime Data_Rejestracji { get; set; } = DateTime.Now;

        public override string Podsumowanie
        {
            get
            {
                return $"{Imie} {Nazwisko}";
            }
        }

        // Konstruktory
        public Uzytkownik(string login, string imie, string nazwisko, string email, int id = 0) : base(id)
        {
            Login = login;
            Imie = imie;
            Nazwisko = nazwisko;
            Email = email;
        }
    }
}
