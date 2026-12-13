using PlanerTreningow.Modele;

namespace PlanerTreningow.Dane
{
    // Wspólny zestaw operacji CRUD dla wszystkich tabel
    public interface I_Repozytorium<T> where T : Encja
    {
        List<T> Pobierz_Wszystkie();
        T? Pobierz_Po_Id(int id);
        void Dodaj(T obiekt);
        void Zaktualizuj(T obiekt);
        void Usun(int id);
    }
}
