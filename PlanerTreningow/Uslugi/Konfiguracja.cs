using System.IO;
using System.Text.Json;

namespace PlanerTreningow.Uslugi
{
    // Odczyt ustawień z pliku appsettings.json, plik nie trafia do repozytorium
    public static class Konfiguracja
    {
        private const string Nazwa_Pliku = "appsettings.json";
        private static string? _Connection_String;

        public static string Connection_String
        {
            get
            {
                if (_Connection_String == null)
                {
                    _Connection_String = Wczytaj_Connection_String();
                }

                return _Connection_String;
            }
        }

        private static string Wczytaj_Connection_String()
        {
            string Sciezka_Pliku = Path.Combine(AppContext.BaseDirectory, Nazwa_Pliku);

            if (!File.Exists(Sciezka_Pliku))
            {
                throw new FileNotFoundException($"Brak pliku {Nazwa_Pliku}. Skopiuj appsettings.przyklad.json jako {Nazwa_Pliku} i uzupełnij dane połączenia.");
            }

            using (FileStream Strumien = File.OpenRead(Sciezka_Pliku))
            {
                using (JsonDocument Dokument = JsonDocument.Parse(Strumien))
                {
                    if (Dokument.RootElement.TryGetProperty("Connection_String", out JsonElement Wartosc) && Wartosc.GetString() is string Tekst && Tekst.Length > 0)
                    {
                        return Tekst;
                    }
                }
            }

            throw new InvalidDataException($"Plik {Nazwa_Pliku} nie zawiera ustawienia Connection_String.");
        }
    }
}
