using System.ComponentModel.Design;
using Windows.ApplicationModel.Calls.Provider;

namespace CorreçãoAV
{
    public partial class MainPage : ContentPage
    {
        

        public MainPage()
        {
            InitializeComponent();
        }

        private void TemperaturaInicialSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            TemperaturaInicialEntry.Text = e.NewValue.ToString("F");
        }

        private void ConverteCelciusButtton_Clicked(object sender, EventArgs e)
        {
            //double resultado = (TemperaturaInicialEntry - 32) * 5 / 9;
            //Printf("resultado: %.2f", resultado);
            double temperaturainicial = Convert.ToDouble(TemperaturaInicialEntry.Text);
            double resultado = (temperaturainicial - 32) * 5 / 9;
            TemperaturaConvertidaLabel.Text = resultado.ToString("F");
            //Se for quente 
            if(resultado > 26)
            {
                ClimaImage.Source = "calor.png";
            }else if(resultado > 10)
            {
                ClimaImage.Source = "ameno.png";
            }
            else
            {
                ClimaImage.Source = "frio.png";
            }
        }

        private void ConverteFahrenheitButton_Clicked(object sender, EventArgs e)
        {
            double temperaturainicial = Convert.ToDouble(TemperaturaInicialEntry.Text);
            double resultado = (temperaturainicial * 9 / 5) + 32;
            TemperaturaConvertidaLabel.Text = resultado.ToString("F");
            if (resultado > 78)
            {

            }
        }
    }
}
