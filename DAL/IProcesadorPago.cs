namespace FacturaApp.DAL
{
    public interface IProcesadorPago
    {
        bool Procesar(decimal monto);
    }
}