using System.Collections.ObjectModel;
using System.Linq;
using VentasBlender.Modelos;

namespace VentasBlender.Servicios
{
    public class ServicioCarrito
    {
        private static ServicioCarrito? _inst;
        public static ServicioCarrito Instancia => _inst ??= new ServicioCarrito();

        public ObservableCollection<ItemCarrito> Items { get; } = new ObservableCollection<ItemCarrito>();

        public void Agregar(Producto p)
        {
            var e = Items.FirstOrDefault(i => i.Producto.Id == p.Id);
            if (e != null) e.Cantidad++;
            else Items.Add(new ItemCarrito { Producto = p, Cantidad = 1 });
        }

        public void Limpiar() => Items.Clear();
        public decimal Total => Items.Sum(i => i.Total);
    }
}
