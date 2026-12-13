using Microsoft.Data.SqlClient;
using PlanerTreningow.Modele;

namespace PlanerTreningow.Dane
{
    public class Repozytorium_Treningow : Repozytorium_Bazowe<Trening>
    {
        protected override string Nazwa_Tabeli
        {
            get
            {
                return "Treningi";
            }
        }

        protected override string Nazwa_Klucza
        {
            get
            {
                return "IdTreningu";
            }
        }

        protected override string Zapytanie_Pobierz
        {
            get
            {
                return @"
                    select Treningi.IdTreningu, Treningi.IdUzytkownika, Treningi.IdPlanu, p.Nazwa as NazwaPlanu,
                           Treningi.DataTreningu, Treningi.CzasTrwaniaMin, Treningi.Samopoczucie, Treningi.Notatki
                    from Treningi
                    left join PlanyTreningowe p on p.IdPlanu = Treningi.IdPlanu";
            }
        }

        protected override string Zapytanie_Dodaj
        {
            get
            {
                return @"
                    insert into Treningi (IdUzytkownika, IdPlanu, DataTreningu, CzasTrwaniaMin, Samopoczucie, Notatki)
                    output inserted.IdTreningu
                    values (@IdUzytkownika, @IdPlanu, @DataTreningu, @CzasTrwaniaMin, @Samopoczucie, @Notatki);";
            }
        }

        protected override string Zapytanie_Zaktualizuj
        {
            get
            {
                return @"
                    update Treningi
                    set IdPlanu = @IdPlanu, DataTreningu = @DataTreningu, CzasTrwaniaMin = @CzasTrwaniaMin,
                        Samopoczucie = @Samopoczucie, Notatki = @Notatki
                    where IdTreningu = @Id and IdUzytkownika = @IdUzytkownika;";
            }
        }

        protected override string Sortowanie
        {
            get
            {
                return "Treningi.DataTreningu desc";
            }
        }

        protected override Trening Mapuj(SqlDataReader czytnik)
        {
            Trening Temp_Trening = new Trening(
                czytnik.GetInt32(czytnik.GetOrdinal("IdUzytkownika")),
                Wartosc_Lub_Null<int>(czytnik, "IdPlanu"),
                czytnik.GetDateTime(czytnik.GetOrdinal("DataTreningu")),
                czytnik.GetInt16(czytnik.GetOrdinal("CzasTrwaniaMin")),
                Wartosc_Lub_Null<byte>(czytnik, "Samopoczucie"),
                Tekst_Lub_Null(czytnik, "Notatki"),
                czytnik.GetInt32(czytnik.GetOrdinal("IdTreningu")));

            Temp_Trening.Nazwa_Planu = Tekst_Lub_Null(czytnik, "NazwaPlanu") ?? "";
            return Temp_Trening;
        }

        protected override void Dodaj_Parametry(SqlCommand polecenie, Trening obiekt)
        {
            Dodaj_Parametr(polecenie, "@IdUzytkownika", obiekt.Id_Uzytkownika);
            Dodaj_Parametr(polecenie, "@IdPlanu", obiekt.Id_Planu);
            Dodaj_Parametr(polecenie, "@DataTreningu", obiekt.Data_Treningu);
            Dodaj_Parametr(polecenie, "@CzasTrwaniaMin", obiekt.Czas_Trwania_Min);
            Dodaj_Parametr(polecenie, "@Samopoczucie", obiekt.Samopoczucie);
            Dodaj_Parametr(polecenie, "@Notatki", obiekt.Notatki);
        }

        // Metody
        public List<Trening> Pobierz_Dla_Uzytkownika(int id_uzytkownika)
        {
            return Pobierz_Gdzie("Treningi.IdUzytkownika = @IdUzytkownika", Polecenie =>
            {
                Polecenie.Parameters.AddWithValue("@IdUzytkownika", id_uzytkownika);
            });
        }
    }
}
