using System.Windows;
using TurboGarazs.Models;

namespace TurboGarazs
{
    public partial class AdatlapWindow : Window
    {
        private readonly Jarmu jarmu;

        public AdatlapWindow(Jarmu jarmu)
        {
            InitializeComponent();
            this.jarmu = jarmu;

            // TODO (4. feladat): írd ki a jarmu adatait az

            NevText.Text = jarmu.Nev;
            TipusText.Text = jarmu.Tipus;
            SebessegText.Text = jarmu.Sebesseg + " km/h";
            AllapotText.Text = jarmu.Allapot + " / 100";
            PontText.Text = jarmu.Pont + " pont";
            // általad létrehozott TextBlock vezérlőkbe!
        }

        private void Bezar_Click(object sender, RoutedEventArgs e)
        {
            // TODO (4. feladat): zárd be ezt az ablakot!
            Close();
        }
    }
}
