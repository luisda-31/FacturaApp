using System;
using FacturaApp.DAL;

namespace FacturaApp.BLL
{
    public class PagoTransferencia : IProcesadorPago
    {
        public bool Procesar(decimal monto)
        {
            Console.WriteLine($"Transferencia por {monto:C}");
            return true;
        }
    }
}