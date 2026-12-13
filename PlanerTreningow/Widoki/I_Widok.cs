namespace PlanerTreningow.Widoki
{
    // Każda zakładka okna głównego umie odświeżyć swoje dane
    public interface I_Widok
    {
        string Tytul { get; }
        void Odswiez();
    }
}
