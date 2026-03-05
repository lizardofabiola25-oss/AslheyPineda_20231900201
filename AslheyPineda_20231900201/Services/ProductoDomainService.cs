using AslheyPineda_20231900201.Models;


namespace AslheyPineda_20231900201.Services
{
    public class ProductoDomainService
    {
        public bool EsValido(Producto producto)
        {
            if (string.IsNullOrEmpty(producto.Nombre))
                return false;
            if (producto.Precio <= 0)
                return false;
            return true;
        }
    }
}