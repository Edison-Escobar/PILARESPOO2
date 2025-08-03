using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PILARESPOO2.Abstraccion
{
    public abstract class ArchivoMultimedia
    {

        public abstract void Reproducir();
    }

    public class Viedo : ArchivoMultimedia
    {
        public override void Reproducir()
        {
            Console.WriteLine($"Reproduciendo Video");
        }
    }

    public class Cancion : ArchivoMultimedia
    {
        public override void Reproducir()
        {
            Console.WriteLine($"Reproduciendo La Cancion");
        }
    }

    public class AudioLibro : ArchivoMultimedia
    {
        public override void Reproducir()
        {
            Console.WriteLine($"Reproduciendo El Audio libro");
        }
    }
}
