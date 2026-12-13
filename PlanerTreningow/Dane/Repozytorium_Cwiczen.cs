using Microsoft.Data.SqlClient;
using PlanerTreningow.Modele;

namespace PlanerTreningow.Dane
{
    public class Repozytorium_Cwiczen : Repozytorium_Bazowe<Cwiczenie>
    {
        protected override string Nazwa_Tabeli
        {
            get
            {
                return "Cwiczenia";
            }
        }

        protected override string Nazwa_Klucza
        {
            get
            {
                return "IdCwiczenia";
            }
        }

        // Lista sprzętu jest sklejana z tabeli łączącej
        protected override string Zapytanie_Pobierz
        {
            get
            {
                return @"
                    select Cwiczenia.IdCwiczenia, Cwiczenia.IdKategorii, k.Nazwa as NazwaKategorii,
                           Cwiczenia.Nazwa, Cwiczenia.Opis, Cwiczenia.TypCwiczenia, Cwiczenia.PoziomTrudnosci,
                           (select string_agg(s.Nazwa, ', ') within group (order by s.Nazwa)
                            from CwiczeniaSprzet cs
                            join Sprzet s on s.IdSprzetu = cs.IdSprzetu
                            where cs.IdCwiczenia = Cwiczenia.IdCwiczenia) as ListaSprzetu,
                           (select string_agg(cast(cs.IdSprzetu as nvarchar(10)), ',')
                            from CwiczeniaSprzet cs
                            where cs.IdCwiczenia = Cwiczenia.IdCwiczenia) as IdSprzetu
                    from Cwiczenia
                    join KategorieCwiczen k on k.IdKategorii = Cwiczenia.IdKategorii";
            }
        }

        protected override string Zapytanie_Dodaj
        {
            get
            {
                return @"
                    insert into Cwiczenia (IdKategorii, Nazwa, Opis, TypCwiczenia, PoziomTrudnosci)
                    output inserted.IdCwiczenia
                    values (@IdKategorii, @Nazwa, @Opis, @TypCwiczenia, @PoziomTrudnosci);";
            }
        }

        protected override string Zapytanie_Zaktualizuj
        {
            get
            {
                return @"
                    update Cwiczenia
                    set IdKategorii = @IdKategorii, Nazwa = @Nazwa, Opis = @Opis,
                        TypCwiczenia = @TypCwiczenia, PoziomTrudnosci = @PoziomTrudnosci
                    where IdCwiczenia = @Id;";
            }
        }

        protected override string Sortowanie
        {
            get
            {
                return "Cwiczenia.Nazwa";
            }
        }

        protected override Cwiczenie Mapuj(SqlDataReader czytnik)
        {
            Cwiczenie Temp_Cwiczenie = Cwiczenie.Utworz(
                czytnik.GetString(czytnik.GetOrdinal("TypCwiczenia")),
                czytnik.GetInt32(czytnik.GetOrdinal("IdKategorii")),
                czytnik.GetString(czytnik.GetOrdinal("Nazwa")),
                Tekst_Lub_Null(czytnik, "Opis"),
                czytnik.GetByte(czytnik.GetOrdinal("PoziomTrudnosci")),
                czytnik.GetInt32(czytnik.GetOrdinal("IdCwiczenia")));

            Temp_Cwiczenie.Nazwa_Kategorii = czytnik.GetString(czytnik.GetOrdinal("NazwaKategorii"));
            Temp_Cwiczenie.Lista_Sprzetu = Tekst_Lub_Null(czytnik, "ListaSprzetu") ?? "";

            string Temp_Id_Sprzetu = Tekst_Lub_Null(czytnik, "IdSprzetu") ?? "";
            foreach (string Id_Tekst in Temp_Id_Sprzetu.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                Temp_Cwiczenie.Id_Sprzetu.Add(int.Parse(Id_Tekst));
            }

            return Temp_Cwiczenie;
        }

        protected override void Dodaj_Parametry(SqlCommand polecenie, Cwiczenie obiekt)
        {
            Dodaj_Parametr(polecenie, "@IdKategorii", obiekt.Id_Kategorii);
            Dodaj_Parametr(polecenie, "@Nazwa", obiekt.Nazwa);
            Dodaj_Parametr(polecenie, "@Opis", obiekt.Opis);
            Dodaj_Parametr(polecenie, "@TypCwiczenia", obiekt.Typ_Cwiczenia);
            Dodaj_Parametr(polecenie, "@PoziomTrudnosci", obiekt.Poziom_Trudnosci);
        }

        // Zapis sprzętu do tabeli łączącej w tej samej transakcji co ćwiczenie
        protected override void Po_Zapisie(Cwiczenie obiekt, SqlConnection polaczenie, SqlTransaction transakcja)
        {
            using (SqlCommand Polecenie_Usun = new SqlCommand("delete from CwiczeniaSprzet where IdCwiczenia = @IdCwiczenia;", polaczenie, transakcja))
            {
                Polecenie_Usun.Parameters.AddWithValue("@IdCwiczenia", obiekt.Id);
                Polecenie_Usun.ExecuteNonQuery();
            }

            foreach (int Id_Sprzetu in obiekt.Id_Sprzetu.Distinct())
            {
                using (SqlCommand Polecenie_Dodaj = new SqlCommand("insert into CwiczeniaSprzet (IdCwiczenia, IdSprzetu) values (@IdCwiczenia, @IdSprzetu);", polaczenie, transakcja))
                {
                    Polecenie_Dodaj.Parameters.AddWithValue("@IdCwiczenia", obiekt.Id);
                    Polecenie_Dodaj.Parameters.AddWithValue("@IdSprzetu", Id_Sprzetu);
                    Polecenie_Dodaj.ExecuteNonQuery();
                }
            }
        }
    }
}
