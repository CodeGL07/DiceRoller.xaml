

using MauiApp1.Models;
using static System.Net.Mime.MediaTypeNames;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }





        private void SorteioButton_Clicked(object sender, EventArgs e)
        {
          /*  try
            {
                int lados = Convert.ToInt16(LadosEntry.Text);
                Dado dado = new Dado(lados);
                ResultadoLabel.Text = Convert.ToString(dado.SorteiaNumero());
                DadoImage.Source = $"dado{dado.NumeroSorteado}.png";
            }
            catch (Exception ex)
            {

            }*/
        }

        private void LadosEntry_TextChanged(object sender, TextChangedEventArgs e)
        {
           /* if (string.IsNullOrEmpty(e.NewTextValue)) return;

            if (!e.NewTextValue.All(char.IsDigit))
            {
                ((Entry)sender).Text = new string (e.NewTextValue.Where(char.IsDigit).ToArray());
            }
           */
        }
    }
}
