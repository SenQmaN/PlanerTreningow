using Microsoft.Data.SqlClient;
using PlanerTreningow.Modele;
using PlanerTreningow.Uslugi;

namespace PlanerTreningow.Dane
{
    // Klasa abstrakcyjna z gotową obsługą CRUD, klasy pochodne podają tylko zapytania i mapowanie
    public abstract class Repozytorium_Bazowe<T> : I_Repozytorium<T> where T : Encja
    {
        // Kody błędów SQL Server
        private const int Blad_Klucza_Obcego = 547;
        private const int Blad_Unikalnosci = 2627;
        private const int Blad_Unikalnego_Indeksu = 2601;

        // Właściwości abstrakcyjne
        protected abstract string Nazwa_Tabeli { get; }
        protected abstract string Nazwa_Klucza { get; }

        // Zapytanie SELECT bez WHERE i ORDER BY
        protected abstract string Zapytanie_Pobierz { get; }

        // Zapytanie INSERT zwracające nowy klucz przez OUTPUT
        protected abstract string Zapytanie_Dodaj { get; }

        // Zapytanie UPDATE z warunkiem na parametr @Id
        protected abstract string Zapytanie_Zaktualizuj { get; }

        protected virtual string Sortowanie
        {
            get
            {
                return "";
            }
        }

        // Metody abstrakcyjne
        protected abstract T Mapuj(SqlDataReader czytnik);
        protected abstract void Dodaj_Parametry(SqlCommand polecenie, T obiekt);

        // Operacje CRUD
        public List<T> Pobierz_Wszystkie()
        {
            return Pobierz_Gdzie("", null);
        }

        public T? Pobierz_Po_Id(int id)
        {
            List<T> Wynik = Pobierz_Gdzie($"{Nazwa_Tabeli}.{Nazwa_Klucza} = @Id", Polecenie =>
            {
                Polecenie.Parameters.AddWithValue("@Id", id);
            });

            return Wynik.FirstOrDefault();
        }

        public void Dodaj(T obiekt)
        {
            Wykonaj_Zapis(() =>
            {
                using (SqlConnection Polaczenie = Otworz_Polaczenie())
                {
                    using (SqlTransaction Transakcja = Polaczenie.BeginTransaction())
                    {
                        using (SqlCommand Polecenie = new SqlCommand(Zapytanie_Dodaj, Polaczenie, Transakcja))
                        {
                            Dodaj_Parametry(Polecenie, obiekt);
                            obiekt.Id = Convert.ToInt32(Polecenie.ExecuteScalar());
                        }

                        Po_Zapisie(obiekt, Polaczenie, Transakcja);
                        Transakcja.Commit();
                    }
                }
            });
        }

        public void Zaktualizuj(T obiekt)
        {
            if (obiekt.Czy_Nowy)
            {
                throw new InvalidOperationException("Nie można zaktualizować obiektu, który nie został zapisany!");
            }

            Wykonaj_Zapis(() =>
            {
                using (SqlConnection Polaczenie = Otworz_Polaczenie())
                {
                    using (SqlTransaction Transakcja = Polaczenie.BeginTransaction())
                    {
                        using (SqlCommand Polecenie = new SqlCommand(Zapytanie_Zaktualizuj, Polaczenie, Transakcja))
                        {
                            Dodaj_Parametry(Polecenie, obiekt);
                            Polecenie.Parameters.AddWithValue("@Id", obiekt.Id);
                            Polecenie.ExecuteNonQuery();
                        }

                        Po_Zapisie(obiekt, Polaczenie, Transakcja);
                        Transakcja.Commit();
                    }
                }
            });
        }

        public void Usun(int id)
        {
            Wykonaj_Zapis(() =>
            {
                using (SqlConnection Polaczenie = Otworz_Polaczenie())
                {
                    using (SqlCommand Polecenie = new SqlCommand($"delete from {Nazwa_Tabeli} where {Nazwa_Klucza} = @Id;", Polaczenie))
                    {
                        Polecenie.Parameters.AddWithValue("@Id", id);
                        Polecenie.ExecuteNonQuery();
                    }
                }
            });
        }

        // Metody dla klas pochodnych
        // Dodatkowe zapisy w tej samej transakcji, np. tabela łącząca
        protected virtual void Po_Zapisie(T obiekt, SqlConnection polaczenie, SqlTransaction transakcja)
        {
        }

        protected List<T> Pobierz_Gdzie(string warunek, Action<SqlCommand>? ustaw_parametry)
        {
            List<T> Wynik = new List<T>();
            string Zapytanie = Zapytanie_Pobierz;

            if (warunek.Length > 0)
            {
                Zapytanie += " where " + warunek;
            }

            if (Sortowanie.Length > 0)
            {
                Zapytanie += " order by " + Sortowanie;
            }

            using (SqlConnection Polaczenie = Otworz_Polaczenie())
            {
                using (SqlCommand Polecenie = new SqlCommand(Zapytanie, Polaczenie))
                {
                    ustaw_parametry?.Invoke(Polecenie);

                    using (SqlDataReader Czytnik = Polecenie.ExecuteReader())
                    {
                        while (Czytnik.Read())
                        {
                            Wynik.Add(Mapuj(Czytnik));
                        }
                    }
                }
            }

            return Wynik;
        }

        protected static SqlConnection Otworz_Polaczenie()
        {
            SqlConnection Polaczenie = new SqlConnection(Konfiguracja.Connection_String);
            Polaczenie.Open();
            return Polaczenie;
        }

        // Parametr z obsługą wartości NULL
        protected static void Dodaj_Parametr(SqlCommand polecenie, string nazwa, object? wartosc)
        {
            polecenie.Parameters.AddWithValue(nazwa, wartosc ?? DBNull.Value);
        }

        // Odczyt kolumn, które mogą mieć wartość NULL
        protected static string? Tekst_Lub_Null(SqlDataReader czytnik, string kolumna)
        {
            int Indeks = czytnik.GetOrdinal(kolumna);

            if (czytnik.IsDBNull(Indeks))
            {
                return null;
            }

            return czytnik.GetString(Indeks);
        }

        protected static TWartosc? Wartosc_Lub_Null<TWartosc>(SqlDataReader czytnik, string kolumna) where TWartosc : struct
        {
            int Indeks = czytnik.GetOrdinal(kolumna);

            if (czytnik.IsDBNull(Indeks))
            {
                return null;
            }

            return czytnik.GetFieldValue<TWartosc>(Indeks);
        }

        // Zamiana błędów SQL Server na zrozumiałe komunikaty
        private static void Wykonaj_Zapis(Action operacja)
        {
            try
            {
                operacja();
            }
            catch (SqlException Blad) when (Blad.Number == Blad_Klucza_Obcego && Blad.Message.Contains("DELETE"))
            {
                throw new InvalidOperationException("Nie można usunąć tego rekordu, ponieważ korzystają z niego inne dane.", Blad);
            }
            catch (SqlException Blad) when (Blad.Number == Blad_Unikalnosci || Blad.Number == Blad_Unikalnego_Indeksu)
            {
                throw new InvalidOperationException("Rekord o takich danych już istnieje.", Blad);
            }
            catch (SqlException Blad) when (Blad.Number == Blad_Klucza_Obcego)
            {
                throw new InvalidOperationException("Wskazany powiązany rekord nie istnieje.", Blad);
            }
        }
    }
}
