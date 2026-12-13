using Microsoft.Data.SqlClient;
using PlanerTreningow.Modele;

namespace PlanerTreningow.Dane
{
    public class Repozytorium_Pomiarow : Repozytorium_Bazowe<Pomiar_Ciala>
    {
        protected override string Nazwa_Tabeli
        {
            get
            {
                return "PomiaryCiala";
            }
        }

        protected override string Nazwa_Klucza
        {
            get
            {
                return "IdPomiaru";
            }
        }

        protected override string Zapytanie_Pobierz
        {
            get
            {
                return @"
                    select IdPomiaru, IdUzytkownika, DataPomiaru, WagaKg, ObwodTaliiCm, ObwodKlatkiCm,
                           ObwodRamieniaCm, ProcentTkankiTluszczowej
                    from PomiaryCiala";
            }
        }

        protected override string Zapytanie_Dodaj
        {
            get
            {
                return @"
                    insert into PomiaryCiala (IdUzytkownika, DataPomiaru, WagaKg, ObwodTaliiCm, ObwodKlatkiCm, ObwodRamieniaCm, ProcentTkankiTluszczowej)
                    output inserted.IdPomiaru
                    values (@IdUzytkownika, @DataPomiaru, @WagaKg, @ObwodTaliiCm, @ObwodKlatkiCm, @ObwodRamieniaCm, @ProcentTkankiTluszczowej);";
            }
        }

        protected override string Zapytanie_Zaktualizuj
        {
            get
            {
                return @"
                    update PomiaryCiala
                    set DataPomiaru = @DataPomiaru, WagaKg = @WagaKg, ObwodTaliiCm = @ObwodTaliiCm, ObwodKlatkiCm = @ObwodKlatkiCm,
                        ObwodRamieniaCm = @ObwodRamieniaCm, ProcentTkankiTluszczowej = @ProcentTkankiTluszczowej
                    where IdPomiaru = @Id and IdUzytkownika = @IdUzytkownika;";
            }
        }

        protected override string Sortowanie
        {
            get
            {
                return "DataPomiaru desc";
            }
        }

        protected override Pomiar_Ciala Mapuj(SqlDataReader czytnik)
        {
            Pomiar_Ciala Temp_Pomiar = new Pomiar_Ciala(
                czytnik.GetInt32(czytnik.GetOrdinal("IdUzytkownika")),
                czytnik.GetDateTime(czytnik.GetOrdinal("DataPomiaru")),
                czytnik.GetDecimal(czytnik.GetOrdinal("WagaKg")),
                czytnik.GetInt32(czytnik.GetOrdinal("IdPomiaru")));

            Temp_Pomiar.Obwod_Talii_Cm = Wartosc_Lub_Null<decimal>(czytnik, "ObwodTaliiCm");
            Temp_Pomiar.Obwod_Klatki_Cm = Wartosc_Lub_Null<decimal>(czytnik, "ObwodKlatkiCm");
            Temp_Pomiar.Obwod_Ramienia_Cm = Wartosc_Lub_Null<decimal>(czytnik, "ObwodRamieniaCm");
            Temp_Pomiar.Procent_Tkanki_Tluszczowej = Wartosc_Lub_Null<decimal>(czytnik, "ProcentTkankiTluszczowej");
            return Temp_Pomiar;
        }

        protected override void Dodaj_Parametry(SqlCommand polecenie, Pomiar_Ciala obiekt)
        {
            Dodaj_Parametr(polecenie, "@IdUzytkownika", obiekt.Id_Uzytkownika);
            Dodaj_Parametr(polecenie, "@DataPomiaru", obiekt.Data_Pomiaru.Date);
            Dodaj_Parametr(polecenie, "@WagaKg", obiekt.Waga_Kg);
            Dodaj_Parametr(polecenie, "@ObwodTaliiCm", obiekt.Obwod_Talii_Cm);
            Dodaj_Parametr(polecenie, "@ObwodKlatkiCm", obiekt.Obwod_Klatki_Cm);
            Dodaj_Parametr(polecenie, "@ObwodRamieniaCm", obiekt.Obwod_Ramienia_Cm);
            Dodaj_Parametr(polecenie, "@ProcentTkankiTluszczowej", obiekt.Procent_Tkanki_Tluszczowej);
        }

        // Metody
        public List<Pomiar_Ciala> Pobierz_Dla_Uzytkownika(int id_uzytkownika)
        {
            return Pobierz_Gdzie("IdUzytkownika = @IdUzytkownika", Polecenie =>
            {
                Polecenie.Parameters.AddWithValue("@IdUzytkownika", id_uzytkownika);
            });
        }
    }
}
