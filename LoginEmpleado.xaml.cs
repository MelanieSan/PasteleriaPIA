using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace PasteleriaPIA
{
    public sealed partial class LoginEmpleado : Page
    {
        public LoginEmpleado()
        {
            this.InitializeComponent();
        }

        private async void BtnEmpleadoLogin_Click(object sender, RoutedEventArgs e)
        {
            string user = EmpleadoUser.Text;
            string pass = EmpleadoPass.Password;

            var dialog = new ContentDialog
            {
                XamlRoot = this.Content.XamlRoot,
                Title = (user == "Empleado" && pass == "1234") ? "Acceso correcto" : "Error",
                Content = (user == "Empleado" && pass == "1234") ? "Bienvenido empleado" : "Credenciales incorrectas",
                CloseButtonText = "OK"
            };

            await dialog.ShowAsync();
        }
    }
}
