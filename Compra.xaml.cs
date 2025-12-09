using System.Text;
using System.Windows;
using VentasBlender.Servicios;
using VentasBlender.Utilidades;

namespace VentasBlender.Vistas
{
    public partial class Compra : Window
    {
        public Compra() { InitializeComponent(); Lst.ItemsSource = ServicioCarrito.Instancia.Items; }

        private void BtnEnviarWhats_Click(object sender, RoutedEventArgs e)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Quiero comprar estos productos:");
            foreach(var it in ServicioCarrito.Instancia.Items) sb.AppendLine($"- {it.Producto.Titulo} x{it.Cantidad} = {it.Total:C}");
            sb.AppendLine($"Total: {ServicioCarrito.Instancia.Total:C}");
            AyudaWhatsApp.AbrirChat(sb.ToString());
            this.Close();
        }

        private void BtnCerrar_Click(object s, RoutedEventArgs e) => this.Close();
    }
}
