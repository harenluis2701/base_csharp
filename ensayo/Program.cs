

Console.WriteLine("ingresa un numero entero : ");

int numeroent = int.Parse(Console.ReadLine() );

if (numeroent % 2 == 0) {
    Console.WriteLine("El número es par");
} else {
    Console.WriteLine("El número es impar");
}

//________________________________________________

Console.WriteLine(" ingresa tu nombre :");
string name1 =Console.ReadLine();

if (!string.IsNullOrWhiteSpace(name1))

{
    Console.WriteLine($"bienvendio , {name1} ");

}
else
{
    Console.WriteLine(" ERROR : el nombre esta vacio  ");
}


//________________________________________________-

Console.WriteLine("ingresa Tu edad  : ");
int edad1 = int.Parse(Console.ReadLine());

if (edad1 >= 18 )
{
    Console.WriteLine("eres mayor de edad" );

}
else
{
    Console.WriteLine("eres menor de edad ");
}


//_________________________________________________-----___-

Console.Write("Introduce un número del 1 al 7 para elegir un dia: ");
        int dia = int.Parse(Console.ReadLine());

        switch (dia)
        {
            case 1:
                Console.WriteLine("Lunes");
                break;
            case 2:
                Console.WriteLine("Martes");
                break;
            case 3:
                Console.WriteLine("Miércoles");
                break;
            case 4:
                Console.WriteLine("Jueves");
                break;
            case 5:
                Console.WriteLine("Viernes");
                break;
            case 6:
                Console.WriteLine("Sábado");
                break;
            case 7:
                Console.WriteLine("Domingo");
                break;
            default:
                Console.WriteLine("Número inválido. Debe ser del 1 al 7.");
                break;
        }



//___________________________________________________________________________________________

Console.WriteLine(" ingresa su nacionalidad  : ");
string nacionalidad =Console.ReadLine();

string mensaje = (nacionalidad == "colombiana") ? "eres nativo del pais. " : "eres extranjero" ;

Console.WriteLine(mensaje);


//______________________________________________________


Console.Write("Ingresa el primer número: ");
int num1 = Convert.ToInt32(Console.ReadLine());

Console.Write("Ingresa el segundo número: ");
int num2 = Convert.ToInt32(Console.ReadLine());

Console.Write("Ingresa el tercer número: ");
int num3 = Convert.ToInt32(Console.ReadLine());

if (num1 >= num2 && num1 >= num3)
{
    Console.WriteLine($"El número mayor es: {num1}");
}
else if (num2 >= num1 && num2 >= num3)
{
    Console.WriteLine($"El número mayor es: {num2}");
}
else
{
    Console.WriteLine($"El número mayor es: {num3}");
}


//_______________________________________________________---


Console.Write("Ingresa tu contraseña: ");
string contraseña = Console.ReadLine();

// Verifica si es nula o si está vacía
if (!string.IsNullOrWhiteSpace(contraseña))
{
    Console.WriteLine("Contraseña aceptada.");
}
else
{
    Console.WriteLine("La contraseña no puede estar en blanco.");
}

//________________________________________________________________


Console.Write("Ingresa un número del 1 al 12 dependiendo del mes : ");
int mes = Convert.ToInt32(Console.ReadLine());

switch (mes)
{
    case 1: Console.WriteLine("Enero"); break;
    case 2: Console.WriteLine("Febrero"); break;
    case 3: Console.WriteLine("Marzo"); break;
    case 4: Console.WriteLine("Abril"); break;
    case 5: Console.WriteLine("Mayo"); break;
    case 6: Console.WriteLine("Junio"); break;
    case 7: Console.WriteLine("Julio"); break;
    case 8: Console.WriteLine("Agosto"); break;
    case 9: Console.WriteLine("Septiembre"); break;
    case 10: Console.WriteLine("Octubre"); break;
    case 11: Console.WriteLine("Noviembre"); break;
    case 12: Console.WriteLine("Diciembre"); break;
    default: Console.WriteLine("Número inválido. Debe ser del 1 al 12."); break;
}

//_________________________________________________________________


Console.Write("Ingresa la calificación numérica (0-100): ");
double nota = Convert.ToDouble(Console.ReadLine());

if (nota >= 90)
{
    Console.WriteLine("Tu calificación es: A");
}
else if (nota >= 80)
{
    Console.WriteLine("Tu calificación es: B");
}
else if (nota >= 70)
{
    Console.WriteLine("Tu calificación es: C");
}
else if (nota >= 60)
{
    Console.WriteLine("Tu calificación es: D");
}
else
{
    Console.WriteLine("Tu calificación es: F");
}


//_____________________________________________________________________


Console.Write("Ingresa una letra: ");
char letra = Convert.ToChar(Console.ReadLine());

// Convertimos a minúscula para evaluar menos casos
switch (char.ToLower(letra))
{
    case 'a':
    case 'e':
    case 'i':
    case 'o':
    case 'u':
        Console.WriteLine("Es una vocal.");
        break;
    default:
        Console.WriteLine("Es una consonante.");
        break;
}


//_____________________________________________________________________

Console.Write("Ingresa el primer número: ");
int numero1 = Convert.ToInt32(Console.ReadLine());

Console.Write("Ingresa el segundo número: ");
int numero2 = Convert.ToInt32(Console.ReadLine());

if (numero1 == numero2)
{
    Console.WriteLine("Los números son iguales.");
}
else
{
    Console.WriteLine("Los números son diferentes.");
}

//______________________________________________________________________

Console.Write("Ingresa tu dirección: ");
string direccion = Console.ReadLine();

// Verifica si NO está vacío, nulo o lleno de espacios
if (!string.IsNullOrWhiteSpace(direccion))
{
    Console.WriteLine("Dirección válida. Confirmación registrada correctamente.");
}
else
{
    Console.WriteLine("Error: La dirección no puede estar en blanco ni contener solo espacios.");
}


//________________________________________________________________________


Console.Write("Ingresa un número: ");
double numero = Convert.ToDouble(Console.ReadLine());

if (numero > 0)
{
    Console.WriteLine("El número es positivo.");
}
else if (numero < 0)
{
    Console.WriteLine("El número es negativo.");
}
else
{
    Console.WriteLine("El número es cero.");
}

