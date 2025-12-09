using System.Windows;
using VentasBlender.Servicios;

namespace VentasBlender.Vistas
{
    public partial class CarritoVentana : Window
    {
        private static CarritoVentana? _inst;
        public static void MostrarSingleton()
        {
            if (_inst == null) { _inst = new CarritoVentana(); _inst.Show(); }
            else if (!_inst.IsVisible) _inst.Show();
        }

        public CarritoVentana()
        {
            InitializeComponent();
            Lst.ItemsSource = ServicioCarrito.Instancia.Items;
            ServicioCarrito.Instancia.Items.CollectionChanged += (s,e)=> ActualizarTotal();
            ActualizarTotal();
            this.Closing += (s,e)=> { e.Cancel = true; this.Hide(); };
        }

        void ActualizarTotal() => TxtTotal.Text = $"Total: {ServicioCarrito.Instancia.Total:C}";

        private void BtnVaciar_Click(object s, RoutedEventArgs e) => ServicioCarrito.Instancia.Limpiar();
        private void BtnComprar_Click(object s, RoutedEventArgs e) { new Compra().ShowDialog(); }
    }
}
