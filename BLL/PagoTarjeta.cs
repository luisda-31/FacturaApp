using System;
using FacturaApp.DAL;

namespace FacturaApp.BLL
{
    public class PagoTarjeta : IProcesadorPago
    {
        public bool Procesar(decimal monto)
        {
            Console.WriteLine($"Pago con tarjeta por {monto:C}");
            return true;
        }
    }
}