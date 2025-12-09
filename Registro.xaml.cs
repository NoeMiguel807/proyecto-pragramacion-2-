using System.Windows;
using VentasBlender.Servicios;

namespace VentasBlender.Vistas
{
    public partial class Registro : Window
    {
        public Registro() { InitializeComponent(); }

        private void BtnCrearCuenta_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNombre.Text) ||
                string.IsNullOrWhiteSpace(TxtEmail.Text) ||
                string.IsNullOrWhiteSpace(TxtPassword.Password))
            {
                MessageBox.Show("Por favor completa todos los campos.");
                return;
            }

            if (ServicioAuth.Registrar(TxtNombre.Text.Trim(), TxtEmail.Text.Trim(), TxtPassword.Password))
            {
                MessageBox.Show("Cuenta creada exitosamente.");
                this.Close();
                new Catalogo().Show();
            }
            else MessageBox.Show("El correo ya está registrado.");
        }

        private void BtnIniciarSesion_Click(object sender, RoutedEventArgs e) => new IniciarSesion().ShowDialog();
    }
}
