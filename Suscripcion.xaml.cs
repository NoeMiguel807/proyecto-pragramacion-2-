using System.Windows;
using VentasBlender.Servicios;

namespace VentasBlender.Vistas
{
    public partial class Suscripcion : Window
    {
        public Suscripcion() { InitializeComponent(); }

        private void BtnSuscribir_Click(object s, RoutedEventArgs e)
        {
            var email = TxtEmail.Text?.Trim();
            if (string.IsNullOrWhiteSpace(email)) { MessageBox.Show("Email inválido"); return; }
            ServicioSuscripciones.Suscribir(email);
            MessageBox.Show("Gracias por suscribirte."); this.Close();
        }
    }
}
