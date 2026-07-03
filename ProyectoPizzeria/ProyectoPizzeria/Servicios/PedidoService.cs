using System;
using System.IO;
using System.Collections.Generic;
using ProyectoPizzeria.Modelos;

namespace ProyectoPizzeria.Servicios
{
    public class PedidoService
    {
        private string archivo = "pedidos.txt";

       
        public void GuardarPedido(Pedido nuevoPedido)
        {
            string linea = $"{nuevoPedido.NumeroPedido},{nuevoPedido.Detalle},{nuevoPedido.Direccion},{nuevoPedido.DistanciaKms},{nuevoPedido.PrecioBase}";
            File.AppendAllText(archivo, linea + Environment.NewLine);
            Console.WriteLine("¡Pedido guardado exitosamente!");
        }

        
        public void ListarPedidosPendientes()
        {
            Console.WriteLine("\n--- PEDIDOS PENDIENTES ---");

            if (!File.Exists(archivo))
            {
                Console.WriteLine("Todavía no hay ningún pedido registrado.");
                return;
            }

            string[] lineas = File.ReadAllLines(archivo);

            foreach (string linea in lineas)
            {
                string[] datos = linea.Split(',');

                int numero = int.Parse(datos[0]);
                string detalle = datos[1];
                string direccion = datos[2];
                int distancia = int.Parse(datos[3]);
                double precioFinal = double.Parse(datos[4]);

               
                if (distancia > 5)
                {
                    precioFinal += 500;
                    Console.WriteLine($"[Con Recargo] Pedido #{numero} - {detalle} | {direccion} ({distancia}km) | Total: ${precioFinal}");
                }
                else
                {
                    Console.WriteLine($"[Sin Recargo] Pedido #{numero} - {detalle} | {direccion} ({distancia}km) | Total: ${precioFinal}");
                }
            }
        }

        
        public void MarcarEntregado(int numeroPedido)
        {
            if (!File.Exists(archivo))
            {
                Console.WriteLine("No hay pedidos registrados para borrar.");
                return;
            }

            string[] lineas = File.ReadAllLines(archivo);
            List<string> lineasRestantes = new List<string>();
            bool encontrado = false;

            foreach (string linea in lineas)
            {
                string[] datos = linea.Split(',');
                int numero = int.Parse(datos[0]);

                if (numero != numeroPedido)
                {
                    lineasRestantes.Add(linea);
                }
                else
                {
                    encontrado = true; 
                }
            }

            if (encontrado)
            {
                File.WriteAllLines(archivo, lineasRestantes);
                Console.WriteLine($"\n¡Éxito! El pedido #{numeroPedido} fue marcado como entregado y eliminado del sistema.");
            }
            else
            {
                Console.WriteLine($"\nError: No se encontró ningún pedido con el número #{numeroPedido}.");
            }
        }
    }
}