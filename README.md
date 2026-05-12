# FacturaApp 💳

Una aplicación de ejemplo desarrollada en **C#** que demuestra la implementación práctica de la **Programación Orientada a Interfaces**. El proyecto sigue una arquitectura desacoplada organizada en tres capas (**DAL**, **BLL** y **UI**).

## Funcionalidad

El sistema gestiona el procesamiento de facturas permitiendo diferentes métodos de pago de forma flexible:

- **Contrato `IProcesadorPago`**: Define el estándar para cualquier motor de pago.
- **Implementaciones**:
  - `PagoTarjeta`: Simulación de transacciones con tarjeta de crédito/débito.
  - `PagoTransferencia`: Simulación de pagos vía transferencia bancaria.
- **Servicio de Facturación**: La clase `ServicioFactura` depende exclusivamente de la interfaz, permitiendo el intercambio de métodos de pago en tiempo de ejecución sin alterar el código fuente (Principio de Inversión de Dependencias).

## Estructura del Proyecto

```text
FacturaApp/
├── DAL/                 # Capa de Acceso a Datos (Contratos)
│   └── IProcesadorPago.cs
├── BLL/                 # Lógica de Negocio (Implementaciones)
│   ├── PagoTarjeta.cs
│   ├── PagoTransferencia.cs
│   └── ServicioFactura.cs
├── UI/                  # Capa de Presentación (Consola)
│   └── Program.cs
├── FacturaApp.csproj
└── FacturaApp.sln
