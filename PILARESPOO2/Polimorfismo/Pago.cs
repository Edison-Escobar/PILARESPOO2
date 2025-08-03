using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PILARESPOO2.Polimorfismo
{
    internal class Pago
    {
        public virtual void ProcesarPago()
        {
            Console.WriteLine("Procesando pago genérico...");
        }

        public class PagoConTarjeta : Pago
        {
            public override void ProcesarPago()
            {
                Console.WriteLine("Procesando pago con tarjeta...");
            }
        }

        public class PagoConEfectivo : Pago
        {
            public override void ProcesarPago()
            {
                Console.WriteLine("Recibiendo efectivo ....");
            }
        }

        public class PagoConTransferencia : Pago
        {
            public override void ProcesarPago()
            {
                Console.WriteLine("Iniciando Transferencia Bancaria ....");
            }
        }
    }
}
