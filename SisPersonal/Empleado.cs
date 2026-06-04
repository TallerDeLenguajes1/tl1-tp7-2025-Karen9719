
namespace OrganizadorEmpleado;

public class Empleado
{
    private string nombre;
    public string Nombre{get => nombre; set =>nombre =value;}
    private string apellido;
    public string Apellido{get => apellido; set => apellido = value;}
    private DateTime fechaNacimiento;
    public DateTime FechaNacimiento{get => fechaNacimiento; set => fechaNacimiento = value;}
    private Estado estadoCivil;
    public Estado EstadoCivil { get => estadoCivil; set => estadoCivil =value;}
    private DateTime fechaIngreso;
    public DateTime FechaIngreso{ get => fechaIngreso; set => fechaIngreso = value;}
    private double sueldoBasico;
    public double SueldoBasico{get => sueldoBasico; set => sueldoBasico = value;}
    private Cargo cargoE;
    public Cargo CargoE{get => cargoE; set => cargoE=value;}

    public int Antiguedad()
    {
        int anioActual = DateTime.Today.Year; //cambio a int el anio actual
        int antiguedad = anioActual - fechaIngreso.Year;

        return antiguedad;
    }

    public int edad ()
    {
        int anioActual= DateTime.Today.Year;//cambio a int
        int edad = anioActual - fechaNacimiento.Year;
        return edad;

    }

    public int cantAniosJubilacion()
    {
        int edadE = edad();
        if (edadE < 65)
        {
            int cantidad = 65 - edadE;
            return cantidad;
        }
        else
        {
            Console.WriteLine("Este año ya puede jubilarse o ya se jubiló.");
            return 0;
        }
    }

    public double Salario()
    {
        double salario;
        double adicional=0;
        int antiguedad = Antiguedad();
        if (antiguedad <= 20)
        {
            adicional = antiguedad * (sueldoBasico * 0.01); //adicional de la persona que tiene hasta 20 años de antiguedad
        }
        else
        {
            adicional = sueldoBasico * 0.25;
        }

        if (CargoE == Cargo.Ingeniero || CargoE == Cargo.Especialista)
        {
            adicional = adicional *1.50;
        }
        if (estadoCivil == Estado.Casado)
        {
            adicional = adicional + 150000;
        }
        salario = SueldoBasico +adicional;
        return salario;
    }

    
}
public enum Cargo 
{
    Auxiliar = 0,
    Administrativo = 1,    
    Ingeniero = 2,
    Especialista = 3,
    Investigador = 4
}

public enum Estado
{
    Casado=1,
    Soltero=0
}