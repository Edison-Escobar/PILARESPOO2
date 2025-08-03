using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PILARESPOO2.Polimorfismo
{
    public class ComandoVoz
    {
        public virtual void Ejecutar()
        {
            Console.WriteLine("Se Ejecuto el comando de voz");
        }
    }

    public class EncenderLuces : ComandoVoz
    {
        public override void Ejecutar()
        {
            Console.WriteLine("Encendiendo Luces ...."); ;
        }
    }

    public class ReproducirMusica : ComandoVoz
    {
        public override void Ejecutar()
        {
            Console.WriteLine("Reproduciendo la musica ....");
        }
    }

    public class MostrarClima : ComandoVoz
    {
        public override void Ejecutar()
        {
            Console.WriteLine("Mostrando el clima ....");
        }
    }


}