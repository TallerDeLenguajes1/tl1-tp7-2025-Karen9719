using OrganizadorEmpleado;

Empleado[] empleados = new Empleado[3]; //arreglo de 3 empleados

empleados[0]= new Empleado { Nombre = "Mario", Apellido = "Díaz", FechaNacimiento = new DateTime (1997, 11, 11), EstadoCivil = Estado.Casado, FechaIngreso= new DateTime (2023, 10, 05), SueldoBasico = 1000000, CargoE=Cargo.Ingeniero};
empleados[1]= new Empleado { Nombre = "Lucia", Apellido = "Conrrado", FechaNacimiento = new DateTime (2000, 02, 07), EstadoCivil = Estado.Casado, FechaIngreso= new DateTime (2022, 05, 13), SueldoBasico = 600000, CargoE=Cargo.Administrativo};
empleados[2]= new Empleado { Nombre = "Jimena", Apellido = "Perez", FechaNacimiento = new DateTime (1975, 03, 02), EstadoCivil = Estado.Soltero, FechaIngreso= new DateTime (2000, 10, 05), SueldoBasico =1000000, CargoE=Cargo.Ingeniero};

double montoTotal = 0;

for (int i =0; i<3; i++)
{
    montoTotal += empleados[i].Salario();
}
Console.WriteLine($"El monto total de Salarios a pagar es:{montoTotal} "); //consultar porque al apretar f5 no puedo acceder a debugging de este proyecto. debo hacerlo en una nueva rama? 

int masAntiguo=0;
int aniosAntiguedad;
int k=0;
for(int j =0; j<3; j++)
{
    aniosAntiguedad = empleados[j].Antiguedad();
    if (aniosAntiguedad >masAntiguo)
    {
        masAntiguo=aniosAntiguedad;
        k=j;
    }
}

Console.WriteLine($"El empleado mas proximo a jubilarse es {empleados[k].Nombre} con {masAntiguo} anios de antiguedad. \n Su edad es {empleados[k].edad()} anios. ");
Console.WriteLine($"Cantidad de anios que le falta para poder jubilarse {empleados[k].cantAniosJubilacion()} anios. ");
Console.WriteLine($"Salario: ${empleados[k].Salario()} ");