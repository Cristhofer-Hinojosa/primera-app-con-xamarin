using System;
using Xamarin.Forms;

namespace primerapp
{
    public partial class EdadPage : ContentPage
    {
        public EdadPage()
        {
            InitializeComponent();
        }

        private void VerificarEdad_Clicked(object sender, EventArgs e)
        {
            bool convertido = int.TryParse(EdadEntry.Text, out int edad);

            if (!convertido || edad < 8)
            {
                ResultadoLabel.Text = "⚠️ Escribe una edad válida.";
                return;
            }

            // Condicional if/else
            if (edad < 13)
                ResultadoLabel.Text = $"🍼 Con {edad} años: No estás jodido, solo preocupate por tus tareas.";
            else if (edad < 18)
                ResultadoLabel.Text = $"🤦‍♂️ Con {edad} años: Estás medio jodido, la adolescencia te va a dar duro.";
            else if (edad < 30)
                ResultadoLabel.Text = $"💸 Con {edad} años: Bienvenido al mundo real, ya estás oficialmente jodido y sin un peso para caerte muerto.";
            else if (edad < 50)
                ResultadoLabel.Text = $"😓 Con {edad} años: Bastante jodido, pero aún sobrevives con café y ya por lo menos tienes dinero.";
            else if (edad < 70)
                ResultadoLabel.Text = $"🧓 Con {edad} años: Muy jodido, pero con sabiduría y talves con mas dinero.";
            else
                ResultadoLabel.Text = $"⚰️ Con {edad} años: Nivel jodido extremo, disfruta cada día extra.";
        }
    }
}