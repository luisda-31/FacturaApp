using System;
using FacturaApp.DAL;
using FacturaApp.BLL;

namespace FacturaApp.UI
{
    class Program
    {
        static void Main(string[] args)
        {
            IProcesadorPago pagoTarjeta = new PagoTarjeta();
            ServicioFactura facturaTarjeta = new ServicioFactura(pagoTarjeta);
            Console.WriteLine(facturaTarjeta.GenerarFactura(1500));

            IProcesadorPago pagoTransferencia = new PagoTransferencia();
            ServicioFactura facturaTransferencia = new ServicioFactura(pagoTransferencia);
            Console.WriteLine(facturaTransferencia.GenerarFactura(2500));
        }
    }
}
