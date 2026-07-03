namespace ProyectoPizzeria.Modelos
{
    public class Pedido
    {
        public int NumeroPedido { get; set; }
        public string Detalle { get; set; }
        public string Direccion { get; set; }
        public int DistanciaKms { get; set; }
        public double PrecioBase { get; set; }
    }
}