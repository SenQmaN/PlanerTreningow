using Microsoft.Data.SqlClient;
using PlanerTreningow.Modele;

namespace PlanerTreningow.Dane
{
    public class Repozytorium_Celow : Repozytorium_Bazowe<Cel>
    {
        protected override string Nazwa_Tabeli
        {
            get
            {
                return "Cele";
            }
        }

        protected override string Nazwa_Klucza
        {
            get
            {
                return "IdCelu";
            }
        }

        protected override string Zapytanie_Pobierz
        {
            get
            {
                return @"
                    select Cele.IdCelu, Cele.IdUzytkownika, Cele.IdCwiczenia, c.Nazwa as NazwaCwiczenia, Cele.TypCelu,
                           Cele.WartoscDocelowa, Cele.DataRozpoczecia, Cele.TerminRealizacji, Cele.Status
                    from Cele
                    left join Cwiczenia c on c.IdCwiczenia = Cele.IdCwiczenia";
            }
        }

        protected override string Zapytanie_Dodaj
        {
            get
            {
                return @"
                    insert into Cele (IdUzytkownika, IdCwiczenia, TypCelu, WartoscDocelowa, DataRozpoczecia, TerminRealizacji, Status)
                    output inserted.IdCelu
                    values (@IdUzytkownika, @IdCwiczenia, @TypCelu, @WartoscDocelowa, @DataRozpoczecia, @TerminRealizacji, @Status);";
            }
        }

        protected override string Zapytanie_Zaktualizuj
        {
            get
            {
                return @"
                    update Cele
                    set IdCwiczenia = @IdCwiczenia, TypCelu = @TypCelu, WartoscDocelowa = @WartoscDocelowa,
                        DataRozpoczecia = @DataRozpoczecia, TerminRealizacji = @TerminRealizacji, Status = @Status
                    where IdCelu = @Id and IdUzytkownika = @IdUzytkownika;";
            }
        }

        protected override string Sortowanie
        {
            get
            {
                return "Cele.Status desc, Cele.TerminRealizacji";
            }
        }

        protected override Cel Mapuj(SqlDataReader czytnik)
        {
            Cel Temp_Cel = new Cel(
                czytnik.GetInt32(czytnik.GetOrdinal("IdUzytkownika")),
                Wartosc_Lub_Null<int>(czytnik, "IdCwiczenia"),
                czytnik.GetString(czytnik.GetOrdinal("TypCelu")),
                czytnik.GetDecimal(czytnik.GetOrdinal("WartoscDocelowa")),
                czytnik.GetDateTime(czytnik.GetOrdinal("DataRozpoczecia")),
                Wartosc_Lub_Null<DateTime>(czytnik, "TerminRealizacji"),
                czytnik.GetString(czytnik.GetOrdinal("Status")),
                czytnik.GetInt32(czytnik.GetOrdinal("IdCelu")));

            Temp_Cel.Nazwa_Cwiczenia = Tekst_Lub_Null(czytnik, "NazwaCwiczenia") ?? "";
            return Temp_Cel;
        }

        protected override void Dodaj_Parametry(SqlCommand polecenie, Cel obiekt)
        {
            Dodaj_Parametr(polecenie, "@IdUzytkownika", obiekt.Id_Uzytkownika);
            Dodaj_Parametr(polecenie, "@IdCwiczenia", obiekt.Id_Cwiczenia);
            Dodaj_Parametr(polecenie, "@TypCelu", obiekt.Typ_Celu);
            Dodaj_Parametr(polecenie, "@WartoscDocelowa", obiekt.Wartosc_Docelowa);
            Dodaj_Parametr(polecenie, "@DataRozpoczecia", obiekt.Data_Rozpoczecia.Date);
            Dodaj_Parametr(polecenie, "@TerminRealizacji", obiekt.Termin_Realizacji?.Date);
            Dodaj_Parametr(polecenie, "@Status", obiekt.Status);
        }

        // Metody
        public List<Cel> Pobierz_Dla_Uzytkownika(int id_uzytkownika)
        {
            return Pobierz_Gdzie("Cele.IdUzytkownika = @IdUzytkownika", Polecenie =>
            {
                Polecenie.Parameters.AddWithValue("@IdUzytkownika", id_uzytkownika);
            });
        }
    }
}
