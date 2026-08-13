namespace poo_herencia.Models;

public class Empleado
{
    public Guid Id { get; }
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string NumeroDeIdentificacion { get; set; }
    public byte Edad { get; set; }
    public string Posicion { get; set; }
    public double Salario { get; set; }

    public virtual void CalcularBonificacion()
    {
        Console.WriteLine("Hagamos la operacion de bonificación");
    }

    public virtual void MostrarInformacion()
    {
        Console.WriteLine("Hagamos la operacion de informacion");
    }
}
