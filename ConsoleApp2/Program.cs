using System;
using System.Collections.Generic;

namespace DemoSolid
{
    //  SRP 
    public class Factura
    {
        public int Id { get; init; }
        public decimal Subtotal { get; init; }
        public decimal TasaImpuesto { get; init; }
    }

    public class CalculadoraFactura
    {
        public decimal CalcularTotal(Factura factura)
            => factura.Subtotal + (factura.Subtotal * factura.TasaImpuesto);
    }

    public class ValidadorFactura
    {
        public bool EsValida(Factura factura)
            => factura.Subtotal >= 0 && factura.TasaImpuesto >= 0 && factura.TasaImpuesto <= 0.5m;
    }

    public interface IRepositorioFactura
    {
        void Guardar(Factura factura, decimal total);
    }

    public class RepositorioFacturaSql : IRepositorioFactura
    {
        public void Guardar(Factura factura, decimal total)
        {
            Console.WriteLine($"[SQL] Factura {factura.Id} guardada con total {total}");
        }
    }

    // ===== OCP =====
    public class Cliente
    {
        public bool EsVip { get; init; }
        public int AniosComoCliente { get; init; }
    }

    public abstract class ReglaDescuento
    {
        public abstract bool AplicaA(Cliente cliente);
        public abstract decimal Aplicar(Cliente cliente, decimal monto);
    }

    public class DescuentoFidelidad : ReglaDescuento
    {
        public override bool AplicaA(Cliente cliente) => cliente.AniosComoCliente >= 3;
        public override decimal Aplicar(Cliente cliente, decimal monto) => monto * 0.95m; // 5%
    }

    public class DescuentoVip : ReglaDescuento
    {
        public override bool AplicaA(Cliente cliente) => cliente.EsVip;
        public override decimal Aplicar(Cliente cliente, decimal monto) => monto * 0.90m; // 10%
    }

    public class MotorDescuentos
    {
        private readonly IEnumerable<ReglaDescuento> _reglas;
        public MotorDescuentos(IEnumerable<ReglaDescuento> reglas) => _reglas = reglas;

        public decimal Calcular(Cliente cliente, decimal monto)
        {
            foreach (var regla in _reglas)
                if (regla.AplicaA(cliente)) return regla.Aplicar(cliente, monto);
            return monto;
        }
    }

    //  LSP 
    public abstract class Figura
    {
        public abstract double Area();
    }

    public class Rectangulo : Figura
    {
        public double Ancho { get; }
        public double Alto { get; }
        public Rectangulo(double ancho, double alto) { Ancho = ancho; Alto = alto; }
        public override double Area() => Ancho * Alto;
    }

    public class Circulo : Figura
    {
        public double Radio { get; }
        public Circulo(double radio) { Radio = radio; }
        public override double Area() => Math.PI * Radio * Radio;
    }

    public static class ImpresorDeAreas
    {
        public static void ImprimirAreas(IEnumerable<Figura> figuras)
        {
            foreach (var f in figuras)
                Console.WriteLine($"{f.GetType().Name} área = {f.Area():F2}");
        }
    }

    //  ISP 
    public interface IImpresora
    {
        void Imprimir(string documento);
    }

    public interface IEscaner
    {
        string Escanear();
    }

    public class DispositivoMultifuncion : IImpresora, IEscaner
    {
        public void Imprimir(string documento) => Console.WriteLine($"Imprimiendo: {documento}");
        public string Escanear() => "Contenido escaneado";
    }

    public class ImpresoraSimple : IImpresora
    {
        public void Imprimir(string documento) => Console.WriteLine($"Impresora simple: {documento}");
    }

    public class ServicioImpresion
    {
        private readonly IImpresora _impresora;
        public ServicioImpresion(IImpresora impresora) => _impresora = impresora;
        public void Ejecutar(string documento) => _impresora.Imprimir(documento);
    }

    // DIP 
    public interface INotificador
    {
        void Enviar(string destino, string mensaje);
    }

    public class NotificadorEmail : INotificador
    {
        public void Enviar(string destino, string mensaje) => Console.WriteLine($"Email a {destino}: {mensaje}");
    }

    public class NotificadorSms : INotificador
    {
        public void Enviar(string destino, string mensaje) => Console.WriteLine($"SMS a {destino}: {mensaje}");
    }

    public class ServicioNotificaciones
    {
        private readonly INotificador _notificador;
        public ServicioNotificaciones(INotificador notificador) => _notificador = notificador;

        public void Bienvenida(string usuario) => _notificador.Enviar(usuario, "Bienvenido/a a la plataforma");
    }

    //Programa con menu
    class Programa
    {
        static void Main()
        {
            while (true)
            {
                
                Console.WriteLine("\n=== DEMO SOLID ===");
                Console.WriteLine("1) SRP - Responsabilidad Única");
                Console.WriteLine("2) OCP - Abierto/Cerrado");
                Console.WriteLine("3) LSP - Sustitución de Liskov");
                Console.WriteLine("4) ISP - Segregación de Interfaces");
                Console.WriteLine("5) DIP - Inversión de Dependencias");
                Console.WriteLine("0) Salir");
                Console.Write("Seleccione una opción: ");

                var opcion = Console.ReadLine();
                Console.WriteLine();

                switch (opcion)
                {

                    case "1": DemoSRP(); break;
                    case "2": DemoOCP(); break;
                    case "3": DemoLSP(); break;
                    case "4": DemoISP(); break;
                    case "5": DemoDIP(); break;
                    case "0": return;
                    default: Console.WriteLine("Opción inválida."); break;
                }
                
            }
        }

        static void DemoSRP()
        {
            Console.Clear();
            var factura = new Factura { Id = 101, Subtotal = 100m, TasaImpuesto = 0.12m };
            var validador = new ValidadorFactura();
            var calculadora = new CalculadoraFactura();
            IRepositorioFactura repositorio = new RepositorioFacturaSql();

            if (!validador.EsValida(factura))
            {
                Console.WriteLine("Factura inválida.");
                return;
            }

            var total = calculadora.CalcularTotal(factura);
            repositorio.Guardar(factura, total);
            Console.WriteLine($"Total calculado: {total}");
        }

        static void DemoOCP()
        {
            Console.Clear();
            var reglas = new List<ReglaDescuento> { new DescuentoFidelidad(), new DescuentoVip() };
            var motor = new MotorDescuentos(reglas);

            var clienteRegular = new Cliente { EsVip = false, AniosComoCliente = 1 };
            var clienteFiel = new Cliente { EsVip = false, AniosComoCliente = 5 };
            var clienteVip = new Cliente { EsVip = true, AniosComoCliente = 1 };

            Console.WriteLine($"Regular -> {motor.Calcular(clienteRegular, 100m)}");
            Console.WriteLine($"Fiel    -> {motor.Calcular(clienteFiel, 100m)}");
            Console.WriteLine($"VIP     -> {motor.Calcular(clienteVip, 100m)}");
        }

        static void DemoLSP()
        {
            Console.Clear();
            var figuras = new List<Figura>
            {
                new Rectangulo(3, 4),
                new Circulo(2)
            };
            ImpresorDeAreas.ImprimirAreas(figuras);
        }

        static void DemoISP()
        {
            Console.Clear();
            IImpresora impresoraSimple = new ImpresoraSimple();
            var servicio1 = new ServicioImpresion(impresoraSimple);
            servicio1.Ejecutar("Documento A");

            IImpresora impresoraMfd = new DispositivoMultifuncion();
            var servicio2 = new ServicioImpresion(impresoraMfd);
            servicio2.Ejecutar("Documento B");

            IEscaner escaner = new DispositivoMultifuncion();
            Console.WriteLine(escaner.Escanear());
        }

        static void DemoDIP()
        {
            Console.Clear();
            INotificador notificador = new NotificadorEmail(); // Cambia a NotificadorSms sin tocar ServicioNotificaciones
            var servicio = new ServicioNotificaciones(notificador);
            servicio.Bienvenida("juan@example.com");
        }
    }
}
