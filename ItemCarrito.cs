namespace VentasBlender.Modelos
{
    public class ItemCarrito
    {
        public Producto Producto { get; set; } = null!;
        public int Cantidad { get; set; } = 1;
        public decimal Total => Producto.Precio * Cantidad;
    }
}
