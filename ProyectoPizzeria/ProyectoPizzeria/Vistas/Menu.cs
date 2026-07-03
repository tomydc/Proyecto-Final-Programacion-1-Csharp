using System;
using ProyectoPizzeria.Modelos;
using ProyectoPizzeria.Servicios;

namespace ProyectoPizzeria.Vistas
{
    public class Menu
    {
        public void Iniciar()
        {
            PedidoService servicio = new PedidoService();
            int opcion = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA DE PIZZERÍA ===");
                Console.WriteLine("1. Tomar pedido");
                Console.WriteLine("2. Listar pedidos pendientes");
                Console.WriteLine("3. Marcar pedido como entregado (Borrar)");
                Console.WriteLine("4. Salir");
                Console.Write("Elija una opción: ");

                int.TryParse(Console.ReadLine(), out opcion);

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("\n--- TOMAR NUEVO PEDIDO ---");
                        Pedido miPedido = new Pedido();

                        Console.Write("Ingrese el Número de Pedido: ");
                        int numero;
                        while (!int.TryParse(Console.ReadLine(), out numero) || numero <= 0)
                        {
                            Console.Write("¡Error! Ingrese un número válido mayor a 0: ");
                        }
                        miPedido.NumeroPedido = numero;

                        Console.Write("Ingrese el Detalle (ej: 2 Muzzarellas): ");
                        string detalle = Console.ReadLine();
                        while (string.IsNullOrWhiteSpace(detalle))
                        {
                            Console.Write("¡Error! El detalle no puede estar vacío. Ingrese el Detalle: ");
                            detalle = Console.ReadLine();
                        }
                        miPedido.Detalle = detalle;

                        Console.Write("Ingrese la Dirección: ");
                        string direccion = Console.ReadLine();
                        while (string.IsNullOrWhiteSpace(direccion))
                        {
                            Console.Write("¡Error! La dirección no puede estar vacía. Ingrese la Dirección: ");
                            direccion = Console.ReadLine();
                        }
                        miPedido.Direccion = direccion;

                        Console.Write("Ingrese la Distancia en Kms: ");
                        int distancia;
                        while (!int.TryParse(Console.ReadLine(), out distancia) || distancia < 0)
                        {
                            Console.Write("¡Error! Ingrese una distancia válida en números: ");
                        }
                        miPedido.DistanciaKms = distancia;

                        Console.Write("Ingrese el Precio Base: $");
                        double precio;
                        while (!double.TryParse(Console.ReadLine(), out precio) || precio < 0)
                        {
                            Console.Write("¡Error! Ingrese un precio numérico válido: $");
                        }
                        miPedido.PrecioBase = precio;

                        servicio.GuardarPedido(miPedido);
                        break;

                    case 2:
                        servicio.ListarPedidosPendientes();
                        break;

                    case 3:
                        Console.WriteLine("\n--- MARCAR PEDIDO COMO ENTREGADO ---");
                        Console.Write("Ingrese el Número de Pedido a entregar (Borrar): ");

                        int numeroBorrar;
                        while (!int.TryParse(Console.ReadLine(), out numeroBorrar) || numeroBorrar <= 0)
                        {
                            Console.Write("¡Error! Ingrese un número de pedido válido: ");
                        }

                        servicio.MarcarEntregado(numeroBorrar);
                        break;

                    case 4:
                        Console.WriteLine("\nCerrando el sistema...");
                        break;

                    default:
                        Console.WriteLine("\nOpción no válida. Intente nuevamente.");
                        break;
                }

                if (opcion != 4)
                {
                    Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
                    Console.ReadKey();
                }

            } while (opcion != 4);
        }
    }
}