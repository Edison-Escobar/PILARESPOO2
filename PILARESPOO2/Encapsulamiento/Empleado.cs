using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PILARESPOO2.Encapsulamiento
{
    public class Empleado
    {
        private string nombre;
        private double salario;

        public string Nombre
        {
            get { return nombre; }
            set
            {
                if (value == "")
                {
                    Console.WriteLine("Ingrese algún valor");
                }
                else
                {
                    nombre = value;
                }
            }
        }

        public double Salario
        {
            get { return salario; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("El salario no puede ser negativo");
                }
                else
                {
                    salario = value;
                }
            }
        }

        public Empleado(string nombre, double salario)
        {
            Nombre = nombre;
            Salario = salario;
        }

        public void MostrarDatos()
        {
            Console.WriteLine($"Nombre: {Nombre}, Salario: {Salario}");
        }

    }
}
