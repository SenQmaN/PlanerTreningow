using System.Globalization;
using System.Windows;

namespace PlanerTreningow
{
    public partial class App : Application
    {
        // Zdarzenia
        protected override void OnStartup(StartupEventArgs Argumenty)
        {
            // Polski format liczb i dat w kodzie, w oknach ustawia go atrybut Language
            CultureInfo Kultura = new CultureInfo("pl-PL");
            CultureInfo.DefaultThreadCurrentCulture = Kultura;
            CultureInfo.DefaultThreadCurrentUICulture = Kultura;

            base.OnStartup(Argumenty);
        }
    }
}
