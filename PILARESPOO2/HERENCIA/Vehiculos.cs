using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PILARESPOO2.HERENCIA
{
    public class Vehiculos
    {
        public string Marca { get; set; }

        public Vehiculos(string marca)
        {
            Marca = marca;
        }

        public void Avanzar()
        {
            Console.WriteLine($"{Marca} Esta avanzando");
        }

        public class Auto : Vehiculos
        {
            public Auto(string marca) : base(marca) { }

            public void EncenderRadio()
            {
                Console.WriteLine($"{Marca} Encendio Radio");
            }
        }

        public class Motocicleta : Vehiculos
        {
            public Motocicleta(string marca) : base(marca) { }

            public void HacerCaballito()
            {
                Console.WriteLine($"{Marca} Esta Haciendo um caballito");
            }
        }
    }
}
