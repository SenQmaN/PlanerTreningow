using System.Security.Cryptography;

namespace PlanerTreningow.Uslugi
{
    // Hasła są zapisywane jako skrót PBKDF2 z solą w formacie iteracje.sól.skrót
    public static class Haszowanie_Hasel
    {
        private const int Liczba_Iteracji = 100000;
        private const int Dlugosc_Soli = 16;
        private const int Dlugosc_Skrotu = 32;

        public static string Utworz_Skrot(string haslo)
        {
            byte[] Sol = RandomNumberGenerator.GetBytes(Dlugosc_Soli);
            byte[] Skrot = Rfc2898DeriveBytes.Pbkdf2(haslo, Sol, Liczba_Iteracji, HashAlgorithmName.SHA256, Dlugosc_Skrotu);

            return $"{Liczba_Iteracji}.{Convert.ToBase64String(Sol)}.{Convert.ToBase64String(Skrot)}";
        }

        public static bool Sprawdz_Haslo(string haslo, string zapisany_skrot)
        {
            string[] Czesci = zapisany_skrot.Split('.');

            if (Czesci.Length != 3 || !int.TryParse(Czesci[0], out int Iteracje))
            {
                return false;
            }

            try
            {
                byte[] Sol = Convert.FromBase64String(Czesci[1]);
                byte[] Oczekiwany_Skrot = Convert.FromBase64String(Czesci[2]);
                byte[] Obliczony_Skrot = Rfc2898DeriveBytes.Pbkdf2(haslo, Sol, Iteracje, HashAlgorithmName.SHA256, Oczekiwany_Skrot.Length);

                // Porównanie w stałym czasie
                return CryptographicOperations.FixedTimeEquals(Obliczony_Skrot, Oczekiwany_Skrot);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public static void Sprawdz_Sile_Hasla(string haslo)
        {
            if (haslo.Length < 8)
            {
                throw new ArgumentException("Hasło musi mieć co najmniej 8 znaków!");
            }

            if (!haslo.Any(char.IsDigit) || !haslo.Any(char.IsLetter))
            {
                throw new ArgumentException("Hasło musi zawierać litery i cyfry!");
            }
        }
    }
}
