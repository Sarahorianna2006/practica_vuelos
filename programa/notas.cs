namespace programa;

public class notas
{
    static void Main(string[] args)
    {
        //Vuelos
        
        Console.Write("========== Reservar tickets ==========");
        Console.WriteLine("\n Ingrese el nombre: ");
        string nombre = Console.ReadLine();
        
        Console.WriteLine("\n Ingrese la edad: ");
        int edad = int.Parse(Console.ReadLine());
        
        Console.WriteLine("\n ¿En que mes desea viajar? ");
        string mes = Console.ReadLine();
        
        Console.WriteLine("\n ¿Qué dia de la semana desea viajar? ");
        string dia = Console.ReadLine();
        
        double precioTicket = 1200000;
        double porcentaje = 0;
        
        //descuento por mes
        porcentaje += (mes == "octubre") || ( mes == "enero" ) || ( mes == "marzo") ? 0.30 : 0.0;

        //descuento por dia
        porcentaje += (dia == "lunes") || ( mes == "martes") || ( mes == "jueves") ? 0.10 : 0.0;
        
        //descuento por nombre
        porcentaje += (nombre == "andres") ? 0.30 : 0.0;
        
        
        
        Console.WriteLine("\n Resumen de la compra: ");
        Console.WriteLine($" Hola {nombre} y tu descuento es de {porcentaje} ");

        
    }
}