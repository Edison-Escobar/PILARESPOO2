using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PILARESPOO2.HERENCIA
{
    public class Cuenta
    {
        public string Numero { set; get; }
        public double Saldo { set; get; }


        public Cuenta(string numero, double saldo)
        {
            Numero = numero;
            Saldo = saldo;
        }

        public void Depositar(double monto)
        {
            Saldo += monto;

            Console.WriteLine($"Se deposito el monto de {monto} Al saldo.  Saldo Atual es {Saldo}");
        }

        public virtual void CalcularIntereses()
        {
            Console.WriteLine("Calculando intereses base...");
        }
    }

    public class CuentaAhorro : Cuenta
    {
        public CuentaAhorro (string numero, double saldo) : base(numero, saldo) { }

        public override void CalcularIntereses()
        {
            double interes = Saldo * 0.05;
            Console.WriteLine($"Intereses de ahorro: {interes}");
        }
    }


    public class CuentaCorriente : Cuenta
    {
        public CuentaCorriente (string cuenta, double saldo) : base(cuenta, saldo) { }

        public override void CalcularIntereses()
        {
            double interes = Saldo * 0.02;
            Console.WriteLine($"Intereses de cuenta corriente: {interes}");
        }
    }
}
