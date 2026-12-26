// ---------- DATOS GENERALES ----------
using System.Globalization;

string carpetaDatos = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../Datos"));
string archivoCuentas = Path.Combine(carpetaDatos, "cuentas.csv");
string movimiento = Path.Combine(carpetaDatos, "movimientos.csv");


// Posición de cada dato dentro del arreglo de una cuenta
const int CODIGO = 0;
const int NOMBRE = 1;
const int TIPO = 2;
const int NATURALEZA = 3;

// Cantidad máxima de registros que guarda el historial
const int MAX_HISTORIAL = 10;

// Tamaños de los arreglos (no pueden crecer, por eso se define un máximo)
const int MAX_CUENTAS = 100;             // cuentas del catálogo
const int MAX_RESPALDOS = 20;            // copias del catálogo para "Deshacer cambio"
const int MAX_PILA = 50;                 // asientos que se pueden deshacer
const int MAX_LINEAS = MAX_CUENTAS + 2;  // líneas de un asiento

// Posición de cada dato dentro de una línea de movimientos.csv
// Formato (separado por comas): nro,fecha,codigo,debe,haber,glosa,tipo,cliente
const int M_NRO = 0;
const int M_FECHA = 1;
const int M_CODIGO = 2;
const int M_DEBE = 3;
const int M_HABER = 4;
const int M_GLOSA = 5;
const int M_TIPO = 6;
const int M_CLIENTE = 7;

// Tipos de asiento (en el archivo se guarda una sola letra)
const string APERTURA = "A";
const string NORMAL = "N";
const string AJUSTE = "J";
const string CIERRE = "C";

// Qué asientos incluye cada reporte
const string NO_AJUSTADO = "AN";       // apertura + normales
const string AJUSTADO = "ANJ";         // + ajustes
const string TODOS = "ANJC";           // + cierre
const string SOLO_APERTURA = "A";
const string SOLO_OPERACIONES = "NJ";  // cambios del período (sin apertura ni cierre)

// Cuentas con una función especial en el sistema
const string COD_CLIENTES = "1103";
const string COD_UTILIDAD = "3201";    // Utilidad del ejercicio
const string COD_RESUMEN = "3301";     // Resumen de resultados (cuenta de cierre)

const string EMPRESA = "PinoleroSoft S.A.";
const int ANCHO = 70;                  // ancho de las tablas de los estados

// Tipos de cuenta disponibles (el orden define el número del menú)
string[] tipos =
{
    "Activo", "Contraactivo", "Pasivo", "Patrimonio",
    "Ingreso", "Costo", "Gasto", "Volver (ADMINISTRACION DEL CATALOGO)"
};

// Error msg
string[] mensajesError =
{
    "El valor no puede estar vacío."
};

// Catálogo inicial: cuentas del caso PinoleroSoft S.A.
string[] catalogoInicial = { };

// ---------- ARREGLOS DEL PROGRAMA ----------
// Catálogo: cada cuenta es un arreglo { código, nombre, tipo, naturaleza }.
// totalCuentas indica cuántas posiciones del arreglo están ocupadas.
string[][] catalogo = new string[MAX_CUENTAS][];
int totalCuentas = 0;

// Respaldos del catálogo (funcionan como una pila: el último en entrar es el primero en salir)
string[][][] respaldos = new string[MAX_RESPALDOS][][];
int totalRespaldos = 0;

// Historial de cambios (funciona como una cola: si se llena, se borra el más antiguo)
string[] historial = new string[MAX_HISTORIAL];
int totalHistorial = 0;

// Período contable del caso (las fechas de los asientos deben estar dentro)
DateTime periodoInicio = new DateTime(2026, 10, 1);
DateTime periodoFin = new DateTime(2026, 10, 31);

string[] meses =
{
    "enero", "febrero", "marzo", "abril", "mayo", "junio",
    "julio", "agosto", "septiembre", "octubre", "noviembre", "diciembre"
};

// Números de los asientos registrados (sirve para "Deshacer último asiento").
// Se usa como pila: el último asiento registrado es el primero que se deshace.
int[] pilaAsientos = new int[MAX_PILA];
int totalPila = 0;

// ============================================================
//  PROGRAMA PRINCIPAL
// ============================================================

// Consola en UTF-8 y números con punto decimal (ejemplo: 1,234.56)
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// Crear los archivos si no existen y cargar el catálogo en memoria
InicializarArchivos();
CargarCatalogo();

if (totalCuentas == 0)
{
    Console.WriteLine("\nEl catálogo está vacío.");

    if (Confirmar("¿Desea cargar los datos del caso PinoleroSoft S.A.?"))
        CargarCasoPinolero(false);
}

string opcion;

do
{
    Console.Clear();
    Console.WriteLine("\n=== SISTEMA CONTABLE - PINOLEROSOFT S.A. ===\n");
    Console.WriteLine("--- Catálogo y registro ---");
    Console.WriteLine("1.  Administrar catálogo de cuentas");
    Console.WriteLine("2.  Registrar asiento contable");
    Console.WriteLine("3.  Deshacer último asiento");
    Console.WriteLine("\n--- Ciclo contable ---");
    Console.WriteLine("4.  Balance de saldos iniciales");
    Console.WriteLine("5.  Libro Diario");
    Console.WriteLine("6.  Libro Mayor (esquemas T)");
    Console.WriteLine("7.  Balanza de comprobación no ajustada");
    Console.WriteLine("8.  Balanza de comprobación ajustada");
    Console.WriteLine("9.  Generar asientos de cierre");
    Console.WriteLine("\n--- Estados financieros ---");
    Console.WriteLine("10. Estado de Resultados");
    Console.WriteLine("11. Estado de Situación Financiera (Balance General)");
    Console.WriteLine("12. Estado de Cambios en el Patrimonio");
    Console.WriteLine("13. Estado de Flujos de Efectivo");
    Console.WriteLine("14. Análisis financiero e indicadores");
    Console.WriteLine("\n--- Otros ---");
    Console.WriteLine("15. Cargar datos del caso PinoleroSoft S.A.");
    Console.WriteLine("0.  Salir");

    opcion = ValidarEntrada("\nSeleccione una opción: ");

    if (opcion == "ERROR")
    {
        Console.Write($"\n{mensajesError[0]}");
        Console.ReadKey();
        continue;
    }

    switch (opcion)
    {
        case "1":
            AdministrarCatalogo();
            break;
        case "2":
            RegistrarAsiento();
            break;
        case "3":
            DeshacerAsiento();
            break;
        case "4":
            MostrarBalanceInicial();
            break;
        case "5":
            MostrarLibroDiario();
            break;
        case "6":
            MostrarLibroMayor();
            break;
        case "7":
            MostrarBalanza("BALANZA DE COMPROBACIÓN NO AJUSTADA", NO_AJUSTADO);
            break;
        case "8":
            MostrarBalanza("BALANZA DE COMPROBACIÓN AJUSTADA", AJUSTADO);
            break;
        case "9":
            GenerarCierre();
            break;
        case "10":
            EstadoDeResultados();
            break;
        case "11":
            EstadoDeSituacionFinanciera();
            break;
        case "12":
            EstadoDeCambiosPatrimonio();
            break;
        case "13":
            EstadoFlujosEfectivo();
            break;
        case "14":
            MostrarAnalisisFinanciero();
            break;
        case "15":
            CargarCasoPinolero(true);
            break;
        case "0":
            Console.Write("\nPrograma finalizado.");
            break;
        default:
            OpcionNoValida(opcion);
            break;
    }

} while (opcion != "0");



// ============================================================
//  1. SUBMENÚ: ADMINISTRACIÓN DEL CATÁLOGO
// ============================================================
void AdministrarCatalogo()
{
    string opcionCatalogo;

    do
    {
        Console.Clear();
        Console.WriteLine("\n=== ADMINISTRACIÓN DEL CATÁLOGO ===\n");
        Console.WriteLine("1. Registrar cuenta");
        Console.WriteLine("2. Consultar todas las cuentas");
        Console.WriteLine("3. Buscar cuenta por código");
        Console.WriteLine("4. Modificar cuenta");
        Console.WriteLine("5. Eliminar cuenta");
        Console.WriteLine("6. Deshacer último cambio");
        Console.WriteLine("7. Ver historial de cambios");
        Console.WriteLine("8. Volver (Menu principal)");
        opcionCatalogo = ValidarEntrada("Seleccione una opción: ");

        if (opcionCatalogo == "ERROR")
        {
            Console.Write($"\n{mensajesError[0]}");
            Console.ReadKey();
            continue;
        }

        switch (opcionCatalogo)
        {
            case "1":
                RegistrarCuenta();
                break;
            case "2":
                ConsultarCuentas(false);
                break;
            case "3":
                BuscarCuenta();
                break;
            case "4":
                ModificarCuenta();
                break;
            case "5":
                EliminarCuenta();
                break;
            case "6":
                DeshacerCambio();
                break;
            case "7":
                MostrarHistorial();
                break;
            case "8":
                // Regresar al menu Principal.
                break;
            default:
                OpcionNoValida(opcionCatalogo);
                break;
        }

    } while (opcionCatalogo != "8");
}

void OpcionNoValida(string opcion)
{
    if (opcion.Trim() != "")
    {
        Console.Write("\nOpción no válida.");
        Console.ReadKey();
    }
}

// ============================================================
//  2. OPCIONES DEL SUBMENÚ
// ============================================================

// Opción 1: Registrar cuenta
void RegistrarCuenta()
{
    do
    {
        string tipo = SeleccionarTipoCuenta();
        if (tipo == "")
            return;

        Console.WriteLine($"\n(El código debe tener 4 dígitos y empezar con {DigitoDelGrupo(tipo)})");
        string codigo = ValidarEntrada("Código: ");

        if (codigo == "ERROR")
        {
            Console.Write($"\n{mensajesError[0]}");
            Console.ReadKey();
            continue;
        }

        string errorCodigo = ValidarCodigo(codigo, tipo, true);
        if (errorCodigo != "")
        {
            Console.Write($"\n{errorCodigo}");
            Console.ReadKey();
            continue;
        }

        string nombre = ValidarEntrada("Nombre: ");

        if (nombre == "ERROR")
        {
            Console.Write($"\n{mensajesError[0]}");
            Console.ReadKey();
            continue;
        }

        string errorNombre = ValidarNombre(nombre, "");
        if (errorNombre != "")
        {
            Console.WriteLine(errorNombre);
            Console.ReadKey();
            continue;
        }

        nombre = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(nombre.ToLower());

        if (totalCuentas >= MAX_CUENTAS)
        {
            Console.Write($"\nEl catálogo está lleno (máximo {MAX_CUENTAS} cuentas).");
            Console.ReadKey();
            return;
        }

        GuardarRespaldo();
        AgregarCuenta(new string[] { codigo, nombre, tipo, ObtenerNaturaleza(tipo) });
        OrdenarCatalogo();
        GuardarCatalogo();

        RegistrarHistorial($"Se registró la cuenta {codigo} - {nombre}");
        Console.Write("\nCuenta registrada correctamente.");
        Console.ReadKey();
    }
    while (true);
}

// Opción 2: Consultar todas las cuentas (también se usa desde el menú principal)
void ConsultarCuentas(bool sinPausa)
{
    Console.Clear();
    Console.WriteLine("\n=== CATÁLOGO DE CUENTAS ===\n");

    if (totalCuentas == 0)
    {
        Console.Write("No hay cuentas registradas.");

        if (!sinPausa)
        {
            Console.ReadKey();
        }

        return;
    }

    Console.WriteLine($"{"Código",-8}{"Nombre",-48}{"Tipo",-14}{"Naturaleza",-10}");
    Console.WriteLine(new string('-', 80));

    for (int indiceCuenta = 0; indiceCuenta < totalCuentas; indiceCuenta++)
    {
        string[] cuenta = catalogo[indiceCuenta];
        Console.WriteLine($"{cuenta[CODIGO],-8}{cuenta[NOMBRE],-48}{cuenta[TIPO],-14}{cuenta[NATURALEZA],-10}");
    }

    Console.WriteLine(new string('-', 80));
    Console.Write($"\nTotal de cuentas: {totalCuentas}");

    if (!sinPausa)
    {
        Console.ReadKey();
    }
}

// Opción 3: Buscar cuenta por código
void BuscarCuenta()
{
    do
    {
        Console.Clear();
        Console.WriteLine("\n=== BUSCAR CUENTAS ===\n");

        Console.WriteLine("Escriba (S) para regresar (ADMINISTRACIÓN DEL CATÁLOGO)");
        string codigo = ValidarEntrada("Ingrese el código a buscar: ");

        if (codigo == "ERROR")
        {
            Console.Write($"\n{mensajesError[0]}");
            Console.ReadKey();
            continue;
        }

        if (codigo.Trim().ToLower() == "s")
        {
            return;
        }

        int posicion = BuscarPosicion(codigo);

        if (posicion == -1)
        {
            Console.WriteLine("\nCuenta no encontrada.");
            Console.ReadKey();
            return;
        }

        string[] cuenta = catalogo[posicion];

        Console.Clear();
        Console.WriteLine("\n=== CUENTA ENCOTRADA ===\n");

        Console.WriteLine($"Código:     {cuenta[CODIGO]}");
        Console.WriteLine($"Nombre:     {cuenta[NOMBRE]}");
        Console.WriteLine($"Tipo:       {cuenta[TIPO]}");
        Console.WriteLine($"Naturaleza: {cuenta[NATURALEZA]}");

        Console.Write("\nPrecione cualquier tecla para regresar (BUSCAR CUENTAS)");
        Console.ReadKey();
    }
    while (true);
}

// Opción 4: Modificar cuenta (el código no se modifica porque identifica a la cuenta)
void ModificarCuenta()
{
    do
    {
        Console.Clear();
        Console.WriteLine("\n=== MODIFICAR CUENTAS ===\n");
        Console.WriteLine("Escriba (S) para regresar (ADMINISTRACIÓN DEL CATÁLOGO)");

        // --- Codigo ---
        string codigo = ValidarEntrada("Código de la cuenta a modificar : ");

        if (codigo.Trim().ToLower() == "s")
        {
            return;
        }

        if (codigo == "ERROR")
        {
            Console.Write($"\n{mensajesError[0]}");
            Console.ReadKey();
            continue;
        }

        int posicion = BuscarPosicion(codigo);

        if (posicion == -1)
        {
            Console.WriteLine("\nCuenta no encontrada.");
            Console.ReadKey();
            continue;
        }

        string[] cuenta = catalogo[posicion];

        // --- Nombre ---
        Console.WriteLine($"\nNombre actual: {cuenta[NOMBRE]}");
        string nombre = ValidarEntrada("Nuevo nombre: ");

        if (nombre.Trim().ToLower() == "s")
        {
            return;
        }

        if (nombre == "ERROR")
        {
            Console.Write($"\n{mensajesError[0]}");
            Console.ReadKey();
            continue;
        }

        string errorNombre = ValidarNombre(nombre, codigo);
        if (errorNombre != "")
        {
            Console.WriteLine(errorNombre);
            Console.ReadKey();
            continue;
        }

        // --- Tipo ---
        string tipo = cuenta[TIPO];
        Console.WriteLine($"\nTipo actual: {cuenta[TIPO]}");

        if (Confirmar("\n¿Desea cambiar el tipo?"))
        {
            tipo = SeleccionarTipoCuenta();
            if (tipo.Trim() == "")
                return;

            // El nuevo tipo debe seguir siendo coherente con el código de la cuenta
            string errorCodigo = ValidarCodigo(codigo, tipo, false);
            if (errorCodigo != "")
            {
                Console.Write(errorCodigo);
                Console.Write("\nPara cambiar de grupo, elimine la cuenta y regístrela con otro código.");
                Console.ReadKey();
                return;
            }
        }

        GuardarRespaldo();
        cuenta[NOMBRE] = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(nombre.ToLower()); ;
        cuenta[TIPO] = tipo;
        cuenta[NATURALEZA] = ObtenerNaturaleza(tipo);
        GuardarCatalogo();

        RegistrarHistorial($"Modificó la cuenta {codigo} - {nombre}");
        Console.Write("\nCuenta modificada correctamente.");
        Console.ReadKey();
    } while (true);
}

// Opción 5: Eliminar cuenta
void EliminarCuenta()
{
    do
    {
        Console.Clear();
        Console.WriteLine("\n=== ELIMINAR CUENTAS ===\n");
        Console.WriteLine("Escriba (S) para regresar (ADMINISTRACIÓN DEL CATÁLOGO)");

        string codigo = ValidarEntrada("\nCódigo de la cuenta a eliminar: ");

        if (codigo.Trim().ToLower() == "s")
        {
            return;
        }

        if (codigo == "ERROR")
        {
            Console.Write($"\n{mensajesError[0]}");
            Console.ReadKey();
            continue;
        }

        int posicion = BuscarPosicion(codigo);

        if (posicion == -1)
        {
            Console.Write("\nCuenta no encontrada.");
            Console.ReadKey();
            continue;
        }

        string[] cuenta = catalogo[posicion];

        if (TieneMovimientos(codigo))
        {
            Console.Write("\nNo se puede eliminar: la cuenta tiene movimientos registrados.");
            Console.ReadKey();
            continue;
        }

        Console.WriteLine($"\nCuenta: {cuenta[CODIGO]} - {cuenta[NOMBRE]}");

        if (!Confirmar("¿Confirma la eliminación?"))
        {
            Console.Write("\nEliminación cancelada.");
            Console.ReadKey();
            continue;
        }

        GuardarRespaldo();
        EliminarCuentaEn(posicion);
        GuardarCatalogo();

        RegistrarHistorial($"Se eliminó la cuenta {codigo} - {cuenta[NOMBRE]}");
        Console.Write("\nCuenta eliminada correctamente.");
        Console.ReadKey();
    }
    while (true);
}

// Opción 6: Deshacer último cambio (usa el arreglo de respaldos)
void DeshacerCambio()
{
    if (totalRespaldos == 0)
    {
        Console.WriteLine("\nNo hay cambios para deshacer.");
        Console.ReadKey();
        return;
    }

    // Se saca el último respaldo del arreglo y se restaura el catálogo
    totalRespaldos--;
    string[][] copia = respaldos[totalRespaldos];
    respaldos[totalRespaldos] = null;

    catalogo = new string[MAX_CUENTAS][];
    totalCuentas = copia.Length;

    for (int i = 0; i < totalCuentas; i++)
    {
        catalogo[i] = copia[i];
    }

    GuardarCatalogo();

    RegistrarHistorial("Deshizo el último cambio");
    Console.WriteLine("\nÚltimo cambio deshecho correctamente.");
    Console.ReadKey();
}

// Opción 7: Ver historial de cambios (usa el arreglo de historial)
void MostrarHistorial()
{
    Console.WriteLine($"\n=== HISTORIAL DE CAMBIOS (últimos {MAX_HISTORIAL}) ===\n");

    if (totalHistorial == 0)
    {
        Console.Write("Todavía no se han realizado cambios.");
        Console.ReadLine();
        return;
    }

    for (int i = 0; i < totalHistorial; i++)
    {
        Console.WriteLine("");
        Console.Write($"{i + 1}. {historial[i]}");
    }

    Console.ReadLine();
}


// ============================================================
//  3. REGLAS Y VALIDACIONES DEL CATÁLOGO
// ============================================================

// Deudoras: Activo, Costo y Gasto. El resto (incluido el Contraactivo) es Acreedora.
string ObtenerNaturaleza(string tipo)
{
    if (tipo == "Activo" || tipo == "Costo" || tipo == "Gasto")
    {
        return "Deudora";
    }

    return "Acreedora";
}

// Primer dígito que debe tener el código según el grupo:
// 1 Activos, 2 Pasivos, 3 Patrimonio, 4 Ingresos, 5 Costos y Gastos
char DigitoDelGrupo(string tipo)
{
    switch (tipo)
    {
        case "Activo":
        case "Contraactivo":
            return '1';
        case "Pasivo":
            return '2';
        case "Patrimonio":
            return '3';
        case "Ingreso":
            return '4';
        default:
            return '5'; // Costo y Gasto
    }
}

// Devuelve "" si el código es válido, o el mensaje de error.
string ValidarCodigo(string codigo, string tipo, bool verificarDuplicado)
{
    if (codigo.Length != 4)
        return "\nEl código debe tener exactamente 4 dígitos.";

    foreach (char letra in codigo)
    {
        if (letra < '0' || letra > '9')
            return "\nEl código solo puede contener números.";
    }

    if (codigo[0] != DigitoDelGrupo(tipo))
        return $"Una cuenta de tipo {tipo} debe iniciar con {DigitoDelGrupo(tipo)}.";

    if (verificarDuplicado && BuscarPosicion(codigo) != -1)
        return "\nEl código ya existe.";

    return "";
}

// Devuelve "" si el nombre es válido, o el mensaje de error.
// codigoPropio sirve al modificar: permite conservar el nombre de la misma cuenta.
string ValidarNombre(string nombre, string codigoPropio)
{
    if (nombre.Contains(','))
        return "El nombre no puede contener comas (se usan como separador del CSV).";

    if (nombre.Length > 45)
        return "El nombre es demasiado largo (máximo 45 caracteres).";

    for (int indiceCuenta = 0; indiceCuenta < totalCuentas; indiceCuenta++)
    {
        string[] cuenta = catalogo[indiceCuenta];
        bool mismoNombre = string.Equals(cuenta[NOMBRE], nombre,
            StringComparison.OrdinalIgnoreCase);

        if (mismoNombre && cuenta[CODIGO] != codigoPropio)
            return $"Ya existe una cuenta con ese nombre ({cuenta[CODIGO]}).";
    }

    return "";
}

// Devuelve true si la cuenta aparece en algún asiento del Libro Diario.
bool TieneMovimientos(string codigo)
{
    foreach (string[] mov in LeerMovimientos())
    {
        if (mov[M_CODIGO] == codigo)
            return true;
    }

    return false;
}

string ValidarEntrada(string mensaje)
{
    Console.Write(mensaje);
    string value = (Console.ReadLine() ?? string.Empty).Trim();

    if (string.IsNullOrWhiteSpace(value))
    {
        return "ERROR";
    }
    else
    {
        return value;
    }
}

// Repite la pregunta hasta que la respuesta sea S o N.
bool Confirmar(string mensaje)
{
    while (true)
    {
        string respuesta = ValidarEntrada(mensaje + " (S/N): ").ToUpper();

        if (respuesta == "S")
            return true;

        if (respuesta == "N")
            return false;

        Console.WriteLine("\nRespuesta no válida. Escriba S o N.");
    }
}

// Devuelve el tipo elegido, o "" si la opción no es válida.
string SeleccionarTipoCuenta()
{
    do
    {
        Console.Clear();
        Console.WriteLine("\n=== REGISTRAR CUENTA ===\n");
        Console.WriteLine("Tipo de cuenta:");

        // Mostrar los tipos de cuenta en una lista.
        for (int i = 0; i < tipos.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {tipos[i]}");
        }

        string entrada = ValidarEntrada("Seleccione: ");

        if (int.TryParse(entrada, out int numero) && numero >= 1 && numero <= tipos.Length)
        {
            if (entrada.Trim() == "8")
            {
                return "";
            }

            return tipos[numero - 1];
        }
        else if (entrada == "ERROR")
        {
            Console.Write($"\n{mensajesError[0]}");
            Console.ReadKey();
        }
        else
        {
            Console.Write("\nTipo no válido.");
            Console.ReadKey();
        }
    }
    while (true);
}

// ============================================================
//  5. MANEJO DEL CATÁLOGO Y DEL ARCHIVO
// ============================================================

// Crea cuentas.csv y movimientos.csv si todavía no existen.
void InicializarArchivos()
{
    Directory.CreateDirectory(carpetaDatos);

    if (!File.Exists(movimiento))
    {
        File.WriteAllText(movimiento, "");
    }

    if (!File.Exists(archivoCuentas))
    {
        File.WriteAllLines(archivoCuentas, catalogoInicial);
        Console.WriteLine("Catálogo inicial creado.");
    }
}

// Lee el archivo y llena el arreglo del catálogo.
void CargarCatalogo()
{
    catalogo = new string[MAX_CUENTAS][];
    totalCuentas = 0;

    foreach (string linea in File.ReadAllLines(archivoCuentas))
    {
        string[] datos = linea.Split(';');

        if (datos.Length == 4 && totalCuentas < MAX_CUENTAS)
        {
            catalogo[totalCuentas] = datos;
            totalCuentas++;
        }
    }

    OrdenarCatalogo();
}

// Escribe todo el catálogo en el archivo (usa un temporal para no perder datos si algo falla).
void GuardarCatalogo()
{
    string temporal = archivoCuentas + ".tmp";

    using (StreamWriter escritor = new StreamWriter(temporal, false))
    {
        for (int i = 0; i < totalCuentas; i++)
        {
            escritor.WriteLine(string.Join(";", catalogo[i]));
        }
    }

    File.Move(temporal, archivoCuentas, true);
}

// Ordena el catálogo por código.
void OrdenarCatalogo()
{
    // Ordenamiento por inserción según el código de la cuenta
    for (int i = 1; i < totalCuentas; i++)
    {
        string[] actual = catalogo[i];
        int j = i - 1;

        while (j >= 0 && string.CompareOrdinal(catalogo[j][CODIGO], actual[CODIGO]) > 0)
        {
            catalogo[j + 1] = catalogo[j];
            j--;
        }

        catalogo[j + 1] = actual;
    }
}

// Devuelve la posición de la cuenta en el arreglo, o -1 si no existe.
int BuscarPosicion(string codigo)
{
    for (int i = 0; i < totalCuentas; i++)
    {
        if (catalogo[i][CODIGO] == codigo)
        {
            return i;
        }
    }

    return -1;
}

// Agrega una cuenta al final del arreglo del catálogo.
void AgregarCuenta(string[] cuenta)
{
    catalogo[totalCuentas] = cuenta;
    totalCuentas++;
}

// Elimina la cuenta de esa posición moviendo las siguientes un lugar a la izquierda.
void EliminarCuentaEn(int posicion)
{
    for (int i = posicion; i < totalCuentas - 1; i++)
    {
        catalogo[i] = catalogo[i + 1];
    }

    catalogo[totalCuentas - 1] = null;
    totalCuentas--;
}

// Guarda una copia del catálogo en el arreglo de respaldos antes de modificarlo.
void GuardarRespaldo()
{
    // Si el arreglo está lleno, se descarta el respaldo más antiguo
    if (totalRespaldos == MAX_RESPALDOS)
    {
        for (int i = 0; i < MAX_RESPALDOS - 1; i++)
        {
            respaldos[i] = respaldos[i + 1];
        }

        totalRespaldos--;
    }

    string[][] copia = new string[totalCuentas][];

    for (int i = 0; i < totalCuentas; i++)
    {
        copia[i] = (string[])catalogo[i].Clone();
    }

    respaldos[totalRespaldos] = copia;
    totalRespaldos++;
}

// Agrega una línea al historial. Si el arreglo se llena, elimina la más antigua.
void RegistrarHistorial(string accion)
{
    // Si el arreglo está lleno, se elimina la línea más antigua (la primera)
    if (totalHistorial == MAX_HISTORIAL)
    {
        for (int i = 0; i < MAX_HISTORIAL - 1; i++)
        {
            historial[i] = historial[i + 1];
        }

        totalHistorial--;
    }

    historial[totalHistorial] = $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}] {accion}";
    totalHistorial++;
}

// ============================================================
//  4. ASIENTOS CONTABLES (PARTIDA DOBLE)
//     Reemplaza al RegistrarMovimiento anterior: ahora un asiento
//     tiene varias líneas y solo se guarda si Debe = Haber.
// ============================================================

// Submenú: elegir qué tipo de asiento se va a registrar
void RegistrarAsiento()
{
    do
    {
        Console.Clear();
        Console.WriteLine("\n=== REGISTRAR ASIENTO CONTABLE ===\n");
        Console.WriteLine("Tipo de asiento:");
        Console.WriteLine("1. Apertura (saldos iniciales)");
        Console.WriteLine("2. Normal (operaciones del período)");
        Console.WriteLine("3. Ajuste (fin de período)");
        Console.WriteLine("4. Volver (Menu principal)");

        string opcionTipo = ValidarEntrada("Seleccione una opción: ");

        if (opcionTipo == "ERROR")
        {
            Console.Write($"\n{mensajesError[0]}");
            Console.ReadKey();
            continue;
        }

        if (opcionTipo == "4")
            return;

        if (opcionTipo == "1")
            CapturarAsiento(APERTURA);
        else if (opcionTipo == "2")
            CapturarAsiento(NORMAL);
        else if (opcionTipo == "3")
            CapturarAsiento(AJUSTE);
        else
            OpcionNoValida(opcionTipo);

    } while (true);
}

// Pide fecha, glosa y las líneas del asiento. Solo guarda si Debe = Haber.
void CapturarAsiento(string tipoAsiento)
{
    Console.Clear();
    Console.WriteLine($"\n=== NUEVO ASIENTO ({NombreTipoAsiento(tipoAsiento).ToUpper()}) ===\n");
    Console.WriteLine($"Período contable: {periodoInicio:dd/MM/yyyy} al {periodoFin:dd/MM/yyyy}");
    Console.WriteLine("Escriba (S) en cualquier momento para cancelar el asiento.\n");

    // --- Fecha ---
    DateTime fecha = periodoInicio;

    while (true)
    {
        string textoFecha = ValidarEntrada("Fecha (dd/mm/aaaa): ");

        if (textoFecha.ToLower() == "s")
            return;

        if (textoFecha == "ERROR")
        {
            Console.WriteLine(mensajesError[0]);
            continue;
        }

        if (!DateTime.TryParseExact(textoFecha, "d/M/yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out fecha))
        {
            Console.WriteLine("Fecha no válida. Use el formato dd/mm/aaaa.");
            continue;
        }

        if (fecha < periodoInicio || fecha > periodoFin)
        {
            Console.WriteLine($"La fecha debe estar dentro del período ({periodoInicio:dd/MM/yyyy} al {periodoFin:dd/MM/yyyy}).");
            continue;
        }

        break;
    }

    // --- Glosa ---
    string glosa = "";

    while (true)
    {
        glosa = ValidarEntrada("Glosa (descripción del asiento): ");

        if (glosa.ToLower() == "s")
            return;

        if (glosa == "ERROR")
        {
            Console.WriteLine(mensajesError[0]);
            continue;
        }

        if (glosa.Contains(','))
        {
            Console.WriteLine("La glosa no puede contener comas (se usan como separador del CSV).");
            continue;
        }

        break;
    }

    // --- Líneas del asiento ---
    // Cada línea es un arreglo: { código, debe, haber, cliente }
    string[][] lineas = new string[MAX_LINEAS][];
    int totalLineas = 0;
    decimal totalDebe = 0;
    decimal totalHaber = 0;

    while (true)
    {
        ConsultarCuentas(true);

        Console.WriteLine("\n\n--- ASIENTO EN CAPTURA ---");
        Console.WriteLine($"Fecha: {fecha:dd/MM/yyyy}  |  Tipo: {NombreTipoAsiento(tipoAsiento)}  |  Glosa: {glosa}");
        MostrarLineasCapturadas(lineas, totalLineas, totalDebe, totalHaber);

        Console.WriteLine("\nEscriba (S) para cancelar el asiento o (D) para quitar la última línea.");
        string codigo = ValidarEntrada("Código de la cuenta: ");

        if (codigo == "ERROR")
        {
            Console.Write($"\n{mensajesError[0]}");
            Console.ReadKey();
            continue;
        }

        if (codigo.ToLower() == "s")
            return;

        if (codigo.ToLower() == "d")
        {
            if (totalLineas > 0)
            {
                string[] ultima = lineas[totalLineas - 1];
                totalDebe -= Monto(ultima[1]);
                totalHaber -= Monto(ultima[2]);
                lineas[totalLineas - 1] = null;
                totalLineas--;
            }
            continue;
        }

        int posicion = BuscarPosicion(codigo);

        if (posicion == -1)
        {
            Console.Write("\nCuenta no encontrada.");
            Console.ReadKey();
            continue;
        }

        string[] cuenta = catalogo[posicion];
        Console.WriteLine($"\nCuenta: {cuenta[CODIGO]} - {cuenta[NOMBRE]} ({cuenta[NATURALEZA]})");

        string lado = SeleccionarLado();
        if (lado == "S")
            return;

        decimal monto = LeerMonto("Monto: C$ ");
        if (monto == -1)
            return;

        // El cliente se pide solo en cuentas de ingreso y en Clientes
        string cliente = "";
        if (cuenta[TIPO] == "Ingreso" || cuenta[CODIGO] == COD_CLIENTES)
        {
            Console.Write("Cliente (Enter para omitir): ");
            cliente = (Console.ReadLine() ?? string.Empty).Trim().Replace(",", " ");
        }

        if (totalLineas >= MAX_LINEAS)
        {
            Console.Write("\nEl asiento ya tiene el máximo de líneas permitido.");
            Console.ReadKey();
            continue;
        }

        if (lado == "D")
        {
            lineas[totalLineas] = new string[] { codigo, Texto(monto), Texto(0), cliente };
            totalLineas++;
            totalDebe += monto;
        }
        else
        {
            lineas[totalLineas] = new string[] { codigo, Texto(0), Texto(monto), cliente };
            totalLineas++;
            totalHaber += monto;
        }

        // Partida doble: solo se puede guardar cuando Debe = Haber
        if (totalLineas >= 2 && totalDebe == totalHaber)
        {
            Console.WriteLine();
            MostrarLineasCapturadas(lineas, totalLineas, totalDebe, totalHaber);

            if (Confirmar("\nEl asiento cuadra (Debe = Haber). ¿Desea guardarlo?"))
            {
                int numero = SiguienteNumeroAsiento();
                GuardarAsiento(numero, fecha, glosa, tipoAsiento, CopiarArreglo(lineas, totalLineas));
                AgregarAPila(numero);

                RegistrarHistorial($"Registró el asiento #{numero} ({NombreTipoAsiento(tipoAsiento)}) - {glosa}");
                Console.Write($"\nAsiento #{numero} registrado correctamente.");
                Console.ReadKey();
                return;
            }
        }
        else
        {
            string faltante = totalDebe > totalHaber ? "Haber" : "Debe";
            Console.Write($"\nEl asiento no cuadra todavía: faltan C$ {Math.Abs(totalDebe - totalHaber):N2} en el {faltante}.");
            Console.ReadKey();
        }
    }
}

// Muestra las líneas que lleva el asiento en captura
void MostrarLineasCapturadas(string[][] lineas, int totalLineas, decimal totalDebe, decimal totalHaber)
{
    Console.WriteLine();
    Console.WriteLine($"{"Código",-8}{"Cuenta",-46}{"Debe",13}{"Haber",13}");
    Console.WriteLine(new string('-', 80));

    for (int i = 0; i < totalLineas; i++)
    {
        string[] linea = lineas[i];
        string debe = MostrarMonto(linea[1]);
        string haber = MostrarMonto(linea[2]);
        Console.WriteLine($"{linea[0],-8}{NombreCuenta(linea[0]),-46}{debe,13}{haber,13}");
    }

    Console.WriteLine(new string('-', 80));
    Console.WriteLine($"{"TOTALES",-54}{totalDebe.ToString("N2"),13}{totalHaber.ToString("N2"),13}");
}

// Devuelve "D" (Debe), "H" (Haber) o "S" (cancelar)
string SeleccionarLado()
{
    while (true)
    {
        Console.WriteLine("\n1. Debe");
        Console.WriteLine("2. Haber");
        string entrada = ValidarEntrada("Seleccione: ");

        if (entrada == "1")
            return "D";

        if (entrada == "2")
            return "H";

        if (entrada.ToLower() == "s")
            return "S";

        Console.WriteLine("Opción no válida.");
    }
}

// Pide un monto mayor que cero. Devuelve -1 si la persona escribe S.
decimal LeerMonto(string mensaje)
{
    while (true)
    {
        string entrada = ValidarEntrada(mensaje);

        if (entrada.ToLower() == "s")
            return -1;

        if (entrada == "ERROR")
        {
            Console.WriteLine(mensajesError[0]);
            continue;
        }

        if (decimal.TryParse(entrada, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal valor) && valor > 0)
            return Math.Round(valor, 2);

        Console.WriteLine("Monto no válido. Escriba un número mayor que cero (ejemplo: 2301.29).");
    }
}

// Opción 3 del menú: deshacer el último asiento registrado (usa el arreglo pilaAsientos)
void DeshacerAsiento()
{
    Console.Clear();
    Console.WriteLine("\n=== DESHACER ÚLTIMO ASIENTO ===\n");

    if (totalPila == 0)
    {
        Console.Write("No hay asientos registrados en esta sesión para deshacer.");
        Console.ReadKey();
        return;
    }

    int numero = pilaAsientos[totalPila - 1];
    string[][] movs = LeerMovimientos();
    bool encontrado = false;

    foreach (string[] mov in movs)
    {
        if (mov[M_NRO] == numero.ToString())
        {
            if (!encontrado)
            {
                Console.WriteLine($"Asiento N° {numero}  |  {Fecha(mov[M_FECHA])}  |  {NombreTipoAsiento(mov[M_TIPO])}");
                Console.WriteLine($"Glosa: {mov[M_GLOSA]}\n");
                encontrado = true;
            }

            Console.WriteLine($"{mov[M_CODIGO],-8}{NombreCuenta(mov[M_CODIGO]),-46}{MostrarMonto(mov[M_DEBE]),13}{MostrarMonto(mov[M_HABER]),13}");
        }
    }

    if (!encontrado)
    {
        totalPila--;
        Console.Write("El asiento ya no existe en el archivo.");
        Console.ReadKey();
        return;
    }

    if (!Confirmar($"\n¿Eliminar el asiento #{numero}?"))
        return;

    totalPila--;
    BorrarAsiento(numero);

    RegistrarHistorial($"Eliminó el asiento #{numero}");
    Console.Write("\nAsiento eliminado correctamente.");
    Console.ReadKey();
}

// ============================================================
//  5. LIBRO DIARIO, LIBRO MAYOR Y BALANZAS
// ============================================================

// Libro Diario: todos los asientos en orden cronológico
void MostrarLibroDiario()
{
    Console.Clear();
    Console.WriteLine("\n=== LIBRO DIARIO ===\n");

    string[][] movs = OrdenarAsientos(LeerMovimientos());

    if (movs.Length == 0)
    {
        Console.Write("No hay asientos registrados.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine($"{"Código",-8}{"Cuenta",-46}{"Debe",13}{"Haber",13}");
    Console.WriteLine(new string('=', 80));

    int asientoActual = -1;
    decimal sumaDebe = 0;
    decimal sumaHaber = 0;

    foreach (string[] mov in movs)
    {
        int.TryParse(mov[M_NRO], out int numero);

        if (numero != asientoActual)
        {
            asientoActual = numero;
            Console.WriteLine();
            Console.WriteLine($"Asiento N° {numero}  |  Fecha: {Fecha(mov[M_FECHA])}  |  Tipo: {NombreTipoAsiento(mov[M_TIPO])}");
            Console.WriteLine($"Glosa: {mov[M_GLOSA]}");
            Console.WriteLine(new string('-', 80));
        }

        Console.WriteLine($"{mov[M_CODIGO],-8}{NombreCuenta(mov[M_CODIGO]),-46}{MostrarMonto(mov[M_DEBE]),13}{MostrarMonto(mov[M_HABER]),13}");

        sumaDebe += Monto(mov[M_DEBE]);
        sumaHaber += Monto(mov[M_HABER]);
    }

    Console.WriteLine();
    Console.WriteLine(new string('=', 80));
    Console.WriteLine($"{"TOTALES DEL DIARIO",-54}{sumaDebe.ToString("N2"),13}{sumaHaber.ToString("N2"),13}");
    Console.WriteLine(new string('=', 80));

    Console.Write("\nPresione cualquier tecla para regresar al menú.");
    Console.ReadKey();
}

// Libro Mayor: esquemas T con cada movimiento de la cuenta
void MostrarLibroMayor()
{
    do
    {
        Console.Clear();
        Console.WriteLine("\n=== LIBRO MAYOR (ESQUEMAS T) ===\n");
        Console.WriteLine("Escriba (S) para regresar al menú principal");
        Console.WriteLine("Escriba (T) para ver todas las cuentas con movimientos");
        string codigo = ValidarEntrada("Código de la cuenta: ");

        if (codigo == "ERROR")
        {
            Console.Write($"\n{mensajesError[0]}");
            Console.ReadKey();
            continue;
        }

        if (codigo.ToLower() == "s")
            return;

        string[][] movs = OrdenarAsientos(LeerMovimientos());

        Console.Clear();
        Console.WriteLine("\n=== LIBRO MAYOR (ESQUEMAS T) ===");
        Console.WriteLine("(A = Apertura, N = Normal, J = Ajuste, C = Cierre)");

        if (codigo.ToLower() == "t")
        {
            for (int indiceCuenta = 0; indiceCuenta < totalCuentas; indiceCuenta++)
            {
                string[] cuenta = catalogo[indiceCuenta];
                MostrarEsquemaT(cuenta, movs);
            }
        }
        else
        {
            int posicion = BuscarPosicion(codigo);

            if (posicion == -1)
            {
                Console.Write("\nCuenta no encontrada.");
                Console.ReadKey();
                continue;
            }

            if (!MostrarEsquemaT(catalogo[posicion], movs))
                Console.WriteLine("\nLa cuenta no tiene movimientos.");
        }

        Console.Write("\nPresione cualquier tecla para regresar (LIBRO MAYOR)");
        Console.ReadKey();

    } while (true);
}

// Dibuja el esquema T de una cuenta. Devuelve false si no tiene movimientos.
bool MostrarEsquemaT(string[] cuenta, string[][] movs)
{
    string[] izquierda = new string[movs.Length];
    string[] derecha = new string[movs.Length];
    int totalIzquierda = 0;
    int totalDerecha = 0;
    decimal totalDebe = 0;
    decimal totalHaber = 0;

    foreach (string[] mov in movs)
    {
        if (mov[M_CODIGO] != cuenta[CODIGO])
            continue;

        decimal debe = Monto(mov[M_DEBE]);
        decimal haber = Monto(mov[M_HABER]);
        string datos = $"{FechaCorta(mov[M_FECHA])} #{mov[M_NRO],-3}{mov[M_TIPO],2}";

        if (debe != 0)
        {
            izquierda[totalIzquierda] = $"{datos}{debe.ToString("N2"),13}";
            totalIzquierda++;
            totalDebe += debe;
        }

        if (haber != 0)
        {
            derecha[totalDerecha] = $"{datos}{haber.ToString("N2"),13}";
            totalDerecha++;
            totalHaber += haber;
        }
    }

    if (totalIzquierda == 0 && totalDerecha == 0)
        return false;

    Console.WriteLine();
    Console.WriteLine($"Cuenta: {cuenta[CODIGO]} - {cuenta[NOMBRE]}  ({cuenta[NATURALEZA]})");
    Console.WriteLine($"{"DEBE",-38}|{"HABER",-38}");
    Console.WriteLine(new string('-', 38) + "+" + new string('-', 38));

    int filas = Math.Max(totalIzquierda, totalDerecha);

    for (int i = 0; i < filas; i++)
    {
        string izq = i < totalIzquierda ? izquierda[i] : "";
        string der = i < totalDerecha ? derecha[i] : "";
        Console.WriteLine($"{izq,-38}|{der,-38}");
    }

    Console.WriteLine(new string('-', 38) + "+" + new string('-', 38));
    string totalIzq = "Total: " + totalDebe.ToString("N2");
    string totalDer = "Total: " + totalHaber.ToString("N2");
    Console.WriteLine($"{totalIzq,-38}|{totalDer,-38}");

    if (cuenta[NATURALEZA] == "Deudora")
        Console.WriteLine($"Saldo deudor: C$ {(totalDebe - totalHaber).ToString("N2")}");
    else
        Console.WriteLine($"Saldo acreedor: C$ {(totalHaber - totalDebe).ToString("N2")}");

    return true;
}

// Balanza de comprobación. "incluir" decide qué asientos entran
// (AN = no ajustada, ANJ = ajustada, ANJC = posterior al cierre).
void MostrarBalanza(string titulo, string incluir)
{
    Console.Clear();
    Console.WriteLine($"\n=== {titulo} ===\n");
    Console.WriteLine(EMPRESA);
    Console.WriteLine($"Al {FechaLarga(periodoFin)}\n");

    string[][] movs = LeerMovimientos();

    Console.WriteLine($"{"Código",-8}{"Cuenta",-46}{"Debe",13}{"Haber",13}");
    Console.WriteLine(new string('-', 80));

    decimal totalDebe = 0;
    decimal totalHaber = 0;
    bool hayCuentas = false;

    for (int indiceCuenta = 0; indiceCuenta < totalCuentas; indiceCuenta++)
    {
        string[] cuenta = catalogo[indiceCuenta];
        decimal debe = SumarColumna(cuenta[CODIGO], movs, incluir, M_DEBE);
        decimal haber = SumarColumna(cuenta[CODIGO], movs, incluir, M_HABER);

        if (debe == 0 && haber == 0)
            continue;

        hayCuentas = true;
        decimal neto = debe - haber;
        string colDebe = "";
        string colHaber = "";

        if (neto >= 0)
        {
            colDebe = neto.ToString("N2");
            totalDebe += neto;
        }
        else
        {
            colHaber = (-neto).ToString("N2");
            totalHaber += -neto;
        }

        Console.WriteLine($"{cuenta[CODIGO],-8}{cuenta[NOMBRE],-46}{colDebe,13}{colHaber,13}");
    }

    if (!hayCuentas)
    {
        Console.WriteLine("No hay asientos registrados.");
    }
    else
    {
        Console.WriteLine(new string('=', 80));
        Console.WriteLine($"{"TOTALES",-54}{totalDebe.ToString("N2"),13}{totalHaber.ToString("N2"),13}");
        Console.WriteLine(new string('=', 80));

        if (totalDebe == totalHaber)
            Console.WriteLine("\nLa balanza está cuadrada: Debe = Haber.");
        else
            Console.WriteLine($"\nLA BALANZA NO CUADRA. Diferencia: C$ {Math.Abs(totalDebe - totalHaber):N2}");
    }

    Console.Write("\nPresione cualquier tecla para regresar al menú.");
    Console.ReadKey();
}

// Balance de saldos iniciales (solo asientos de apertura)
void MostrarBalanceInicial()
{
    Console.Clear();
    EncabezadoEstado("BALANCE DE SALDOS INICIALES", "Al inicio del período: " + FechaLarga(periodoInicio));

    string[][] movs = LeerMovimientos();

    Console.WriteLine($"{"Código",-8}{"Cuenta",-46}{"Monto",16}");
    Console.WriteLine(new string('-', ANCHO));

    decimal activos = MostrarSeccion("ACTIVOS", "Activo", movs, SOLO_APERTURA, false);
    decimal contra = MostrarSeccion("(-) CONTRAACTIVOS", "Contraactivo", movs, SOLO_APERTURA, false);
    decimal pasivos = MostrarSeccion("PASIVOS", "Pasivo", movs, SOLO_APERTURA, false);
    decimal patrimonio = MostrarSeccion("PATRIMONIO", "Patrimonio", movs, SOLO_APERTURA, false);

    decimal totalActivos = activos - contra;

    if (totalActivos == 0 && pasivos == 0 && patrimonio == 0)
    {
        Console.WriteLine("No hay asiento de apertura registrado.");
    }
    else
    {
        Console.WriteLine($"Comprobación: Activo C$ {totalActivos:N2} = Pasivo C$ {pasivos:N2} + Patrimonio C$ {patrimonio:N2}");

        if (totalActivos == pasivos + patrimonio)
            Console.WriteLine("La ecuación contable está equilibrada.");
        else
            Console.WriteLine("AVISO: la ecuación contable NO está equilibrada.");
    }

    Console.Write("\nPresione cualquier tecla para regresar al menú.");
    Console.ReadKey();
}

// ============================================================
//  6. ASIENTOS DE CIERRE
// ============================================================

// Cierra ingresos, costos y gastos contra Resumen de resultados
// y traslada la utilidad (o pérdida) a Utilidad del ejercicio.
void GenerarCierre()
{
    Console.Clear();
    Console.WriteLine("\n=== ASIENTOS DE CIERRE ===\n");

    string[][] movs = LeerMovimientos();

    if (movs.Length == 0)
    {
        Console.Write("No hay asientos registrados.");
        Console.ReadKey();
        return;
    }

    bool hayAjustes = false;
    bool hayCierre = false;

    foreach (string[] mov in movs)
    {
        if (mov[M_TIPO] == AJUSTE)
            hayAjustes = true;

        if (mov[M_TIPO] == CIERRE)
            hayCierre = true;
    }

    if (!hayAjustes && !Confirmar("No hay asientos de ajuste registrados. ¿Desea cerrar de todos modos?"))
        return;

    if (hayCierre && !Confirmar("Ya existen asientos de cierre. ¿Desea reemplazarlos?"))
        return;

    AsegurarCuentasDeCierre();

    // Se quitan los cierres anteriores (si había) para generarlos de nuevo
    string[][] sinCierre = new string[movs.Length][];
    int totalSinCierre = 0;

    foreach (string[] mov in movs)
    {
        if (mov[M_TIPO] != CIERRE)
        {
            sinCierre[totalSinCierre] = mov;
            totalSinCierre++;
        }
    }

    movs = CopiarArreglo(sinCierre, totalSinCierre);
    GuardarMovimientos(movs);

    int numero = SiguienteNumeroAsiento();
    DateTime fechaCierre = periodoFin;
    decimal utilidad = CalcularUtilidad(movs, AJUSTADO);

    // Asiento 1: cerrar los ingresos
    string[][] lineas = new string[MAX_LINEAS][];
    int totalLineas = AgregarLineasDeCierre("Ingreso", movs, lineas, 0);

    if (totalLineas > 0)
    {
        totalLineas = AgregarLineaResumen(lineas, totalLineas);
        GuardarAsiento(numero, fechaCierre, "Cierre de ingresos contra Resumen de resultados", CIERRE, CopiarArreglo(lineas, totalLineas));
        numero++;
    }

    // Asiento 2: cerrar los costos y gastos
    lineas = new string[MAX_LINEAS][];
    totalLineas = AgregarLineasDeCierre("Costo", movs, lineas, 0);
    totalLineas = AgregarLineasDeCierre("Gasto", movs, lineas, totalLineas);

    if (totalLineas > 0)
    {
        totalLineas = AgregarLineaResumen(lineas, totalLineas);
        GuardarAsiento(numero, fechaCierre, "Cierre de costos y gastos contra Resumen de resultados", CIERRE, CopiarArreglo(lineas, totalLineas));
        numero++;
    }

    // Asiento 3: cerrar el Resumen de resultados contra Utilidad del ejercicio
    if (utilidad != 0)
    {
        string[][] lineasUtilidad;

        if (utilidad > 0)
        {
            lineasUtilidad = new string[][]
            {
                new string[] { COD_RESUMEN, Texto(utilidad), Texto(0), "" },
                new string[] { COD_UTILIDAD, Texto(0), Texto(utilidad), "" }
            };
        }
        else
        {
            lineasUtilidad = new string[][]
            {
                new string[] { COD_UTILIDAD, Texto(-utilidad), Texto(0), "" },
                new string[] { COD_RESUMEN, Texto(0), Texto(-utilidad), "" }
            };
        }

        GuardarAsiento(numero, fechaCierre, "Cierre de Resumen de resultados a Utilidad del ejercicio", CIERRE, lineasUtilidad);
    }

    RegistrarHistorial("Generó los asientos de cierre");

    string etiqueta = utilidad >= 0 ? "Utilidad neta" : "Pérdida neta";
    Console.WriteLine("Asientos de cierre generados correctamente.");
    Console.WriteLine($"{etiqueta} del período: C$ {utilidad:N2}");
    Console.WriteLine("Puede verlos en el Libro Diario.");

    if (Confirmar("\n¿Desea ver la balanza posterior al cierre?"))
        MostrarBalanza("BALANZA DE COMPROBACIÓN POSTERIOR AL CIERRE", TODOS);
}

// Agrega al asiento una línea por cada cuenta del tipo indicado que tenga saldo.
// Devuelve la nueva cantidad de líneas del asiento.
int AgregarLineasDeCierre(string tipo, string[][] movs, string[][] lineas, int cantidad)
{
    for (int i = 0; i < totalCuentas; i++)
    {
        string[] cuenta = catalogo[i];

        if (cuenta[TIPO] != tipo)
            continue;

        decimal neto = SumarColumna(cuenta[CODIGO], movs, AJUSTADO, M_DEBE)
                     - SumarColumna(cuenta[CODIGO], movs, AJUSTADO, M_HABER);

        if (neto > 0)
        {
            // Saldo deudor: se cierra con un Haber
            lineas[cantidad] = new string[] { cuenta[CODIGO], Texto(0), Texto(neto), "" };
            cantidad++;
        }
        else if (neto < 0)
        {
            // Saldo acreedor: se cierra con un Debe
            lineas[cantidad] = new string[] { cuenta[CODIGO], Texto(-neto), Texto(0), "" };
            cantidad++;
        }
    }

    return cantidad;
}

// Agrega la línea de Resumen de resultados que hace cuadrar el asiento.
// Devuelve la nueva cantidad de líneas.
int AgregarLineaResumen(string[][] lineas, int cantidad)
{
    // Diferencia entre lo que ya está en Debe y en Haber
    decimal diferencia = 0;

    for (int i = 0; i < cantidad; i++)
    {
        diferencia += Monto(lineas[i][1]) - Monto(lineas[i][2]);
    }

    if (diferencia > 0)
    {
        // Sobra Debe: Resumen de resultados va al Haber (al final)
        lineas[cantidad] = new string[] { COD_RESUMEN, Texto(0), Texto(diferencia), "" };
        return cantidad + 1;
    }

    if (diferencia < 0)
    {
        // Sobra Haber: Resumen de resultados va al Debe (se coloca de primero)
        for (int i = cantidad; i > 0; i--)
        {
            lineas[i] = lineas[i - 1];
        }

        lineas[0] = new string[] { COD_RESUMEN, Texto(-diferencia), Texto(0), "" };
        return cantidad + 1;
    }

    return cantidad;
}

// Si el catálogo no tiene las cuentas que usa el cierre, las crea.
void AsegurarCuentasDeCierre()
{
    bool cambio = false;

    if (BuscarPosicion(COD_RESUMEN) == -1 && totalCuentas < MAX_CUENTAS)
    {
        AgregarCuenta(new string[] { COD_RESUMEN, "Resumen de resultados", "Patrimonio", ObtenerNaturaleza("Patrimonio") });
        cambio = true;
    }

    if (BuscarPosicion(COD_UTILIDAD) == -1 && totalCuentas < MAX_CUENTAS)
    {
        AgregarCuenta(new string[] { COD_UTILIDAD, "Utilidad del ejercicio", "Patrimonio", ObtenerNaturaleza("Patrimonio") });
        cambio = true;
    }

    if (cambio)
    {
        OrdenarCatalogo();
        GuardarCatalogo();
        Console.WriteLine("Se agregaron al catálogo las cuentas Resumen de resultados y Utilidad del ejercicio.\n");
    }
}

// ============================================================
//  7. ESTADOS FINANCIEROS
// ============================================================

// ---------- ESTADO DE RESULTADOS ----------
void EstadoDeResultados()
{
    Console.Clear();
    EncabezadoEstado("ESTADO DE RESULTADOS", "Por el período terminado el " + FechaLarga(periodoFin));

    string[][] movs = LeerMovimientos();

    Console.WriteLine($"{"Código",-8}{"Cuenta",-46}{"Monto",16}");
    Console.WriteLine(new string('-', ANCHO));

    // Se usan asientos normales y de ajuste; el cierre no entra porque deja las cuentas en cero
    decimal ingresos = MostrarSeccion("INGRESOS", "Ingreso", movs, AJUSTADO, true);
    decimal costos = MostrarSeccion("COSTOS", "Costo", movs, AJUSTADO, false);

    if (costos != 0)
    {
        ImprimirTotal("UTILIDAD BRUTA", ingresos - costos);
        Console.WriteLine(new string('-', ANCHO));
    }

    decimal gastos = MostrarSeccion("GASTOS", "Gasto", movs, AJUSTADO, true);

    decimal utilidad = ingresos - costos - gastos;

    Console.WriteLine(new string('=', ANCHO));
    ImprimirTotal(utilidad >= 0 ? "UTILIDAD NETA" : "PÉRDIDA NETA", utilidad);
    Console.WriteLine(new string('=', ANCHO));

    // Indicador de la guía: Margen Neto = Utilidad Neta / Ingresos Totales
    if (ingresos > 0)
        Console.WriteLine($"\nMargen neto de utilidad: {(utilidad / ingresos * 100):N2}%");
    else
        Console.WriteLine("\nMargen neto de utilidad: no se puede calcular (no hay ingresos).");

    Console.Write("\nPresione cualquier tecla para regresar al menú.");
    Console.ReadKey();
}

// ---------- ESTADO DE SITUACIÓN FINANCIERA (BALANCE GENERAL) ----------
void EstadoDeSituacionFinanciera()
{
    Console.Clear();
    EncabezadoEstado("ESTADO DE SITUACIÓN FINANCIERA (BALANCE GENERAL)", "Al " + FechaLarga(periodoFin));

    string[][] movs = LeerMovimientos();

    Console.WriteLine($"{"Código",-8}{"Cuenta",-46}{"Monto",16}");
    Console.WriteLine(new string('-', ANCHO));

    // Activos (los contraactivos restan, por ejemplo la depreciación acumulada)
    decimal activos = MostrarSeccion("ACTIVOS", "Activo", movs, TODOS, true);
    decimal contra = MostrarSeccion("(-) CONTRAACTIVOS", "Contraactivo", movs, TODOS, false);
    decimal totalActivos = activos - contra;

    Console.WriteLine(new string('=', ANCHO));
    ImprimirTotal("TOTAL ACTIVOS", totalActivos);
    Console.WriteLine(new string('=', ANCHO));
    Console.WriteLine();

    // Pasivos
    decimal pasivos = MostrarSeccion("PASIVOS", "Pasivo", movs, TODOS, true);
    Console.WriteLine();

    // Patrimonio: si todavía no se hizo el cierre, la utilidad aparece como línea aparte.
    // Después del cierre ya está en la cuenta Utilidad del ejercicio y esta línea vale 0.
    decimal utilidadPendiente = CalcularUtilidad(movs, TODOS);
    decimal patrimonio = MostrarSeccion("PATRIMONIO", "Patrimonio", movs, TODOS, true,
                                        "Utilidad del ejercicio (sin cerrar)", utilidadPendiente);

    Console.WriteLine(new string('=', ANCHO));
    ImprimirTotal("TOTAL PASIVO + PATRIMONIO", pasivos + patrimonio);
    Console.WriteLine(new string('=', ANCHO));

    if (totalActivos == pasivos + patrimonio)
        Console.WriteLine("\nLa ecuación contable está equilibrada: Activos = Pasivos + Patrimonio.");
    else
        Console.WriteLine($"\nAVISO: no cuadra. Diferencia: C$ {(totalActivos - pasivos - patrimonio):N2}");

    Console.Write("\nPresione cualquier tecla para regresar al menú.");
    Console.ReadKey();
}

// ---------- ESTADO DE CAMBIOS EN EL PATRIMONIO ----------
void EstadoDeCambiosPatrimonio()
{
    Console.Clear();
    EncabezadoEstado("ESTADO DE CAMBIOS EN EL PATRIMONIO", "Por el período terminado el " + FechaLarga(periodoFin));

    string[][] movs = LeerMovimientos();

    decimal inicial = 0;
    decimal totalAumentos = 0;
    decimal totalDisminuciones = 0;
    string[] aumentos = new string[totalCuentas];
    string[] disminuciones = new string[totalCuentas];
    int cantAumentos = 0;
    int cantDisminuciones = 0;

    for (int indiceCuenta = 0; indiceCuenta < totalCuentas; indiceCuenta++)
    {
        string[] cuenta = catalogo[indiceCuenta];
        if (cuenta[TIPO] != "Patrimonio")
            continue;

        // Saldo con que arrancó el período (asiento de apertura)
        inicial += SaldoCuenta(cuenta, movs, SOLO_APERTURA);

        // Cambios durante el período, sin contar el cierre
        decimal cambio = SaldoCuenta(cuenta, movs, SOLO_OPERACIONES);

        if (cambio > 0)
        {
            aumentos[cantAumentos] = $"  {cuenta[NOMBRE],-52}{cambio.ToString("N2"),16}";
            cantAumentos++;
            totalAumentos += cambio;
        }
        else if (cambio < 0)
        {
            disminuciones[cantDisminuciones] = $"  {cuenta[NOMBRE],-52}{(-cambio).ToString("N2"),16}";
            cantDisminuciones++;
            totalDisminuciones += -cambio;
        }
    }

    decimal utilidad = CalcularUtilidad(movs, AJUSTADO);
    decimal saldoFinal = inicial + totalAumentos + utilidad - totalDisminuciones;

    Console.WriteLine(new string('-', ANCHO));
    ImprimirTotal("Patrimonio al inicio del período", inicial);
    Console.WriteLine(new string('-', ANCHO));

    Console.WriteLine("(+) Aportes y otros aumentos");
    if (cantAumentos == 0)
        Console.WriteLine("  (Sin movimientos)");
    for (int i = 0; i < cantAumentos; i++)
        Console.WriteLine(aumentos[i]);

    if (utilidad >= 0)
        ImprimirTotal("(+) Utilidad del ejercicio", utilidad);
    else
        ImprimirTotal("(-) Pérdida del ejercicio", -utilidad);

    Console.WriteLine("(-) Retiros y otras disminuciones");
    if (cantDisminuciones == 0)
        Console.WriteLine("  (Sin movimientos)");
    for (int i = 0; i < cantDisminuciones; i++)
        Console.WriteLine(disminuciones[i]);

    Console.WriteLine(new string('=', ANCHO));
    ImprimirTotal("PATRIMONIO AL FINAL DEL PERÍODO", saldoFinal);
    Console.WriteLine(new string('=', ANCHO));

    // Comprobación contra el Balance General
    decimal patrimonioBalance = TotalPorTipo("Patrimonio", movs, TODOS) + CalcularUtilidad(movs, TODOS);

    if (saldoFinal == patrimonioBalance)
        Console.WriteLine("\nEl patrimonio final coincide con el Balance General.");
    else
        Console.WriteLine($"\nAVISO: no coincide con el Balance General (C$ {patrimonioBalance:N2}).");

    Console.Write("\nPresione cualquier tecla para regresar al menú.");
    Console.ReadKey();
}

// ---------- ESTADO DE FLUJOS DE EFECTIVO (método indirecto) ----------
void EstadoFlujosEfectivo()
{
    Console.Clear();
    EncabezadoEstado("ESTADO DE FLUJOS DE EFECTIVO",
        "Por el período terminado el " + FechaLarga(periodoFin) + " (método indirecto)");

    string[][] movs = LeerMovimientos();

    // Cada arreglo guarda líneas { concepto, monto } y su contador indica cuántas hay
    string[][] operacion = new string[MAX_LINEAS][];
    string[][] inversion = new string[MAX_LINEAS][];
    string[][] financiamiento = new string[MAX_LINEAS][];
    int cantOperacion = 0;
    int cantInversion = 0;
    int cantFinanciamiento = 0;

    decimal utilidad = CalcularUtilidad(movs, AJUSTADO);
    decimal totalOperacion = utilidad;
    decimal totalInversion = 0;
    decimal totalFinanciamiento = 0;
    decimal efectivoInicial = 0;
    decimal efectivoFinal = 0;

    cantOperacion = AgregarLinea(operacion, cantOperacion, utilidad >= 0 ? "Utilidad neta del período" : "Pérdida neta del período", utilidad);

    for (int indiceCuenta = 0; indiceCuenta < totalCuentas; indiceCuenta++)
    {
        string[] cuenta = catalogo[indiceCuenta];
        string nombre = cuenta[NOMBRE];
        decimal saldoInicial = SaldoCuenta(cuenta, movs, SOLO_APERTURA);
        decimal saldoFinalCuenta = SaldoCuenta(cuenta, movs, TODOS);
        decimal variacion = saldoFinalCuenta - saldoInicial;

        if (cuenta[TIPO] == "Activo")
        {
            if (EsEfectivo(cuenta))
            {
                efectivoInicial += saldoInicial;
                efectivoFinal += saldoFinalCuenta;
            }
            else if (variacion != 0 && EsCorriente(cuenta))
            {
                cantOperacion = AgregarLinea(operacion, cantOperacion, "(Aumento) disminución en " + nombre, -variacion);
                totalOperacion -= variacion;
            }
            else if (variacion != 0)
            {
                cantInversion = AgregarLinea(inversion, cantInversion, "(Compra) venta de " + nombre, -variacion);
                totalInversion -= variacion;
            }
        }
        else if (cuenta[TIPO] == "Pasivo")
        {
            if (variacion != 0 && EsCorriente(cuenta))
            {
                cantOperacion = AgregarLinea(operacion, cantOperacion, "Aumento (disminución) en " + nombre, variacion);
                totalOperacion += variacion;
            }
            else if (variacion != 0)
            {
                cantFinanciamiento = AgregarLinea(financiamiento, cantFinanciamiento, "Deudas a largo plazo: " + nombre, variacion);
                totalFinanciamiento += variacion;
            }
        }
        else if (cuenta[TIPO] == "Patrimonio")
        {
            // Solo aportes y retiros del período (sin apertura ni cierre)
            decimal cambio = SaldoCuenta(cuenta, movs, SOLO_OPERACIONES);

            if (cambio != 0)
            {
                cantFinanciamiento = AgregarLinea(financiamiento, cantFinanciamiento, (cambio > 0 ? "Aportes en " : "Retiros en ") + nombre, cambio);
                totalFinanciamiento += cambio;
            }
        }
        else if (cuenta[TIPO] == "Gasto" && EsGastoNoMonetario(cuenta))
        {
            // Gasto que no sale de caja (depreciación): se suma de nuevo a la utilidad
            decimal gasto = SaldoCuenta(cuenta, movs, AJUSTADO);

            if (gasto != 0)
            {
                cantOperacion = AgregarLinea(operacion, cantOperacion, "(+) " + nombre + " (no afecta el efectivo)", gasto);
                totalOperacion += gasto;
            }
        }
    }

    Console.WriteLine(new string('-', ANCHO));
    MostrarActividad("ACTIVIDADES DE OPERACIÓN", operacion, cantOperacion, totalOperacion);
    MostrarActividad("ACTIVIDADES DE INVERSIÓN", inversion, cantInversion, totalInversion);
    MostrarActividad("ACTIVIDADES DE FINANCIAMIENTO", financiamiento, cantFinanciamiento, totalFinanciamiento);

    decimal variacionNeta = totalOperacion + totalInversion + totalFinanciamiento;

    Console.WriteLine(new string('=', ANCHO));
    ImprimirTotal("AUMENTO (DISMINUCIÓN) NETO DE EFECTIVO", variacionNeta);
    ImprimirTotal("Efectivo al inicio del período", efectivoInicial);
    ImprimirTotal("EFECTIVO AL FINAL DEL PERÍODO", efectivoInicial + variacionNeta);
    Console.WriteLine(new string('=', ANCHO));

    // Comprobación: debe coincidir con Caja y Bancos del Balance General
    if (efectivoInicial + variacionNeta == efectivoFinal)
        Console.WriteLine("\nEl flujo coincide con el saldo de Caja y Bancos.");
    else
        Console.WriteLine($"\nAVISO: el flujo no coincide con Caja y Bancos (C$ {efectivoFinal:N2}).");

    Console.Write("\nPresione cualquier tecla para regresar al menú.");
    Console.ReadKey();
}

// Imprime una actividad del flujo de efectivo con sus líneas y su total
void MostrarActividad(string titulo, string[][] lineas, int cantidad, decimal total)
{
    Console.WriteLine(titulo);

    if (cantidad == 0)
        Console.WriteLine("  (Sin movimientos)");

    for (int i = 0; i < cantidad; i++)
    {
        Console.WriteLine($"  {lineas[i][0],-52}{lineas[i][1],16}");
    }

    Console.WriteLine(new string('-', ANCHO));
    ImprimirTotal("Efectivo neto de " + titulo.ToLower(), total);
    Console.WriteLine(new string('-', ANCHO));
    Console.WriteLine();
}

int AgregarLinea(string[][] lista, int cantidad, string concepto, decimal monto)
{
    lista[cantidad] = new string[] { concepto, monto.ToString("N2") };
    return cantidad + 1;
}

// ============================================================
//  8. ANÁLISIS FINANCIERO (Paso 5 de la guía)
// ============================================================
void MostrarAnalisisFinanciero()
{
    Console.Clear();
    EncabezadoEstado("ANÁLISIS FINANCIERO E INDICADORES",
        "Período: " + FechaLarga(periodoInicio) + " al " + FechaLarga(periodoFin));

    string[][] movs = LeerMovimientos();

    decimal ingresos = TotalPorTipo("Ingreso", movs, AJUSTADO);
    decimal costos = TotalPorTipo("Costo", movs, AJUSTADO);
    decimal gastos = TotalPorTipo("Gasto", movs, AJUSTADO);
    decimal utilidad = ingresos - costos - gastos;

    decimal activoCorriente = TotalCorriente("Activo", movs);
    decimal pasivoCorriente = TotalCorriente("Pasivo", movs);

    if (ingresos == 0 && activoCorriente == 0)
    {
        Console.Write("No hay información suficiente. Registre asientos primero.");
        Console.ReadKey();
        return;
    }

    // 1. Rentabilidad
    Console.WriteLine("1. RENTABILIDAD");
    Console.WriteLine(new string('-', ANCHO));
    ImprimirTotal("Ingresos totales", ingresos);
    ImprimirTotal("Costos y gastos totales", costos + gastos);
    ImprimirTotal(utilidad >= 0 ? "Utilidad neta" : "Pérdida neta", utilidad);

    // 2. Indicadores de la guía
    Console.WriteLine("\n2. INDICADORES FINANCIEROS");
    Console.WriteLine(new string('-', ANCHO));

    decimal liquidez = 0;
    decimal margen = 0;

    Console.WriteLine("Liquidez corriente = Activo corriente / Pasivo corriente");
    Console.WriteLine($"                   = {activoCorriente:N2} / {pasivoCorriente:N2}");

    if (pasivoCorriente > 0)
    {
        liquidez = activoCorriente / pasivoCorriente;
        Console.WriteLine($"                   = {liquidez:N2} veces");
    }
    else
    {
        Console.WriteLine("                   No se puede calcular (no hay pasivo corriente).");
    }

    Console.WriteLine("\nMargen neto = Utilidad neta / Ingresos totales");
    Console.WriteLine($"            = {utilidad:N2} / {ingresos:N2}");

    if (ingresos > 0)
    {
        margen = utilidad / ingresos * 100;
        Console.WriteLine($"            = {margen:N2}%");
    }
    else
    {
        Console.WriteLine("            No se puede calcular (no hay ingresos).");
    }

    // 3. Ingresos por línea de servicio
    Console.WriteLine("\n3. INGRESOS POR LÍNEA DE SERVICIO");
    Console.WriteLine(new string('-', ANCHO));

    for (int indiceCuenta = 0; indiceCuenta < totalCuentas; indiceCuenta++)
    {
        string[] cuenta = catalogo[indiceCuenta];
        if (cuenta[TIPO] != "Ingreso")
            continue;

        decimal saldo = SaldoCuenta(cuenta, movs, AJUSTADO);

        if (saldo != 0 && ingresos != 0)
        {
            decimal porcentaje = saldo / ingresos * 100;
            Console.WriteLine($"{cuenta[NOMBRE],-46}{saldo.ToString("N2"),14}{porcentaje.ToString("N2"),8}%");
        }
    }

    // 4. Clientes
    Console.WriteLine("\n4. INGRESOS Y SALDO POR COBRAR POR CLIENTE");
    Console.WriteLine(new string('-', ANCHO));
    MostrarResumenClientes(movs);

    // 5. Interpretación
    Console.WriteLine("\n5. INTERPRETACIÓN");
    Console.WriteLine(new string('-', ANCHO));

    if (utilidad > 0 && ingresos > 0)
        Console.WriteLine($"- La empresa obtuvo utilidad: de cada C$ 1.00 de ingreso quedan C$ {(margen / 100):N2} después de costos y gastos.");
    else if (utilidad < 0)
        Console.WriteLine("- La empresa tuvo pérdida: los costos y gastos superaron a los ingresos.");

    if (pasivoCorriente > 0 && liquidez >= 2)
        Console.WriteLine($"- Liquidez holgada: por cada C$ 1.00 de deuda a corto plazo hay C$ {liquidez:N2} en activos corrientes.");
    else if (pasivoCorriente > 0 && liquidez >= 1)
        Console.WriteLine("- Liquidez suficiente, aunque con poco margen para cubrir las deudas de corto plazo.");
    else if (pasivoCorriente > 0)
        Console.WriteLine("- Liquidez insuficiente: los activos corrientes no alcanzan para cubrir las deudas de corto plazo.");

    decimal saldoClientes = 0;
    int posicionClientes = BuscarPosicion(COD_CLIENTES);

    if (posicionClientes != -1)
        saldoClientes = SaldoCuenta(catalogo[posicionClientes], movs, TODOS);

    if (saldoClientes > 0 && ingresos > 0)
    {
        decimal porcentajeCartera = saldoClientes / ingresos * 100;
        Console.WriteLine($"- El {porcentajeCartera:N2}% de los ingresos todavía está pendiente de cobro (C$ {saldoClientes:N2}).");

        Console.WriteLine("\n6. RECOMENDACIONES");
        Console.WriteLine(new string('-', ANCHO));
        Console.WriteLine("- Dar seguimiento a la cobranza y definir plazos de pago con los clientes, porque buena parte de la liquidez depende de cuentas por cobrar.");
        Console.WriteLine("- Mantener controlados los gastos fijos (alquiler y salarios), que son los más altos del período.");
    }

    Console.Write("\n\nPresione cualquier tecla para regresar al menú.");
    Console.ReadKey();
}

// Ingresos y saldo por cobrar de cada cliente (usa dos List paralelas)
void MostrarResumenClientes(string[][] movs)
{
    // Tres arreglos paralelos: la posición i de cada uno corresponde al mismo cliente
    string[] nombres = new string[movs.Length];
    decimal[] ingresosCliente = new decimal[movs.Length];
    decimal[] porCobrar = new decimal[movs.Length];
    int totalClientes = 0;

    foreach (string[] mov in movs)
    {
        if (!AJUSTADO.Contains(mov[M_TIPO]))
            continue;

        int posicionCuenta = BuscarPosicion(mov[M_CODIGO]);
        if (posicionCuenta == -1)
            continue;

        string[] cuenta = catalogo[posicionCuenta];
        bool esIngreso = cuenta[TIPO] == "Ingreso";
        bool esCliente = cuenta[CODIGO] == COD_CLIENTES;

        if (!esIngreso && !esCliente)
            continue;

        string nombreCliente = mov[M_CLIENTE] == "" ? "(Sin cliente)" : mov[M_CLIENTE];

        // Búsqueda del cliente en el arreglo
        int pos = -1;
        for (int i = 0; i < totalClientes; i++)
        {
            if (nombres[i] == nombreCliente)
                pos = i;
        }

        if (pos == -1)
        {
            nombres[totalClientes] = nombreCliente;
            pos = totalClientes;
            totalClientes++;
        }

        if (esIngreso)
            ingresosCliente[pos] += Monto(mov[M_HABER]) - Monto(mov[M_DEBE]);
        else
            porCobrar[pos] += Monto(mov[M_DEBE]) - Monto(mov[M_HABER]);
    }

    if (totalClientes == 0)
    {
        Console.WriteLine("No hay ingresos asociados a clientes.");
        return;
    }

    Console.WriteLine($"{"Cliente",-38}{"Ingresos",16}{"Por cobrar",16}");

    for (int i = 0; i < totalClientes; i++)
    {
        Console.WriteLine($"{nombres[i],-38}{ingresosCliente[i].ToString("N2"),16}{porCobrar[i].ToString("N2"),16}");
    }
}

// ============================================================
//  9. CARGA DE LOS DATOS DEL CASO PINOLEROSOFT S.A.
// ============================================================
void CargarCasoPinolero(bool pedirConfirmacion)
{
    if (pedirConfirmacion)
    {
        Console.Clear();
        Console.WriteLine("\n=== CARGAR DATOS DEL CASO PINOLEROSOFT S.A. ===\n");
        Console.WriteLine("Esto reemplaza el catálogo y todos los asientos actuales.");
        if (!Confirmar("¿Desea continuar?")) return;
    }

    GuardarRespaldo();
    catalogo = new string[MAX_CUENTAS][];
    totalCuentas = 0;

    // Catálogo completo del PDF (sección 2.1)
    AgregarCuentaBase("1101", "Caja General", "Activo");
    AgregarCuentaBase("1102", "Bancos", "Activo");
    AgregarCuentaBase("1103", "Clientes", "Activo");
    AgregarCuentaBase("1201", "Mobiliario Y Equipo De Oficina", "Activo");
    AgregarCuentaBase("1202", "Equipo De Computo", "Activo");
    AgregarCuentaBase("1291", "Depreciacion Acumulada De Mobiliario Y Equipo", "Contraactivo");
    AgregarCuentaBase("1292", "Depreciacion Acumulada De Equipo De Computo", "Contraactivo");
    AgregarCuentaBase("2101", "Proveedores", "Pasivo");
    AgregarCuentaBase("2102", "Salarios Por Pagar", "Pasivo");
    AgregarCuentaBase("3101", "Capital Social", "Patrimonio");
    AgregarCuentaBase("3201", "Utilidad Del Ejercicio", "Patrimonio");
    AgregarCuentaBase("3301", "Resumen De Resultados", "Patrimonio");
    AgregarCuentaBase("4101", "Ingresos Por Desarrollo Web", "Ingreso");
    AgregarCuentaBase("4102", "Ingresos Por Marketing Digital", "Ingreso");
    AgregarCuentaBase("5101", "Gasto De Alquiler", "Gasto");
    AgregarCuentaBase("5102", "Gasto De Internet", "Gasto");
    AgregarCuentaBase("5103", "Gasto De Licencias De Software", "Gasto");
    AgregarCuentaBase("5104", "Gasto De Hosting Y Servicios En La Nube", "Gasto");
    AgregarCuentaBase("5105", "Gasto De Energia Electrica Y Agua", "Gasto");
    AgregarCuentaBase("5106", "Gasto De Papeleria Y Utiles", "Gasto");
    AgregarCuentaBase("5107", "Gasto De Salarios", "Gasto");
    AgregarCuentaBase("5108", "Gasto De Depreciacion", "Gasto");

    OrdenarCatalogo();
    GuardarCatalogo();

    // Asientos: se escribe directamente el CSV con el mismo formato que lee LeerMovimientos
    File.WriteAllText(movimiento, "");
    totalPila = 0;

    string estrella = "Distribuidora La Estrella S.A.";
    string carniceria = "Carniceria El Buen Corte";
    string cordillera = "Seguros Cordillera S.A.";

    // ---- 17 asientos de operación ----
    GuardarAsiento(1, new DateTime(2026, 10, 1), "Aporte inicial de los socios", APERTURA, new[]{
        LineaDebe("1101",25000m), LineaDebe("1102",375000m), LineaHaber("3101",400000m) });

    GuardarAsiento(2, new DateTime(2026, 10, 2), "Compra de 6 laptops y 1 servidor a CompuMarket Managua", NORMAL, new[]{
        LineaDebe("1202",118800m), LineaHaber("1102",70000m), LineaHaber("2101",48800m) });

    GuardarAsiento(3, new DateTime(2026, 10, 2), "Compra de mobiliario de oficina", NORMAL, new[]{
        LineaDebe("1201",48000m), LineaHaber("1102",48000m) });

    GuardarAsiento(4, new DateTime(2026, 10, 3), "Pago del alquiler de la oficina de octubre", NORMAL, new[]{
        LineaDebe("5101",21350m), LineaHaber("1102",21350m) });

    GuardarAsiento(5, new DateTime(2026, 10, 5), "Pago del plan de Internet empresarial del mes", NORMAL, new[]{
        LineaDebe("5102",2890m), LineaHaber("1102",2890m) });

    GuardarAsiento(6, new DateTime(2026, 10, 6), "Pago de suscripciones mensuales de licencias de software", NORMAL, new[]{
        LineaDebe("5103",4615.40m), LineaHaber("1102",4615.40m) });

    GuardarAsiento(7, new DateTime(2026, 10, 8), "Compra de papeleria y utiles de oficina con fondos de caja", NORMAL, new[]{
        LineaDebe("5106",1248.60m), LineaHaber("1101",1248.60m) });

    GuardarAsiento(8, new DateTime(2026, 10, 10), "Pago de hosting dominios y servicios en la nube del mes", NORMAL, new[]{
        LineaDebe("5104",6540m), LineaHaber("1102",6540m) });

    GuardarAsiento(9, new DateTime(2026, 10, 12), "Proyecto de tienda en linea Distribuidora La Estrella", NORMAL, new[]{
        LineaDebe("1102",40000m), LineaDebe("1103",56500m, estrella), LineaHaber("4101",96500m, estrella) });

    GuardarAsiento(10, new DateTime(2026, 10, 15), "Marketing digital mensual a Carniceria El Buen Corte", NORMAL, new[]{
        LineaDebe("1103",9350m, carniceria), LineaHaber("4102",9350m, carniceria) });

    GuardarAsiento(11, new DateTime(2026, 10, 18), "Portal web y marketing digital de Seguros Cordillera", NORMAL, new[]{
        LineaDebe("1103",92600m, cordillera),
        LineaHaber("4101",78400m, cordillera),
        LineaHaber("4102",14200m, cordillera) });

    GuardarAsiento(12, new DateTime(2026, 10, 22), "Marketing digital del mes de Distribuidora La Estrella cobrado de contado", NORMAL, new[]{
        LineaDebe("1102",12800m), LineaHaber("4102",12800m, estrella) });

    GuardarAsiento(13, new DateTime(2026, 10, 26), "Abono de Seguros Cordillera a su cuenta por cobrar", NORMAL, new[]{
        LineaDebe("1102",50000m), LineaHaber("1103",50000m, cordillera) });

    GuardarAsiento(14, new DateTime(2026, 10, 27), "Abono de Carniceria El Buen Corte a su cuenta por cobrar", NORMAL, new[]{
        LineaDebe("1102",5000m), LineaHaber("1103",5000m, carniceria) });

    GuardarAsiento(15, new DateTime(2026, 10, 28), "Pago de la planilla del 01 al 28 de octubre", NORMAL, new[]{
        LineaDebe("5107",84000m), LineaHaber("1102",84000m) });

    GuardarAsiento(16, new DateTime(2026, 10, 29), "Pago del recibo de energia electrica y agua de la oficina", NORMAL, new[]{
        LineaDebe("5105",3175.25m), LineaHaber("1102",3175.25m) });

    GuardarAsiento(17, new DateTime(2026, 10, 29), "Abono a la deuda con CompuMarket Managua por equipo", NORMAL, new[]{
        LineaDebe("2101",15000m), LineaHaber("1102",15000m) });

    // ---- 3 ajustes ----
    GuardarAsiento(18, new DateTime(2026, 10, 31), "Depreciacion de octubre del equipo de computo", AJUSTE, new[]{
        LineaDebe("5108",3300m), LineaHaber("1292",3300m) });

    GuardarAsiento(19, new DateTime(2026, 10, 31), "Depreciacion de octubre del mobiliario y equipo", AJUSTE, new[]{
        LineaDebe("5108",400m), LineaHaber("1291",400m) });

    GuardarAsiento(20, new DateTime(2026, 10, 31), "Salarios devengados y no pagados del 29 al 31 de octubre", AJUSTE, new[]{
        LineaDebe("5107",9000m), LineaHaber("2102",9000m) });

    // ---- 3 cierres ----
    GuardarAsiento(21, new DateTime(2026, 10, 31), "Cierre de las cuentas de ingresos", CIERRE, new[]{
        LineaDebe("4101",174900m), LineaDebe("4102",36350m), LineaHaber("3301",211250m) });

    GuardarAsiento(22, new DateTime(2026, 10, 31), "Cierre de las cuentas de gastos", CIERRE, new[]{
        LineaDebe("3301",136519.25m),
        LineaHaber("5101",21350m),
        LineaHaber("5102",2890m),
        LineaHaber("5103",4615.40m),
        LineaHaber("5104",6540m),
        LineaHaber("5105",3175.25m),
        LineaHaber("5106",1248.60m),
        LineaHaber("5107",93000m),
        LineaHaber("5108",3700m) });

    GuardarAsiento(23, new DateTime(2026, 10, 31), "Traslado de la utilidad del periodo a Utilidad del ejercicio", CIERRE, new[]{
        LineaDebe("3301",74730.75m), LineaHaber("3201",74730.75m) });

    RegistrarHistorial("Cargó los datos del caso PinoleroSoft S.A.");
    Console.WriteLine("\nDatos cargados: 22 cuentas, 17 asientos, 3 ajustes y 3 cierres.");
    Console.WriteLine($"Utilidad neta esperada: C$ 74,730.75 | Total activos: C$ 517,530.75");
    Console.ReadKey();
}

void AgregarCuentaBase(string codigo, string nombre, string tipo)
{
    AgregarCuenta(new string[] { codigo, nombre, tipo, ObtenerNaturaleza(tipo) });
}

string[] LineaDebe(string codigo, decimal monto, string cliente = "")
{
    return new string[] { codigo, Texto(monto), Texto(0), cliente };
}

string[] LineaHaber(string codigo, decimal monto, string cliente = "")
{
    return new string[] { codigo, Texto(0), Texto(monto), cliente };
}

// ============================================================
//  10. FUNCIONES AUXILIARES (archivo de movimientos y cálculos)
// ============================================================

// Lee movimientos.csv. Cada línea: nro,fecha,codigo,debe,haber,glosa,tipo,cliente
string[][] LeerMovimientos()
{
    if (!File.Exists(movimiento))
        return new string[0][];

    string[] lineas = File.ReadAllLines(movimiento);
    string[][] leidos = new string[lineas.Length][];
    int total = 0;

    foreach (string linea in lineas)
    {
        string[] datos = linea.Split(';');

        if (datos.Length == 8)
        {
            leidos[total] = datos;
            total++;
        }
    }

    return CopiarArreglo(leidos, total);
}

// Copia las primeras "cantidad" posiciones de un arreglo en otro del tamaño justo.
string[][] CopiarArreglo(string[][] origen, int cantidad)
{
    string[][] copia = new string[cantidad][];

    for (int i = 0; i < cantidad; i++)
    {
        copia[i] = origen[i];
    }

    return copia;
}

// Agrega un número de asiento a la pila (arreglo). Si está llena, descarta el más antiguo.
void AgregarAPila(int numero)
{
    if (totalPila == MAX_PILA)
    {
        for (int i = 0; i < MAX_PILA - 1; i++)
        {
            pilaAsientos[i] = pilaAsientos[i + 1];
        }

        totalPila--;
    }

    pilaAsientos[totalPila] = numero;
    totalPila++;
}

// Escribe todos los movimientos en el archivo (usa un temporal, igual que el catálogo)
void GuardarMovimientos(string[][] lista)
{
    string temporal = movimiento + ".tmp";

    using (StreamWriter escritor = new StreamWriter(temporal, false))
    {
        foreach (string[] mov in lista)
        {
            escritor.WriteLine(string.Join(";", mov));
        }
    }

    File.Move(temporal, movimiento, true);
}

// Agrega al archivo todas las líneas de un asiento
void GuardarAsiento(int numero, DateTime fecha, string glosa, string tipoAsiento, string[][] lineas)
{
    string[] texto = new string[lineas.Length];

    for (int i = 0; i < lineas.Length; i++)
    {
        string[] linea = lineas[i];

        // numero,fecha,codigo,debe,haber,glosa,tipo,cliente
        texto[i] = $"{numero};{fecha:yyyy-MM-dd};{linea[0]};{linea[1]};{linea[2]};{glosa};{tipoAsiento};{linea[3]}";
    }

    File.AppendAllLines(movimiento, texto);
}

// Elimina del archivo todas las líneas de un asiento
void BorrarAsiento(int numero)
{
    string[][] actuales = LeerMovimientos();
    string[][] restantes = new string[actuales.Length][];
    int total = 0;

    foreach (string[] mov in actuales)
    {
        if (mov[M_NRO] != numero.ToString())
        {
            restantes[total] = mov;
            total++;
        }
    }

    GuardarMovimientos(CopiarArreglo(restantes, total));
}

// Siguiente número de asiento libre
int SiguienteNumeroAsiento()
{
    int mayor = 0;

    foreach (string[] mov in LeerMovimientos())
    {
        if (int.TryParse(mov[M_NRO], out int numero) && numero > mayor)
            mayor = numero;
    }

    return mayor + 1;
}

// Ordena los asientos por fecha (y por número si la fecha es igual).
// Las líneas de cada asiento conservan su orden original.
string[][] OrdenarAsientos(string[][] movs)
{
    // 1) Lista (sin repetir) de los números de asiento que existen
    int[] numeros = new int[movs.Length];
    int totalNumeros = 0;

    foreach (string[] mov in movs)
    {
        int.TryParse(mov[M_NRO], out int numero);
        bool existe = false;

        for (int i = 0; i < totalNumeros; i++)
        {
            if (numeros[i] == numero)
                existe = true;
        }

        if (!existe)
        {
            numeros[totalNumeros] = numero;
            totalNumeros++;
        }
    }

    // 2) Ordenamiento por inserción: primero por fecha y, si es igual, por número
    for (int i = 1; i < totalNumeros; i++)
    {
        int actual = numeros[i];
        string fechaActual = FechaDeAsiento(actual, movs);
        int j = i - 1;

        while (j >= 0)
        {
            int comparacion = string.CompareOrdinal(FechaDeAsiento(numeros[j], movs), fechaActual);

            if (comparacion > 0 || (comparacion == 0 && numeros[j] > actual))
            {
                numeros[j + 1] = numeros[j];
                j--;
            }
            else
            {
                break;
            }
        }

        numeros[j + 1] = actual;
    }

    // 3) Se arma el resultado: las líneas de cada asiento conservan su orden original
    string[][] ordenado = new string[movs.Length][];
    int total = 0;

    for (int k = 0; k < totalNumeros; k++)
    {
        foreach (string[] mov in movs)
        {
            if (mov[M_NRO] == numeros[k].ToString())
            {
                ordenado[total] = mov;
                total++;
            }
        }
    }

    return CopiarArreglo(ordenado, total);
}

string FechaDeAsiento(int numero, string[][] movs)
{
    foreach (string[] mov in movs)
    {
        if (mov[M_NRO] == numero.ToString())
            return mov[M_FECHA];
    }

    return "";
}

// Suma una columna (Debe o Haber) de una cuenta, solo de los asientos indicados en "incluir"
decimal SumarColumna(string codigo, string[][] movs, string incluir, int columna)
{
    decimal total = 0;

    foreach (string[] mov in movs)
    {
        if (mov[M_CODIGO] == codigo && incluir.Contains(mov[M_TIPO]))
            total += Monto(mov[columna]);
    }

    return total;
}

// Saldo según la naturaleza: Deudora = Debe - Haber | Acreedora = Haber - Debe
decimal SaldoCuenta(string[] cuenta, string[][] movs, string incluir)
{
    decimal debe = SumarColumna(cuenta[CODIGO], movs, incluir, M_DEBE);
    decimal haber = SumarColumna(cuenta[CODIGO], movs, incluir, M_HABER);

    if (cuenta[NATURALEZA] == "Deudora")
        return debe - haber;

    return haber - debe;
}

// Suma los saldos de todas las cuentas de un tipo
decimal TotalPorTipo(string tipo, string[][] movs, string incluir)
{
    decimal total = 0;

    for (int indiceCuenta = 0; indiceCuenta < totalCuentas; indiceCuenta++)
    {
        string[] cuenta = catalogo[indiceCuenta];
        if (cuenta[TIPO] == tipo)
            total += SaldoCuenta(cuenta, movs, incluir);
    }

    return total;
}

// Suma los saldos de las cuentas corrientes (segundo dígito del código = 1)
decimal TotalCorriente(string tipo, string[][] movs)
{
    decimal total = 0;

    for (int indiceCuenta = 0; indiceCuenta < totalCuentas; indiceCuenta++)
    {
        string[] cuenta = catalogo[indiceCuenta];
        if (cuenta[TIPO] == tipo && EsCorriente(cuenta))
            total += SaldoCuenta(cuenta, movs, TODOS);
    }

    return total;
}

// Utilidad neta = Ingresos - Costos - Gastos
decimal CalcularUtilidad(string[][] movs, string incluir)
{
    return TotalPorTipo("Ingreso", movs, incluir)
         - TotalPorTipo("Costo", movs, incluir)
         - TotalPorTipo("Gasto", movs, incluir);
}

// Imprime una sección de un estado: cuentas del tipo con saldo, y su total.
// Si no hay cuentas y mostrarVacio es false, no imprime nada.
decimal MostrarSeccion(string titulo, string tipo, string[][] movs, string incluir,
                       bool mostrarVacio, string etiquetaExtra = "", decimal montoExtra = 0)
{
    string[] filas = new string[totalCuentas + 1];
    int totalFilas = 0;
    decimal total = 0;

    for (int i = 0; i < totalCuentas; i++)
    {
        string[] cuenta = catalogo[i];

        if (cuenta[TIPO] != tipo)
            continue;

        decimal saldo = SaldoCuenta(cuenta, movs, incluir);

        if (saldo != 0)
        {
            filas[totalFilas] = $"{cuenta[CODIGO],-8}{cuenta[NOMBRE],-46}{saldo.ToString("N2"),16}";
            totalFilas++;
            total += saldo;
        }
    }

    if (montoExtra != 0)
    {
        filas[totalFilas] = $"{"",-8}{etiquetaExtra,-46}{montoExtra.ToString("N2"),16}";
        totalFilas++;
        total += montoExtra;
    }

    if (totalFilas == 0 && !mostrarVacio)
        return 0;

    Console.WriteLine(titulo);

    if (totalFilas == 0)
        Console.WriteLine("  (Sin movimientos)");

    for (int i = 0; i < totalFilas; i++)
    {
        Console.WriteLine(filas[i]);
    }

    Console.WriteLine(new string('-', ANCHO));
    ImprimirTotal("Total " + titulo.Replace("(-) ", "").ToLower(), total);
    Console.WriteLine(new string('-', ANCHO));

    return total;
}

// Imprime una línea de total alineada con las tablas de los estados
void ImprimirTotal(string texto, decimal monto)
{
    Console.WriteLine($"{texto,-54}{"C$ " + monto.ToString("N2"),16}");
}

void EncabezadoEstado(string titulo, string subtitulo)
{
    Console.WriteLine($"\n=== {titulo} ===\n");
    Console.WriteLine(EMPRESA);
    Console.WriteLine(subtitulo);
    Console.WriteLine("(Cifras expresadas en córdobas)\n");
}

// Cuenta de efectivo: Activo cuyo nombre contiene "caja" o "banco"
bool EsEfectivo(string[] cuenta)
{
    string nombre = cuenta[NOMBRE].ToLower();
    return cuenta[TIPO] == "Activo" && (nombre.Contains("caja") || nombre.Contains("banco"));
}

// Corriente si el segundo dígito del código es 1 (11xx activo corriente, 21xx pasivo corriente)
bool EsCorriente(string[] cuenta)
{
    return cuenta[CODIGO][1] == '1';
}

// Gasto que no implica salida de efectivo (depreciación o amortización)
bool EsGastoNoMonetario(string[] cuenta)
{
    string nombre = cuenta[NOMBRE].ToLower();
    return nombre.Contains("deprec") || nombre.Contains("amortiz");
}

// Nombre de la cuenta según el catálogo
string NombreCuenta(string codigo)
{
    int posicion = BuscarPosicion(codigo);

    if (posicion == -1)
        return "(cuenta eliminada)";

    return catalogo[posicion][NOMBRE];
}

string NombreTipoAsiento(string tipoAsiento)
{
    switch (tipoAsiento)
    {
        case APERTURA:
            return "Apertura";
        case NORMAL:
            return "Normal";
        case AJUSTE:
            return "Ajuste";
        default:
            return "Cierre";
    }
}

// Convierte el texto guardado en el archivo a decimal
decimal Monto(string texto)
{
    if (decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal valor))
        return valor;

    return 0;
}

// Convierte un decimal a texto para guardarlo en el archivo
string Texto(decimal monto)
{
    return monto.ToString("F2", CultureInfo.InvariantCulture);
}

// Texto para mostrar en pantalla: vacío si el monto es cero
string MostrarMonto(string texto)
{
    decimal valor = Monto(texto);

    if (valor == 0)
        return "";

    return valor.ToString("N2");
}

// "2026-10-31" -> "31/10/2026"
string Fecha(string iso)
{
    if (DateTime.TryParseExact(iso, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime f))
        return f.ToString("dd/MM/yyyy");

    return iso;
}

// "2026-10-31" -> "31/10"
string FechaCorta(string iso)
{
    string completa = Fecha(iso);

    if (completa.Length >= 5)
        return completa.Substring(0, 5);

    return completa;
}

// 31/10/2026 -> "31 de octubre de 2026"
string FechaLarga(DateTime f)
{
    return $"{f.Day} de {meses[f.Month - 1]} de {f.Year}";
}