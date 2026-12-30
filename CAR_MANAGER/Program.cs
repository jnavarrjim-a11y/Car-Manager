using System;
using System.Collections.Generic;

static void Main()
{
    string[] vehiculos = { "Coche de segunda mano", "Coche seminuevo", "Coche nuevo" };
    decimal[] preciosVehiculos = { 8000m, 15000m, 22000m };

    string[] extrasNombres = { "Garantia ampliada", "Limpieza Premium", "Matriculacion" };
    decimal[] extrasPrecios = { 500m, 100m, 300m };

    List<int> numerosOperacion = new List<int>();
    List<string> clientes = new List<string>();
    List<decimal> totales = new List<decimal>();
    Dictionary<int, string> justificantes = new Dictionary<int, string>();
    int[,] informe = new int[vehiculos.Length, 2]; // [vehiculo, 0=recogida, 1=domicilio]

    int siguienteNum = 1;
    int opcion;

    do
    {
        MostrarMenu();
        opcion = LeerOpcion("Elige una opcion: ", 0, 4);

        switch (opcion)
        {
            case 1:
                RegistrarVenta(
                    ref siguienteNum,
                    vehiculos, preciosVehiculos,
                    extrasNombres, extrasPrecios,
                    numerosOperacion, clientes, totales,
                    justificantes, informe
                );
                break;
            case 2:
                MostrarResumen(clientes, totales);
                break;
            case 3:
                MostrarHistorial(numerosOperacion, clientes, totales, justificantes);
                break;
            case 4:
                MostrarInforme(informe, vehiculos);
                break;
            case 0:
                Console.WriteLine($"Operaciones: {totales.Count} | Total acumulado: {SumarTotales(totales):F2} euros");
                Console.WriteLine("Gracias por visitar CAR MANAGER");
                break;
        }
    } while (opcion != 0);
}

static void MostrarMenu()
{
    Console.WriteLine("\n--- CAR MANAGER ---");
    Console.WriteLine("1. Nueva venta");
    Console.WriteLine("2. Resumen de la sesion");
    Console.WriteLine("3. Historial y justificante");
    Console.WriteLine("4. Informe de actividad");
    Console.WriteLine("0. Salir");
}

static string LeerTextoObligatorio(string mensaje)
{
    string texto;
    do
    {
        Console.Write(mensaje);
        texto = (Console.ReadLine() ?? "").Trim();
        if (texto == "")
            Console.WriteLine("El texto no puede estar vacio.");
    } while (texto == "");
    return texto;
}

static int LeerOpcion(string mensaje, int min, int max)
{
    int valor;
    Console.Write(mensaje);
    while (!int.TryParse(Console.ReadLine(), out valor) || valor < min || valor > max)
        Console.Write($"Opcion incorrecta. Elige entre {min} y {max}: ");
    return valor;
}

static decimal LeerDecimalMinimo(string mensaje, decimal minimo)
{
    decimal valor;
    Console.Write(mensaje);
    while (!decimal.TryParse(Console.ReadLine(), out valor) || valor < minimo)
        Console.Write($"Importe insuficiente o no valido. Introduce al menos {minimo:F2}: ");
    return valor;
}

static int ElegirVehiculo(string[] nombres, decimal[] precios)
{
    Console.WriteLine("--- VEHICULOS DISPONIBLES ---");
    for (int i = 0; i < nombres.Length; i++)
        Console.WriteLine($"{i + 1}. {nombres[i]} - {precios[i]:F2} euros");
    return LeerOpcion("Selecciona un vehiculo: ", 1, nombres.Length) - 1;
}

static List<string> GestionarExtras(string[] nombres, decimal[] precios)
{
    List<string> seleccionados = new List<string>();
    while (true)
    {
        Console.WriteLine("--- EXTRAS DISPONIBLES ---");
        for (int i = 0; i < nombres.Length; i++)
            Console.WriteLine($"{i + 1}. {nombres[i]} - {precios[i]:F2} euros");
        Console.WriteLine("0. Terminar extras");

        int op = LeerOpcion("Elige un extra (0 para terminar): ", 0, nombres.Length);
        if (op == 0) break;

        string extra = nombres[op - 1];
        if (seleccionados.Contains(extra))
        {
            Console.WriteLine("Ya has anadido ese extra.");
        }
        else
        {
            seleccionados.Add(extra);
            Console.WriteLine($"{extra} anadido.");
        }
        Console.WriteLine($"Extras seleccionados: {seleccionados.Count} | Subtotal extras: {CalcularPrecioExtras(seleccionados, nombres, precios):F2} euros");
    }
    return seleccionados;
}

static decimal CalcularPrecioExtras(List<string> seleccionados, string[] nombres, decimal[] precios)
{
    decimal suma = 0m;
    foreach (string extra in seleccionados)
    {
        int idx = Array.IndexOf(nombres, extra);
        if (idx >= 0) suma += precios[idx];
    }
    return suma;
}

static decimal CalcularTotal(decimal precioBase, decimal precioExtras, decimal costeEntrega, out decimal descuento, out decimal subtotal)
{
    subtotal = precioBase + precioExtras + costeEntrega;
    descuento = subtotal > 20000m ? subtotal * 0.05m : 0m;
    return subtotal - descuento;
}

static string CrearJustificante(
    int num, string cliente, string vehiculo, decimal precioBase,
    List<string> extras, decimal precioExtras, string modalidad, string direccion,
    decimal costeEntrega, decimal subtotal, decimal descuento, decimal total,
    decimal pago, decimal cambio)
{
    string listaExtras = extras.Count == 0 ? "Ninguno" : string.Join(", ", extras);
    string lineaDir = direccion == "" ? "" : $"Direccion: {direccion}\n";
    return
        "============================\n" +
        $"  TICKET CAR MANAGER #{num}\n" +
        "============================\n" +
        $"Cliente: {cliente}\n" +
        $"Vehiculo: {vehiculo} ({precioBase:F2} euros)\n" +
        $"Extras: {listaExtras} ({precioExtras:F2} euros)\n" +
        $"Modalidad: {modalidad} ({costeEntrega:F2} euros)\n" +
        lineaDir +
        $"Subtotal: {subtotal:F2} euros\n" +
        $"Descuento: {descuento:F2} euros\n" +
        $"Total: {total:F2} euros\n" +
        $"Pagado: {pago:F2} euros\n" +
        $"Cambio: {cambio:F2} euros\n" +
        "============================";
}

static void RegistrarVenta(
    ref int siguienteNum,
    string[] vehiculos, decimal[] preciosVehiculos,
    string[] extrasNombres, decimal[] extrasPrecios,
    List<int> nums, List<string> clientes, List<decimal> totales,
    Dictionary<int, string> justificantes, int[,] informe)
{
    string cliente = LeerTextoObligatorio("Introduce el nombre del cliente: ");
    int idxVehiculo = ElegirVehiculo(vehiculos, preciosVehiculos);
    List<string> extras = GestionarExtras(extrasNombres, extrasPrecios);

    Console.WriteLine("--- ENTREGA ---");
    Console.WriteLine("1. Recoger en el concesionario - Gratis");
    Console.WriteLine("2. Entrega a domicilio - 200.00 euros");
    int idxEntrega = LeerOpcion("Elige opcion de entrega: ", 1, 2) - 1;

    string modalidad = idxEntrega == 0 ? "Recogida" : "Domicilio";
    decimal costeEntrega = idxEntrega == 0 ? 0m : 200m;
    string direccion = idxEntrega == 1 ? LeerTextoObligatorio("Introduce la direccion de entrega: ") : "";

    decimal precioExtras = CalcularPrecioExtras(extras, extrasNombres, extrasPrecios);
    decimal total = CalcularTotal(preciosVehiculos[idxVehiculo], precioExtras, costeEntrega, out decimal descuento, out decimal subtotal);

    Console.WriteLine($"Desglose -> Base: {preciosVehiculos[idxVehiculo]:F2} | Extras: {precioExtras:F2} | Entrega: {costeEntrega:F2} | Desc: {descuento:F2} | Total: {total:F2}");

    decimal pago = LeerDecimalMinimo("Introduce la cantidad que paga el cliente: ", total);
    decimal cambio = pago - total;

    string ticket = CrearJustificante(
        siguienteNum, cliente, vehiculos[idxVehiculo], preciosVehiculos[idxVehiculo],
        extras, precioExtras, modalidad, direccion, costeEntrega,
        subtotal, descuento, total, pago, cambio
    );
    Console.WriteLine(ticket);

    nums.Add(siguienteNum);
    clientes.Add(cliente);
    totales.Add(total);
    justificantes[siguienteNum] = ticket;
    informe[idxVehiculo, idxEntrega]++;
    siguienteNum++;
}

static decimal SumarTotales(List<decimal> totales)
{
    decimal suma = 0m;
    foreach (decimal t in totales) suma += t;
    return suma;
}

static void MostrarResumen(List<string> clientes, List<decimal> totales)
{
    if (totales.Count == 0)
    {
        Console.WriteLine("Todavia no se han realizado ventas.");
        return;
    }

    decimal suma = SumarTotales(totales);
    int idxMax = 0;
    for (int i = 1; i < totales.Count; i++)
        if (totales[i] > totales[idxMax]) idxMax = i;

    Console.WriteLine($"Ventas realizadas: {totales.Count}");
    Console.WriteLine($"Dinero total: {suma:F2} euros");
    Console.WriteLine($"Media por venta: {(suma / totales.Count):F2} euros");
    Console.WriteLine($"Venta mas cara: {totales[idxMax]:F2} euros ({clientes[idxMax]})");
}

static void MostrarHistorial(List<int> nums, List<string> clientes, List<decimal> totales, Dictionary<int, string> justificantes)
{
    if (nums.Count == 0)
    {
        Console.WriteLine("No hay operaciones registradas.");
        return;
    }

    for (int i = 0; i < nums.Count; i++)
        Console.WriteLine($"#{nums[i]} - {clientes[i]} - {totales[i]:F2} euros");

    int buscar = LeerOpcion("Numero de justificante a consultar (0 para volver): ", 0, int.MaxValue);
    if (buscar == 0) return;

    if (justificantes.ContainsKey(buscar))
        Console.WriteLine(justificantes[buscar]);
    else
        Console.WriteLine("No existe ese numero de operacion.");
}

static void MostrarInforme(int[,] informe, string[] vehiculos)
{
    string[] modalidades = { "Recogida", "Domicilio" };
    int[] totalMod = new int[2];
    int totalGeneral = 0;

    for (int i = 0; i < informe.GetLength(0); i++)
    {
        int fila = 0;
        for (int j = 0; j < informe.GetLength(1); j++)
        {
            fila += informe[i, j];
            totalMod[j] += informe[i, j];
        }
        totalGeneral += fila;
        Console.WriteLine($"{vehiculos[i]} -> Recogida: {informe[i, 0]}, Domicilio: {informe[i, 1]} (Total: {fila})");
    }
    Console.WriteLine($"Totales modalidad -> Recogida: {totalMod[0]}, Domicilio: {totalMod[1]} | Total sesion: {totalGeneral}");
}
