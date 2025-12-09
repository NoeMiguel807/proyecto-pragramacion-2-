using System.Windows;
using VentasBlender.Servicios;

namespace VentasBlender.Vistas
{
    public partial class IniciarSesion : Window
    {
        public IniciarSesion() { InitializeComponent(); }

        private void BtnEntrar_Click(object sender, RoutedEventArgs e)
        {
            var email = TxtEmail.Text.Trim();
            var pass = TxtPass.Password;
            if (ServicioAuth.Login(email, pass))
            {
                MessageBox.Show("Inicio de sesión exitoso.");
                this.Close();
                new Catalogo().Show();
            }
            else MessageBox.Show("Credenciales inválidas.");
        }
    }
}
