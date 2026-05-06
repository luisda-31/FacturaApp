using FacturaApp.DAL;

namespace FacturaApp.BLL
{
    public class ServicioFactura
    {
        private readonly IProcesadorPago _procesadorPago;

        public ServicioFactura(IProcesadorPago procesadorPago)
        {
            _procesadorPago = procesadorPago;
        }

        public string GenerarFactura(decimal monto)
        {
            return _procesadorPago.Procesar(monto)
                ? "Factura generada correctamente."
                : "No fue posible generar la factura.";
        }
    }
}