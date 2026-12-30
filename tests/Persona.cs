public class Persona
{
    private string nombre;
    public int Edad { get; set; }

    public Persona(string nombre, int edad)
    {
        Console.WriteLine("Creando persona: " + nombre);
        this.nombre = nombre;
        Edad = edad;
    }

    public static int Sumar(int a, int b)
    {
        if (a > b)
            return a + b;

        return 0;
    }
}
