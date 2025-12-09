using System;
using System.Windows;
using System.Windows.Media.Imaging;
using VentasBlender.Modelos;
using VentasBlender.Servicios;
using VentasBlender.Utilidades;

namespace VentasBlender.Vistas
{
    public partial class DetalleProducto : Window
    {
        private Producto producto;
        public DetalleProducto(Producto p)
        {
            InitializeComponent();
            producto = p;
            TxtTitulo.Text = p.Titulo;
            TxtPrecio.Text = $"Precio: {p.Precio:C}";
            TxtDesc.Text = p.Descripcion;
            try { Img.Source = new BitmapImage(new Uri(p.ImagenPath, UriKind.RelativeOrAbsolute)); } catch { }
        }

        private void BtnAgregar_Click(object s, RoutedEventArgs e) { ServicioCarrito.Instancia.Agregar(producto); MessageBox.Show("Añadido al carrito."); }
        private void BtnComprarWhats_Click(object s, RoutedEventArgs e) { AyudaWhatsApp.AbrirChat($"Quiero comprar {producto.Titulo} - {producto.Precio:C}"); }
    }
}
