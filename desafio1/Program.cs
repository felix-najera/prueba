// See https://aka.ms/new-console-template for more information

//DESAFIO 1
static void registro()
{
    Console.WriteLine("Ingresa tu nombre de usuario");
    string nombre = Console.ReadLine();
    Console.WriteLine("ingresos de tu primer mes");
    string mes1 = Console.ReadLine();
    double num1 = double.Parse(mes1);
    Console.WriteLine("ingresos de tu segundo mes");
    string mes2 = Console.ReadLine();
    double num2 = double.Parse(mes2);
    Console.WriteLine("ingresos de tu tercer mes");
    string mes3 = Console.ReadLine();
    double num3 = double.Parse(mes3);
    
    double suma = num1 + num2 + num3;
    double promedio = suma / 3;
    Console.WriteLine("Hola " + nombre + " ganaste la suma de: " + suma + " y promediaste: " + promedio);
}
//registro();
//el desafio 2 esta en una clase jeje
//DESAFIO 3 

try
{
    Console.WriteLine(" escribe un numero");
    string numero = Console.ReadLine();
    //convertir a tipo double
    double numero1 = double.Parse(numero);
    Console.WriteLine("Ingresa otro numero");
    numero = Console.ReadLine();
    double numero2 = double.Parse(numero);
    double suma =  numero1 + numero2;
    Console.WriteLine("La suma es: " + suma);
}
catch (Exception ex)
{
    Console.WriteLine("aplicacion fallida debido a :" + ex.Message);
}
finally
{
} 

//DESAFIOS PARTE II
//DESAFIO 1 SEGUNDA DIAPOSITIVA
class login
{
    static string user;
    static string contra;

    // Método para registrar usuario
    static void registrar()
    {
        Console.Write("Cree un nombre de usuario: ");
        user = Console.ReadLine();

        Console.Write("Cree una contraseña: ");
        contra = Console.ReadLine();

        Console.WriteLine("Usuario registrado correctamente.\n");
    }

    // Método para iniciar sesión
    static void IniciarSesion()
    {
        Console.Write("Ingrese su usuario: ");
        string usuario = Console.ReadLine();

        Console.Write("Ingrese su contraseña: ");
        string contrasena = Console.ReadLine();

        if (usuario == user && contrasena == contra)
        {
            Console.WriteLine("Inicio exitoso");
        }
        else
        {
            Console.WriteLine("Usuario o contraseña erronea");
        }
    }
    static void Main(string[] args)
    {
        registrar();
        IniciarSesion();
    }
}
//DESAFIO 2 DIAPPOSITIVAS II
class juego
{
    static int record = 100;
    static string jugadorrec = "juan";

    static void revisar(int puntaje, string nombre)
    {
        if (puntaje > record)
        {
            record = puntaje;
            jugadorrec = nombre;

            Console.WriteLine("la nueva puntuacion mas alta es " + record);
            Console.WriteLine("la hizo el jugador " + jugadorrec);
        }
        else
        {
            Console.WriteLine("el record de " + record + " no se pudo superar");
            Console.WriteLine("todavia lo tiene " + jugadorrec);
        }
    }

    static void Main(string[] args)
    {
        revisar(120, "ana");
        revisar(80, "luis");
        revisar(150, "mario");
    }
}
