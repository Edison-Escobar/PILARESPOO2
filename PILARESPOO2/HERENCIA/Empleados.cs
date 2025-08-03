using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PILARESPOO2.HERENCIA
{
    public class Empleados
    {
        public string Nombre { get; set; }
        public double Sueldo { get; set; }

        public Empleados(string nombre, double sueldo)
        {
            Nombre = nombre;
            Sueldo = sueldo;
        }

       
    }

    public class Gerente : Empleados
    {
        public Gerente(string nombre, double sueldo) : base(nombre, sueldo) { }

        public void TomarDesicion()
        {
            Console.WriteLine($"{Nombre}Esta tomando una desicion importante");
        }
    }

    public class Desarrollador : Empleados
    {
        public Desarrollador(string nombre, double salario) : base(nombre, salario) { }

        public void Programar()
        {
            Console.WriteLine($"{Nombre} está programando una nueva funcionalidad.");
        }
    }
}
