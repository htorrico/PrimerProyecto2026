// See https://aka.ms/new-console-template for more information
using PrimerProyecto2026;

Console.WriteLine("Hello, World!");

    //for (int i = 0; i < 20; i++)
    //{
  

    //	if (i%2==0)
    //	{
    //        Console.WriteLine("U campeón");
    //    }
    //    else
    //    {
    //        Console.WriteLine("Alianza en segunda");
    //    }

    //}


Trabajador trabajador = new Trabajador();
trabajador.Nombres = "Hugo Felipe";
trabajador.Apellidos = "Torrico Márquez";
trabajador.Sueldo = 5000;

Trabajador trabajador1 = new Trabajador
{
    Nombres = "Juan José",
    Apellidos = "Torrico Márquez",
    Sueldo = 10000
};

Console.WriteLine("El sueldo neto es" + trabajador.calcularSueldoNeto());
Console.WriteLine("El sueldo neto es" + trabajador1.calcularSueldoNeto());





Console.Read();
