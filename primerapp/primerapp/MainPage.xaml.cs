using System;
using Xamarin.Forms;

namespace primerapp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void Entrar_Clicked(object sender, EventArgs e)
        {
            string usuario = UsuarioEntry.Text?.Trim();
            string password = PasswordEntry.Text?.Trim();

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(password))
            {
                MensajeLabel.Text = "⚠️ Ingresa usuario y contraseña.";
                return;
            }

            if (usuario == "cris" && password == "1234")
            {
                MensajeLabel.TextColor = Color.Green;
                MensajeLabel.Text = "✅ Bienvenido " + usuario + "!";
                await System.Threading.Tasks.Task.Delay(800);

                // ✅ Abrimos la página de edad
                await Navigation.PushAsync(new EdadPage());
            }
            else
            {
                MensajeLabel.TextColor = Color.Red;
                MensajeLabel.Text = "❌ Usuario o contraseña incorrectos.";
            }
        }
    }
}