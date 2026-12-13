using Microsoft.Data.SqlClient;
using PlanerTreningow.Modele;

namespace PlanerTreningow.Dane
{
    public class Repozytorium_Pozycji_Planu : Repozytorium_Bazowe<Pozycja_Planu>
    {
        protected override string Nazwa_Tabeli
        {
            get
            {
                return "PozycjePlanu";
            }
        }

        protected override string Nazwa_Klucza
        {
            get
            {
                return "IdPozycji";
            }
        }

        protected override string Zapytanie_Pobierz
        {
            get
            {
                return @"
                    select PozycjePlanu.IdPozycji, PozycjePlanu.IdPlanu, PozycjePlanu.IdCwiczenia, c.Nazwa as NazwaCwiczenia,
                           PozycjePlanu.DzienTygodnia, PozycjePlanu.Kolejnosc, PozycjePlanu.LiczbaSerii,
                           PozycjePlanu.LiczbaPowtorzen, PozycjePlanu.CzasMinuty
                    from PozycjePlanu
                    join Cwiczenia c on c.IdCwiczenia = PozycjePlanu.IdCwiczenia";
            }
        }

        protected override string Zapytanie_Dodaj
        {
            get
            {
                return @"
                    insert into PozycjePlanu (IdPlanu, IdCwiczenia, DzienTygodnia, Kolejnosc, LiczbaSerii, LiczbaPowtorzen, CzasMinuty)
                    output inserted.IdPozycji
                    values (@IdPlanu, @IdCwiczenia, @DzienTygodnia, @Kolejnosc, @LiczbaSerii, @LiczbaPowtorzen, @CzasMinuty);";
            }
        }

        protected override string Zapytanie_Zaktualizuj
        {
            get
            {
                return @"
                    update PozycjePlanu
                    set IdCwiczenia = @IdCwiczenia, DzienTygodnia = @DzienTygodnia, Kolejnosc = @Kolejnosc,
                        LiczbaSerii = @LiczbaSerii, LiczbaPowtorzen = @LiczbaPowtorzen, CzasMinuty = @CzasMinuty
                    where IdPozycji = @Id and IdPlanu = @IdPlanu;";
            }
        }

        protected override string Sortowanie
        {
            get
            {
                return "PozycjePlanu.DzienTygodnia, PozycjePlanu.Kolejnosc";
            }
        }

        protected override Pozycja_Planu Mapuj(SqlDataReader czytnik)
        {
            Pozycja_Planu Temp_Pozycja = new Pozycja_Planu(
                czytnik.GetInt32(czytnik.GetOrdinal("IdPlanu")),
                czytnik.GetInt32(czytnik.GetOrdinal("IdCwiczenia")),
                czytnik.GetByte(czytnik.GetOrdinal("DzienTygodnia")),
                czytnik.GetByte(czytnik.GetOrdinal("Kolejnosc")),
                Wartosc_Lub_Null<byte>(czytnik, "LiczbaSerii"),
                Wartosc_Lub_Null<short>(czytnik, "LiczbaPowtorzen"),
                Wartosc_Lub_Null<short>(czytnik, "CzasMinuty"),
                czytnik.GetInt32(czytnik.GetOrdinal("IdPozycji")));

            Temp_Pozycja.Nazwa_Cwiczenia = czytnik.GetString(czytnik.GetOrdinal("NazwaCwiczenia"));
            return Temp_Pozycja;
        }

        protected override void Dodaj_Parametry(SqlCommand polecenie, Pozycja_Planu obiekt)
        {
            Dodaj_Parametr(polecenie, "@IdPlanu", obiekt.Id_Planu);
            Dodaj_Parametr(polecenie, "@IdCwiczenia", obiekt.Id_Cwiczenia);
            Dodaj_Parametr(polecenie, "@DzienTygodnia", obiekt.Dzien_Tygodnia);
            Dodaj_Parametr(polecenie, "@Kolejnosc", obiekt.Kolejnosc);
            Dodaj_Parametr(polecenie, "@LiczbaSerii", obiekt.Liczba_Serii);
            Dodaj_Parametr(polecenie, "@LiczbaPowtorzen", obiekt.Liczba_Powtorzen);
            Dodaj_Parametr(polecenie, "@CzasMinuty", obiekt.Czas_Minuty);
        }

        // Metody
        public List<Pozycja_Planu> Pobierz_Dla_Planu(int id_planu)
        {
            return Pobierz_Gdzie("PozycjePlanu.IdPlanu = @IdPlanu", Polecenie =>
            {
                Polecenie.Parameters.AddWithValue("@IdPlanu", id_planu);
            });
        }
    }
}
