using OrganizadorCalculadora;

Calculadora miCalculadora = new Calculadora();

Console.WriteLine("Menu de operaciones: ");
Console.WriteLine("1-Suma.");
Console.WriteLine("2-Resta.");
Console.WriteLine("3-Multiplicacion.");
Console.WriteLine("4-Division.");

string continuar;
string opcion;

double resultado;
do
{
    
    Console.WriteLine("Ingrese la operacion a realizar(1-suma, 2-resta, 3-multiplicacion, 4-division)");
    opcion = Console.ReadLine();
    int.TryParse(opcion, out int opcionU);

    resultado = operaciones(opcionU);
    Console.WriteLine($"El resultado es: {resultado}");

    Console.WriteLine("Desea continuar realizando operaciones? (S: si, N: no)");
    continuar = Console.ReadLine();


}while(continuar == "S" || continuar == "s");



double operaciones(double opcion)
{
    switch (opcion)
    {
        case 1: miCalculadora.Suma(5);
            break;
        case 2: miCalculadora.Resta(2);
            break;
        case 3: miCalculadora.Multiplicacion(4);
            break;
        case 4: miCalculadora.Division(2);
            break;
    }
    return miCalculadora.Resultado;
} 