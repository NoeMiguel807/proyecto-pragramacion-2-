namespace VentasBlender.Modelos
{
    public class Producto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public string ImagenPath { get; set; } = string.Empty;
    }
}
