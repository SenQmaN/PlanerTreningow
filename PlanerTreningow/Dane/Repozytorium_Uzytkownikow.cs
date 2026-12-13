using Microsoft.Data.SqlClient;
using PlanerTreningow.Modele;

namespace PlanerTreningow.Dane
{
    public class Repozytorium_Uzytkownikow : Repozytorium_Bazowe<Uzytkownik>
    {
        protected override string Nazwa_Tabeli
        {
            get
            {
                return "Uzytkownicy";
            }
        }

        protected override string Nazwa_Klucza
        {
            get
            {
                return "IdUzytkownika";
            }
        }

        protected override string Zapytanie_Pobierz
        {
            get
            {
                return @"
                    select IdUzytkownika, Login, HasloHash, Imie, Nazwisko, Email,
                           DataUrodzenia, Plec, WzrostCm, DataRejestracji
                    from Uzytkownicy";
            }
        }

        protected override string Zapytanie_Dodaj
        {
            get
            {
                return @"
                    insert into Uzytkownicy (Login, HasloHash, Imie, Nazwisko, Email, DataUrodzenia, Plec, WzrostCm)
                    output inserted.IdUzytkownika
                    values (@Login, @HasloHash, @Imie, @Nazwisko, @Email, @DataUrodzenia, @Plec, @WzrostCm);";
            }
        }

        protected override string Zapytanie_Zaktualizuj
        {
            get
            {
                return @"
                    update Uzytkownicy
                    set Login = @Login, HasloHash = @HasloHash, Imie = @Imie, Nazwisko = @Nazwisko, Email = @Email,
                        DataUrodzenia = @DataUrodzenia, Plec = @Plec, WzrostCm = @WzrostCm
                    where IdUzytkownika = @Id;";
            }
        }

        protected override Uzytkownik Mapuj(SqlDataReader czytnik)
        {
            Uzytkownik Temp_Uzytkownik = new Uzytkownik(
                czytnik.GetString(czytnik.GetOrdinal("Login")),
                czytnik.GetString(czytnik.GetOrdinal("Imie")),
                czytnik.GetString(czytnik.GetOrdinal("Nazwisko")),
                czytnik.GetString(czytnik.GetOrdinal("Email")),
                czytnik.GetInt32(czytnik.GetOrdinal("IdUzytkownika")));

            Temp_Uzytkownik.Haslo_Hash = czytnik.GetString(czytnik.GetOrdinal("HasloHash"));
            Temp_Uzytkownik.Data_Urodzenia = Wartosc_Lub_Null<DateTime>(czytnik, "DataUrodzenia");
            Temp_Uzytkownik.Plec = Tekst_Lub_Null(czytnik, "Plec");
            Temp_Uzytkownik.Wzrost_Cm = Wartosc_Lub_Null<short>(czytnik, "WzrostCm");
            Temp_Uzytkownik.Data_Rejestracji = czytnik.GetDateTime(czytnik.GetOrdinal("DataRejestracji"));

            return Temp_Uzytkownik;
        }

        protected override void Dodaj_Parametry(SqlCommand polecenie, Uzytkownik obiekt)
        {
            Dodaj_Parametr(polecenie, "@Login", obiekt.Login);
            Dodaj_Parametr(polecenie, "@HasloHash", obiekt.Haslo_Hash);
            Dodaj_Parametr(polecenie, "@Imie", obiekt.Imie);
            Dodaj_Parametr(polecenie, "@Nazwisko", obiekt.Nazwisko);
            Dodaj_Parametr(polecenie, "@Email", obiekt.Email);
            Dodaj_Parametr(polecenie, "@DataUrodzenia", obiekt.Data_Urodzenia);
            Dodaj_Parametr(polecenie, "@Plec", obiekt.Plec);
            Dodaj_Parametr(polecenie, "@WzrostCm", obiekt.Wzrost_Cm);
        }

        // Metody
        public Uzytkownik? Pobierz_Po_Loginie(string login)
        {
            List<Uzytkownik> Wynik = Pobierz_Gdzie("Login = @Login", Polecenie =>
            {
                Polecenie.Parameters.AddWithValue("@Login", login.Trim());
            });

            return Wynik.FirstOrDefault();
        }
    }
}
