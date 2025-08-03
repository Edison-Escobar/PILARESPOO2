using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PILARESPOO2.Encapsulamiento
{
    public class CuentaBancaria
    {
        private string Cuenta { set; get; }
        private string Saldo { set; get; }

        public CuentaBancaria(string cuenta, string saldo)
        {
            Cuenta = cuenta;
            if (string.IsNullOrEmpty(cuenta))
            {
                new ArgumentOutOfRangeException("El numero de cuenta no puede estar vacion");
            }

            Saldo = saldo;
            if (string.IsNullOrEmpty(saldo))
            {
                new ArgumentOutOfRangeException("El saldo debe de tener un valor");
            }
        }

        public void MostrarDatos()
        {
            Console.WriteLine($"La cuenta es : {Cuenta} y el saldo es {Saldo}");
        }


    }
}
