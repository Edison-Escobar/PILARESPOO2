using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PILARESPOO2.Polimorfismo
{
    public class Notificacion
    {
        public virtual void Enviar()
        {
            Console.WriteLine("Se envio el mensaje");
        }
    }

    public class NotificacionEmail : Notificacion
    {
        public override void Enviar()
        {
            Console.WriteLine("Enviando correo electrónico...");
        }
    }

    public class NotificacionSMS : Notificacion
    {
        public override void Enviar()
        {
            Console.WriteLine("Enviando SMS...");
        }
    }

    public class NotificacionPush : Notificacion
    {
        public override void Enviar()
        {
            Console.WriteLine("Enviando notificación push...");
        }
    }

    

}   
