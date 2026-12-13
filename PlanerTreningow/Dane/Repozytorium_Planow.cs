using Microsoft.Data.SqlClient;
using PlanerTreningow.Modele;

namespace PlanerTreningow.Dane
{
    public class Repozytorium_Planow : Repozytorium_Bazowe<Plan_Treningowy>
    {
        protected override string Nazwa_Tabeli
        {
            get
            {
                return "PlanyTreningowe";
            }
        }

        protected override string Nazwa_Klucza
        {
            get
            {
                return "IdPlanu";
            }
        }

        protected override string Zapytanie_Pobierz
        {
            get
            {
                return "select IdPlanu, IdUzytkownika, Nazwa, Opis, DataUtworzenia, CzyAktywny from PlanyTreningowe";
            }
        }

        protected override string Zapytanie_Dodaj
        {
            get
            {
                return @"
                    insert into PlanyTreningowe (IdUzytkownika, Nazwa, Opis, DataUtworzenia, CzyAktywny)
                    output inserted.IdPlanu
                    values (@IdUzytkownika, @Nazwa, @Opis, @DataUtworzenia, @CzyAktywny);";
            }
        }

        protected override string Zapytanie_Zaktualizuj
        {
            get
            {
                return @"
                    update PlanyTreningowe
                    set Nazwa = @Nazwa, Opis = @Opis, DataUtworzenia = @DataUtworzenia, CzyAktywny = @CzyAktywny
                    where IdPlanu = @Id and IdUzytkownika = @IdUzytkownika;";
            }
        }

        protected override string Sortowanie
        {
            get
            {
                return "CzyAktywny desc, DataUtworzenia desc";
            }
        }

        protected override Plan_Treningowy Mapuj(SqlDataReader czytnik)
        {
            Plan_Treningowy Temp_Plan = new Plan_Treningowy(
                czytnik.GetInt32(czytnik.GetOrdinal("IdUzytkownika")),
                czytnik.GetString(czytnik.GetOrdinal("Nazwa")),
                Tekst_Lub_Null(czytnik, "Opis"),
                czytnik.GetBoolean(czytnik.GetOrdinal("CzyAktywny")),
                czytnik.GetInt32(czytnik.GetOrdinal("IdPlanu")));

            Temp_Plan.Data_Utworzenia = czytnik.GetDateTime(czytnik.GetOrdinal("DataUtworzenia"));
            return Temp_Plan;
        }

        protected override void Dodaj_Parametry(SqlCommand polecenie, Plan_Treningowy obiekt)
        {
            Dodaj_Parametr(polecenie, "@IdUzytkownika", obiekt.Id_Uzytkownika);
            Dodaj_Parametr(polecenie, "@Nazwa", obiekt.Nazwa);
            Dodaj_Parametr(polecenie, "@Opis", obiekt.Opis);
            Dodaj_Parametr(polecenie, "@DataUtworzenia", obiekt.Data_Utworzenia.Date);
            Dodaj_Parametr(polecenie, "@CzyAktywny", obiekt.Czy_Aktywny);
        }

        // Użytkownik ma najwyżej jeden aktywny plan
        protected override void Po_Zapisie(Plan_Treningowy obiekt, SqlConnection polaczenie, SqlTransaction transakcja)
        {
            if (!obiekt.Czy_Aktywny)
            {
                return;
            }

            using (SqlCommand Polecenie = new SqlCommand("update PlanyTreningowe set CzyAktywny = 0 where IdUzytkownika = @IdUzytkownika and IdPlanu <> @IdPlanu;", polaczenie, transakcja))
            {
                Polecenie.Parameters.AddWithValue("@IdUzytkownika", obiekt.Id_Uzytkownika);
                Polecenie.Parameters.AddWithValue("@IdPlanu", obiekt.Id);
                Polecenie.ExecuteNonQuery();
            }
        }

        // Metody
        public List<Plan_Treningowy> Pobierz_Dla_Uzytkownika(int id_uzytkownika)
        {
            return Pobierz_Gdzie("IdUzytkownika = @IdUzytkownika", Polecenie =>
            {
                Polecenie.Parameters.AddWithValue("@IdUzytkownika", id_uzytkownika);
            });
        }
    }
}
