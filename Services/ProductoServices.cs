using webapii.Models;
namespace webapii.Services;

public class ProductoService
{
    private static List<Producto> _productos = new List<Producto>
    {
        new Producto{ Id = 1, Nombre = "Laptop", Cantidad = 10, Estado = "disponible"},
        new Producto{ Id = 2, Nombre = "Mause", Cantidad = 0, Estado = "agotado"},
        new Producto{ Id = 3, Nombre = "Teclado", Cantidad = 5, Estado = "disponible"}
    };
    //para obtener todos los datos 
    public List<Producto> ObtenerTodos() =>  _productos;
}