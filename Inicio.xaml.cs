using System.Windows;
using VentasBlender.Utilidades;

namespace VentasBlender.Vistas
{
    public partial class Inicio : Window
    {
        public Inicio() { InitializeComponent(); }

        private void BtnIniciarSesion_Click(object sender, RoutedEventArgs e) => new IniciarSesion().ShowDialog();
        private void BtnRegistro_Click(object sender, RoutedEventArgs e) => new Registro().ShowDialog();
        private void BtnInvitado_Click(object sender, RoutedEventArgs e) { new Catalogo().Show(); this.Close(); }
        private void BtnCatalogo_Click(object sender, RoutedEventArgs e) { new Catalogo().Show(); this.Close(); }
        private void BtnWhats_Click(object sender, RoutedEventArgs e) => AyudaWhatsApp.AbrirChat("Hola, deseo información sobre los diseños Blender.");
    }
}
