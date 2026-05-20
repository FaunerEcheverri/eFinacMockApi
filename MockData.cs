namespace eFinacMockApi;

public static class MockData
{
    public static readonly List<OffshoreBono> Bonos = new()
    {
        // Instrumento 143210 — múltiples conceptos
        new("143210", "Posición",  1025430.50m, "USD"),
        new("143210", "Recibido",   312000.00m, "USD"),
        new("143210", "Entregado",   98750.25m, "USD"),

        // Instrumento 143215 — múltiples conceptos
        new("143215", "Posición",  2540000.00m, "EUR"),
        new("143215", "Entregado",  410000.00m, "EUR"),
        new("143215", "Corto",      175000.00m, "EUR"),

        // Instrumento 143220 — múltiples conceptos
        new("143220", "Posición",   870000.00m, "USD"),
        new("143220", "Recibido",    54320.75m, "USD"),

        // Registros en EUR
        new("143230", "Posición",  1380000.00m, "EUR"),
        new("143231", "Corto",      220500.00m, "EUR"),

        // Registro en JPY
        new("143240", "Posición", 95000000.00m, "JPY"),

        // Otros registros USD
        new("143250", "Posición",   445000.00m, "USD"),
        new("143260", "Recibido",    12500.00m, "USD"),
        new("143270", "Entregado",  330000.00m, "USD"),
        new("143280", "Corto",       87600.00m, "USD"),
        new("143290", "Posición",  5100000.00m, "USD"),
    };

    public static readonly List<ForwardDivisa> Forwards = new()
    {
        // TMPesoDolar — currency siempre USD
        new("146419", "TMPesoDolar", "Liquidación Por Diferencia (Non Delivery)", "Compra",  "Derecho",    "USD"),
        new("146420", "TMPesoDolar", "Liquidación Por Diferencia (Non Delivery)", "Venta",   "Obligación", "USD"),
        new("146421", "TMPesoDolar", "Entregable (Delivery)",                     "Compra",  "Derecho",    "USD"),
        new("146422", "TMPesoDolar", "Entregable (Delivery)",                     "Venta",   "Obligación", "USD"),
        new("146423", "TMPesoDolar", "Liquidación Por Diferencia (Non Delivery)", "Compra",  "Derecho",    "USD"),
        new("146424", "TMPesoDolar", "Entregable (Delivery)",                     "Venta",   "Obligación", "USD"),

        // Divisa vs Divisa — EUR, JPY, GBP
        new("146430", "Divisa vs Divisa", "Liquidación Por Diferencia (Non Delivery)", "Compra",  "Derecho",    "EUR"),
        new("146431", "Divisa vs Divisa", "Entregable (Delivery)",                     "Venta",   "Obligación", "EUR"),
        new("146432", "Divisa vs Divisa", "Liquidación Por Diferencia (Non Delivery)", "Compra",  "Derecho",    "JPY"),
        new("146433", "Divisa vs Divisa", "Entregable (Delivery)",                     "Venta",   "Obligación", "JPY"),
        new("146434", "Divisa vs Divisa", "Liquidación Por Diferencia (Non Delivery)", "Compra",  "Derecho",    "GBP"),
        new("146435", "Divisa vs Divisa", "Entregable (Delivery)",                     "Venta",   "Obligación", "GBP"),
    };
}

public record OffshoreBono(
    string InstrumentIdentifier,
    string Concept,
    decimal InstrumentValue,
    string CurrencyType)
{
    public string InstrumentType => "OperaciónRF";
}

public record ForwardDivisa(
    string InstrumentIdentifier,
    string ForwardType,
    string Settlement,
    string Position,
    string Nature,
    string Currency);
