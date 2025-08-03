using PILARESPOO2.Abstraccion;
using PILARESPOO2.Encapsulamiento;
using PILARESPOO2.HERENCIA;
using PILARESPOO2.Polimorfismo;
using System.Collections.Generic;
using static PILARESPOO2.HERENCIA.Vehiculos;
using static PILARESPOO2.Polimorfismo.Pago;

Empleado emp1 = new Empleado("Edison", 5000);
emp1.MostrarDatos();

Empleado emp2 = new Empleado("", 5000);
emp2.MostrarDatos();

CuentaBancaria cuenta1 = new CuentaBancaria("12325412", "500");
cuenta1.MostrarDatos();

Vehiculo carro = new Vehiculo();

carro.Encender();
carro.Apagar();
carro.Apagar();



Gerente g = new Gerente("Ana", 8000);
g.TomarDesicion();

Desarrollador d = new Desarrollador("Luis", 5000);
d.Programar();



Auto a = new Auto("Toyota");
a.Avanzar();
a.EncenderRadio();

Motocicleta m = new Motocicleta("Honda");
m.Avanzar();
m.HacerCaballito();


CuentaAhorro ca = new CuentaAhorro("001", 1000);
ca.CalcularIntereses();

CuentaCorriente cc = new CuentaCorriente("002", 2000);
cc.CalcularIntereses();

var notificaciones = new List<Notificacion>
        {
            new NotificacionEmail(),
            new NotificacionSMS(),
            new NotificacionPush()
        };
foreach (var notif in notificaciones)
{
    notif.Enviar();
}

Console.WriteLine("--------------------");

List<ComandoVoz> comandos = new List<ComandoVoz>
        {
            new EncenderLuces(),
            new ReproducirMusica(),
            new MostrarClima()
        };

foreach (var cmd in comandos)
{
    cmd.Ejecutar();
}

Console.WriteLine("--------------------");


List<Pago> pagos = new List<Pago>
        {
            new PagoConTarjeta(),
            new PagoConEfectivo(),
            new PagoConTransferencia()
        };

foreach (var pago in pagos)
{
    pago.ProcesarPago();
}



Cancion c = new Cancion();
AudioLibro au = new AudioLibro();

c.Reproducir();
au.Reproducir();


var dispositivos = new List<DispositivoSalida>
        {
            new Pantalla(),
            new Proyector(),
            new Impresora()
        };

foreach (var dispositivo in dispositivos)
{
    dispositivo.MostrarMensaje("Hola mundo");
}