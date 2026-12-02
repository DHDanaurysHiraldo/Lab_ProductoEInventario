using System.Text;
namespace ActividadLab_ProductoeInventario.Modelos;
public class Producto
{
    public string Codigo { get; }
    public string Nombre { get; }
    public decimal Precio { get; private set; }
    public int Cantidad { get; private set; } 

    public Producto(string codigo, string nombre, decimal precio, int cantidad)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ArgumentException("Operación Inválida: el código es obligatorio.", nameof(codigo));
        Codigo = codigo;

        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("Operación Inválida: el nombre es obligatorio.", nameof(nombre));
        Nombre = nombre;

        if (precio < 0)
            throw new ArgumentOutOfRangeException(nameof(precio), "Operación Inválida: el precio no puede ser negativo.");
        Precio = precio;

        if (cantidad < 0)
            throw new ArgumentOutOfRangeException(nameof(cantidad), "Operación Inválida: la cantidad no puede ser negativa.");
        Cantidad = cantidad;
    }
    public void ActualizarPrecio(decimal nuevoPrecio)
    {
        if (nuevoPrecio < 0) throw new ArgumentOutOfRangeException(nameof(nuevoPrecio), "Operación Inválida: el nuevo precio no puede ser negativo.");
        Precio = nuevoPrecio;
    }
    public void AgregarExistencia(int cantidad)
    {
        if (cantidad <= 0) throw new ArgumentOutOfRangeException(nameof(cantidad), "Operación Inválida: la cantidad debe ser mayor a cero.");
        Cantidad += cantidad;
    }
    public decimal CalcularValorTotal()
    {
        return Precio * Cantidad;
    }
    public string MostrarInformacion()
    {
        var builder = new StringBuilder();
        builder.AppendLine("----- Producto -----");
        builder.AppendLine($"Código   : {Codigo}");
        builder.AppendLine($"Nombre   : {Nombre}");
        builder.AppendLine($"Precio   : RD${Precio:N2}");
        builder.AppendLine($"Cantidad : {Cantidad}");
        return builder.ToString(); 
    }
}
