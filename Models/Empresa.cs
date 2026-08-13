namespace poo_herencia.Models;

public class Empresa
{
    public string Nombre { get; set; }
    public string Direccion { get; set; }
    public List<Empleado> ListaEmpleados { get; set; }

    public Empresa(string nombre, string direccion)
    {
        Nombre = nombre;
        Direccion = direccion;
        ListaEmpleados = new List<Empleado>();
    }

    public void AgregarEmpleado(Empleado empleado)
    {
        ListaEmpleados.Add(empleado);
    }

    public void EliminarEmpleado(string nombre, string apellido)
    {
        Empleado empleado = ListaEmpleados.FirstOrDefault(e =>
            e.Nombre == nombre && e.Apellido == apellido);

        if (empleado != null)
        {
            ListaEmpleados.Remove(empleado);
        }
    }

    public void MostrarTodosLosEmpleados()
    {
        foreach (Empleado empleado in ListaEmpleados)
        {
            empleado.MostrarInformacion();
        }
    }

    public void ActualizarEmpleado(string documento)
    {
        Empleado empleado = ListaEmpleados.FirstOrDefault(e =>
            e.NumeroDeIdentificacion == documento);

        if (empleado != null)
        {
            Console.Write("Nuevo nombre: ");
            empleado.Nombre = Console.ReadLine();

            Console.Write("Nuevo apellido: ");
            empleado.Apellido = Console.ReadLine();

            Console.Write("Nueva edad: ");
            empleado.Edad = byte.Parse(Console.ReadLine());

            Console.Write("Nuevo cargo: ");
            empleado.Posicion = Console.ReadLine();

            Console.Write("Nuevo salario: ");
            empleado.Salario = double.Parse(Console.ReadLine());
        }
    }

    public void BuscarEmpleado(string documento)
    {
        Empleado empleado = ListaEmpleados.FirstOrDefault(e =>
            e.NumeroDeIdentificacion == documento);

        if (empleado != null)
        {
            empleado.MostrarInformacion();
        }
    }

    public void MostrarEmpleadosPorCargo(string cargo)
    {
        foreach (Empleado empleado in ListaEmpleados)
        {
            if (empleado.Posicion == cargo)
            {
                empleado.MostrarInformacion();
            }
        }
    }
}