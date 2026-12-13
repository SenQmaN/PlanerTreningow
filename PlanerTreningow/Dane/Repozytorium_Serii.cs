using Microsoft.Data.SqlClient;
using PlanerTreningow.Modele;

namespace PlanerTreningow.Dane
{
    public class Repozytorium_Serii : Repozytorium_Bazowe<Wykonana_Seria>
    {
        protected override string Nazwa_Tabeli
        {
            get
            {
                return "WykonaneSerie";
            }
        }

        protected override string Nazwa_Klucza
        {
            get
            {
                return "IdSerii";
            }
        }

        protected override string Zapytanie_Pobierz
        {
            get
            {
                return @"
                    select WykonaneSerie.IdSerii, WykonaneSerie.IdTreningu, WykonaneSerie.IdCwiczenia, c.Nazwa as NazwaCwiczenia,
                           WykonaneSerie.NumerSerii, WykonaneSerie.LiczbaPowtorzen, WykonaneSerie.CiezarKg, WykonaneSerie.CzasSekundy
                    from WykonaneSerie
                    join Cwiczenia c on c.IdCwiczenia = WykonaneSerie.IdCwiczenia
                    join Treningi t on t.IdTreningu = WykonaneSerie.IdTreningu";
            }
        }

        protected override string Zapytanie_Dodaj
        {
            get
            {
                return @"
                    insert into WykonaneSerie (IdTreningu, IdCwiczenia, NumerSerii, LiczbaPowtorzen, CiezarKg, CzasSekundy)
                    output inserted.IdSerii
                    values (@IdTreningu, @IdCwiczenia, @NumerSerii, @LiczbaPowtorzen, @CiezarKg, @CzasSekundy);";
            }
        }

        protected override string Zapytanie_Zaktualizuj
        {
            get
            {
                return @"
                    update WykonaneSerie
                    set IdCwiczenia = @IdCwiczenia, NumerSerii = @NumerSerii, LiczbaPowtorzen = @LiczbaPowtorzen,
                        CiezarKg = @CiezarKg, CzasSekundy = @CzasSekundy
                    where IdSerii = @Id and IdTreningu = @IdTreningu;";
            }
        }

        protected override string Sortowanie
        {
            get
            {
                return "c.Nazwa, WykonaneSerie.NumerSerii";
            }
        }

        protected override Wykonana_Seria Mapuj(SqlDataReader czytnik)
        {
            Wykonana_Seria Temp_Seria = new Wykonana_Seria(
                czytnik.GetInt32(czytnik.GetOrdinal("IdTreningu")),
                czytnik.GetInt32(czytnik.GetOrdinal("IdCwiczenia")),
                czytnik.GetByte(czytnik.GetOrdinal("NumerSerii")),
                Wartosc_Lub_Null<short>(czytnik, "LiczbaPowtorzen"),
                Wartosc_Lub_Null<decimal>(czytnik, "CiezarKg"),
                Wartosc_Lub_Null<int>(czytnik, "CzasSekundy"),
                czytnik.GetInt32(czytnik.GetOrdinal("IdSerii")));

            Temp_Seria.Nazwa_Cwiczenia = czytnik.GetString(czytnik.GetOrdinal("NazwaCwiczenia"));
            return Temp_Seria;
        }

        protected override void Dodaj_Parametry(SqlCommand polecenie, Wykonana_Seria obiekt)
        {
            Dodaj_Parametr(polecenie, "@IdTreningu", obiekt.Id_Treningu);
            Dodaj_Parametr(polecenie, "@IdCwiczenia", obiekt.Id_Cwiczenia);
            Dodaj_Parametr(polecenie, "@NumerSerii", obiekt.Numer_Serii);
            Dodaj_Parametr(polecenie, "@LiczbaPowtorzen", obiekt.Liczba_Powtorzen);
            Dodaj_Parametr(polecenie, "@CiezarKg", obiekt.Ciezar_Kg);
            Dodaj_Parametr(polecenie, "@CzasSekundy", obiekt.Czas_Sekundy);
        }

        // Metody
        public List<Wykonana_Seria> Pobierz_Dla_Treningu(int id_treningu)
        {
            return Pobierz_Gdzie("WykonaneSerie.IdTreningu = @IdTreningu", Polecenie =>
            {
                Polecenie.Parameters.AddWithValue("@IdTreningu", id_treningu);
            });
        }

        // Wszystkie serie użytkownika, potrzebne do statystyk
        public List<Wykonana_Seria> Pobierz_Dla_Uzytkownika(int id_uzytkownika)
        {
            return Pobierz_Gdzie("t.IdUzytkownika = @IdUzytkownika", Polecenie =>
            {
                Polecenie.Parameters.AddWithValue("@IdUzytkownika", id_uzytkownika);
            });
        }
    }
}
