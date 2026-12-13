using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace PlanerTreningow.Uslugi
{
    // Odczyt i sprawdzanie wartości wpisanych w formularzach
    public static class Pomocnik_Formularza
    {
        public static int? Liczba_Calkowita(TextBox pole, string nazwa_pola, bool wymagane)
        {
            string Temp_Tekst = pole.Text.Trim();

            if (Temp_Tekst.Length == 0)
            {
                if (wymagane)
                {
                    throw new ArgumentException($"Pole \"{nazwa_pola}\" jest wymagane!");
                }

                return null;
            }

            if (!int.TryParse(Temp_Tekst, NumberStyles.Integer, CultureInfo.CurrentCulture, out int Wynik))
            {
                throw new ArgumentException($"Pole \"{nazwa_pola}\" musi zawierać liczbę całkowitą!");
            }

            return Wynik;
        }

        public static decimal? Liczba_Dziesietna(TextBox pole, string nazwa_pola, bool wymagane)
        {
            // Akceptujemy zarówno przecinek, jak i kropkę
            string Temp_Tekst = pole.Text.Trim().Replace('.', ',');

            if (Temp_Tekst.Length == 0)
            {
                if (wymagane)
                {
                    throw new ArgumentException($"Pole \"{nazwa_pola}\" jest wymagane!");
                }

                return null;
            }

            if (!decimal.TryParse(Temp_Tekst, NumberStyles.Number, new CultureInfo("pl-PL"), out decimal Wynik))
            {
                throw new ArgumentException($"Pole \"{nazwa_pola}\" musi zawierać liczbę!");
            }

            return Wynik;
        }

        // Zamiana na mniejszy typ liczbowy z kontrolą zakresu
        public static byte? Na_Byte(int? wartosc, string nazwa_pola)
        {
            if (wartosc == null)
            {
                return null;
            }

            if (wartosc < byte.MinValue || wartosc > byte.MaxValue)
            {
                throw new ArgumentOutOfRangeException(nazwa_pola, $"Wartość pola \"{nazwa_pola}\" jest poza dozwolonym zakresem!");
            }

            return (byte)wartosc.Value;
        }

        public static short? Na_Short(int? wartosc, string nazwa_pola)
        {
            if (wartosc == null)
            {
                return null;
            }

            if (wartosc < short.MinValue || wartosc > short.MaxValue)
            {
                throw new ArgumentOutOfRangeException(nazwa_pola, $"Wartość pola \"{nazwa_pola}\" jest poza dozwolonym zakresem!");
            }

            return (short)wartosc.Value;
        }

        public static string Tekst_Liczby(decimal? wartosc)
        {
            if (wartosc == null)
            {
                return "";
            }

            return wartosc.Value.ToString("0.##", new CultureInfo("pl-PL"));
        }

        // Komunikaty
        public static void Pokaz_Blad(Exception blad)
        {
            string Komunikat = blad.Message;

            // Komunikat ArgumentException zawiera dopisek z nazwą parametru
            if (blad is ArgumentException Blad_Argumentu && Blad_Argumentu.ParamName != null)
            {
                Komunikat = Komunikat.Replace($" (Parameter '{Blad_Argumentu.ParamName}')", "");
            }

            MessageBox.Show(Komunikat, "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public static void Pokaz_Informacje(string tresc)
        {
            MessageBox.Show(tresc, "Informacja", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public static bool Potwierdz_Usuniecie(string co_usunac)
        {
            MessageBoxResult Odpowiedz = MessageBox.Show($"Czy na pewno usunąć: {co_usunac}?", "Potwierdzenie", MessageBoxButton.YesNo, MessageBoxImage.Question);
            return Odpowiedz == MessageBoxResult.Yes;
        }
    }
}
