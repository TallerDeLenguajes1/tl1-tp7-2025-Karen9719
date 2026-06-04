namespace OrganizadorCalculadora;
public class Calculadora
{
    private double resultado;

    public double Resultado
    {
        get => resultado;
    }

    public void Suma(double termino)
    {
        resultado += termino; 
    }
    public void Resta(double termino)
    {
        resultado -= termino; 
    }
    public void Multiplicacion(double termino)
    {
        resultado *= termino; 
    }
    public void Division(double termino)
    {
        resultado = resultado /termino; 
    }

    public void Limpiar()
    {
        resultado = 0; 
    }
}