using Microsoft.Data.SqlClient;
using PlanerTreningow.Modele;

namespace PlanerTreningow.Dane
{
    // Wspólne repozytorium dla słowników z kolumnami Nazwa i Opis
    public abstract class Repozytorium_Slownika<T> : Repozytorium_Bazowe<T> where T : Element_Slownika
    {
        protected override string Zapytanie_Pobierz
        {
            get
            {
                return $"select {Nazwa_Klucza}, Nazwa, Opis from {Nazwa_Tabeli}";
            }
        }

        protected override string Zapytanie_Dodaj
        {
            get
            {
                return $"insert into {Nazwa_Tabeli} (Nazwa, Opis) output inserted.{Nazwa_Klucza} values (@Nazwa, @Opis);";
            }
        }

        protected override string Zapytanie_Zaktualizuj
        {
            get
            {
                return $"update {Nazwa_Tabeli} set Nazwa = @Nazwa, Opis = @Opis where {Nazwa_Klucza} = @Id;";
            }
        }

        protected override string Sortowanie
        {
            get
            {
                return "Nazwa";
            }
        }

        // Tworzenie obiektu konkretnego słownika
        protected abstract T Utworz(string nazwa, string? opis, int id);

        protected override T Mapuj(SqlDataReader czytnik)
        {
            return Utworz(czytnik.GetString(1), Tekst_Lub_Null(czytnik, "Opis"), czytnik.GetInt32(0));
        }

        protected override void Dodaj_Parametry(SqlCommand polecenie, T obiekt)
        {
            Dodaj_Parametr(polecenie, "@Nazwa", obiekt.Nazwa);
            Dodaj_Parametr(polecenie, "@Opis", obiekt.Opis);
        }
    }

    public class Repozytorium_Kategorii : Repozytorium_Slownika<Kategoria_Cwiczenia>
    {
        protected override string Nazwa_Tabeli
        {
            get
            {
                return "KategorieCwiczen";
            }
        }

        protected override string Nazwa_Klucza
        {
            get
            {
                return "IdKategorii";
            }
        }

        protected override Kategoria_Cwiczenia Utworz(string nazwa, string? opis, int id)
        {
            return new Kategoria_Cwiczenia(nazwa, opis, id);
        }
    }

    public class Repozytorium_Sprzetu : Repozytorium_Slownika<Sprzet>
    {
        protected override string Nazwa_Tabeli
        {
            get
            {
                return "Sprzet";
            }
        }

        protected override string Nazwa_Klucza
        {
            get
            {
                return "IdSprzetu";
            }
        }

        protected override Sprzet Utworz(string nazwa, string? opis, int id)
        {
            return new Sprzet(nazwa, opis, id);
        }
    }
}
