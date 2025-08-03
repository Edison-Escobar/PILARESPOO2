using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PILARESPOO2.Encapsulamiento
{
    public class Vehiculo
    {
        private bool encendido;
        public bool Encendido
        {
            get { return encendido; }
            set { value = encendido; }
        }

        public void Encender()
        {
            if (!Encendido)
            {
                Encendido = true;
                Console.WriteLine("El vehiculo esta encendido");
            }
            else
            {
                Console.WriteLine("ELvehiculo ya estaba encendido");
            }
        }

        public void Apagar()
        {
            if (Encendido)
            {
                Encendido = false;
                Console.WriteLine("El vehiculo esta apagado");
            }
            else
            {
                Console.WriteLine("EL vehiculo ya estaba Apagadp");
            }

        }




    }
}
