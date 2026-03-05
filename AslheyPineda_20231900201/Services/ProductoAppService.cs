using AslheyPineda_20231900201.Models;
using AslheyPineda_20231900201.Services;

namespace AslheyPineda_20231900201.Services
{
    public class ProductoAppService
    {
        private List<Producto> _productos;
        private ProductoDomainService _domainService;

        public ProductoAppService(ProductoDomainService domainService)
        {
            _domainService = domainService;

            _productos = new List<Producto>
            {
                new Producto { Id = 1, Nombre = "Laptop",    Precio = 15000 },
                new Producto { Id = 2, Nombre = "Mouse",     Precio = 350 },
                new Producto { Id = 3, Nombre = "Teclado",   Precio = 500 },
                new Producto { Id = 4, Nombre = "Monitor",   Precio = 8000 },
                new Producto { Id = 5, Nombre = "Audífonos", Precio = 1200 }
            };
        }

        public List<Producto> ObtenerTodos() => _productos;

        public Producto ObtenerPorId(int id) =>
            _productos.FirstOrDefault(p => p.Id == id);

        public string Agregar(Producto producto)
        {
            if (!_domainService.EsValido(producto))
                return "Producto no válido";

            producto.Id = _productos.Count + 1;
            _productos.Add(producto);
            return "Producto agregado";
        }

        public string Actualizar(int id, Producto nuevo)
        {
            var existente = ObtenerPorId(id);
            if (existente == null) return "No encontrado";
            if (!_domainService.EsValido(nuevo)) return "Datos no válidos";

            existente.Nombre = nuevo.Nombre;
            existente.Precio = nuevo.Precio;
            return "Actualizado correctamente";
        }

        public string Eliminar(int id)
        {
            var producto = ObtenerPorId(id);
            if (producto == null) return "No encontrado";
            _productos.Remove(producto);
            return "Eliminado correctamente";
        }
    }
}