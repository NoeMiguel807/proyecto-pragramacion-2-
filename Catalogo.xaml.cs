using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using VentasBlender.Modelos;
using VentasBlender.Servicios;

namespace VentasBlender.Vistas
{
    public partial class Catalogo : Window
    {
        private List<Producto> productos = new List<Producto>();

        public Catalogo()
        {
            InitializeComponent();
            CargarProductos();
            ItemsPanel.ItemsSource = productos;
            CarritoVentana.MostrarSingleton();
        }

        void CargarProductos()
        {
            for (int i = 1; i <= 10; i++)
            {
                productos.Add(new Producto
                {
                    Id = i,
                    Titulo = $"Producto {i}",
                    Precio = 15m + i * 5,
                    Descripcion = "Diseño 3D listo para usar.",
                    ImagenPath = $"Imagenes/imagen{i}.png"
                });
            }
        }

        private void BtnAgregar_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && int.TryParse(b.Tag?.ToString(), out int id))
            {
                var p = productos.FirstOrDefault(x => x.Id == id);
                if (p != null)
                {
                    ServicioCarrito.Instancia.Agregar(p);
                    MessageBox.Show("Producto añadido al carrito.");
                }
            }
        }

        private void BtnDetalle_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && int.TryParse(b.Tag?.ToString(), out int id))
            {
                var p = productos.FirstOrDefault(x => x.Id == id);
                if (p != null) new DetalleProducto(p).ShowDialog();
            }
        }

        private void BtnAbrirCarrito_Click(object s, RoutedEventArgs e) => CarritoVentana.MostrarSingleton();
        private void BtnSuscribirse_Click(object s, RoutedEventArgs e) => new Suscripcion().ShowDialog();
        private void BtnIniciarSesion_Click(object s, RoutedEventArgs e) => new IniciarSesion().ShowDialog();
        private void BtnRegistro_Click(object s, RoutedEventArgs e) => new Registro().ShowDialog();
    }
}
