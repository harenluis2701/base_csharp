
// 1 imprimir  texto en pantalla 
Console.WriteLine("Hello, World!");

Console.WriteLine("hola mundo");
// declarar un it y un string  e imprimir 
int edad = 20;
string nombre = "Carlos";
Console.WriteLine(nombre);
Console.WriteLine(edad);

const string miNOmbre="haren silva";

Console.WriteLine($"mi nombre es {miNOmbre}");

// 1. Crear el texto original
string texto = "Hola Mundo";

// 2. Convertir a mayúsculas
string textoMayusculas = texto.ToUpper();

// 3. Convertir a minúsculas
string textoMinusculas = texto.ToLower();

// 4. Mostrar los resultados en la terminal
Console.WriteLine(textoMayusculas);
Console.WriteLine(textoMinusculas);

// suma resta multiplicacion y division 
int numero1=10 ;
int numero2=15;

int suma = numero1 + numero2;
int resta = numero1 - numero2;
int multiplicacion = numero1 * numero2;
int division = numero1 / numero2;

Console.WriteLine(suma);
Console.WriteLine(resta);
Console.WriteLine(multiplicacion);
Console.WriteLine(division);

//mayor que igual que 
int n1=1;
int n2=15;

bool esIgual = ( n1==n2);
bool esDiferente =   (n1 != n2 );
bool esMayor =    (n2 > n1);
bool esMenor =     ( n1<n2);
Console.WriteLine(esIgual);      
Console.WriteLine(esDiferente);  
Console.WriteLine(esMayor);      
Console.WriteLine(esMenor); 




//____________________________________________________________________

//  El texto original
string textoOriginal = "Me gusta programar en Java";
//se remplaza 
string textoModificado = textoOriginal.Replace("Java", "C#");

Console.WriteLine(textoOriginal);   
Console.WriteLine(textoModificado); 



//_____________________________________________________________________


//comparacion si es mayor o igual a 10 

int numero = 8;

if (numero > 10)
{
    Console.WriteLine("El número es mayor que 10.");
}

else if (numero < 10)
{
    Console.WriteLine("El número es menor que 10.");
}

else
{
    Console.WriteLine("El número es igual a 10.");
}






//_________________________________________________________________
// 1. Declarar los dos números con decimales
double num1 = 6.5;
double num2 = 2.0;


double suma1 = num1 + num2;
double resta1 = num1 - num2;
double multiplicacion1 = num1 * num2;
double division1 = num1 / num2; 

// Mostrar los resultados en la terminal
Console.WriteLine(suma1);
Console.WriteLine(resta1);
Console.WriteLine(multiplicacion1);
Console.WriteLine(division1);



//________________________________________________

//  Declarar las dos variables de texto y concatenar
string saludo = "Hola, mi nombre es ";
string nombrey = "Haren";

//  Concatenar (unir) los textos en una nueva variable
string mensajeCompleto = saludo + nombrey;

//  Mostrar el resultado en la terminal
Console.WriteLine(mensajeCompleto);



//________________________________________________________________

// 1. Declarar la variable entera (int)
int numeroEntero = 25;

// 2. Convertirla a decimal (double) de forma automática
double numeroDecimal = numeroEntero;

// 3. Mostrar ambos valores en la terminal
Console.WriteLine(numeroEntero);
Console.WriteLine(numeroDecimal);


//____________________________________________________________


//  Pedirle el número al usuario
Console.Write("Escribe un número: ");

//  Leer lo que el usuario escribió (llega como texto)
string entrada = Console.ReadLine();

//  Convertir ese texto en un número entero (int)
int numerro = Convert.ToInt32(entrada);

//  Evaluar si es positivo, negativo o cero
if (numerro > 0)
{
    Console.WriteLine("El número es positivo.");
}
else if (numerro < 0)
{
    Console.WriteLine("El número es negativo.");
}
else
{
    Console.WriteLine("El número es cero.");
}


// bucle for  del 1 al 10 


for (int i = 1; i <= 10; i++)
{
    Console.WriteLine(i);
}


//________________________
// 1. El texto original con espacios extra y mal escrito
string textoSucio = "   hOLA mUnDo   ";

// 2. Eliminar los espacios en blanco del inicio y del final
string textoLimpio = textoSucio.Trim();

// 3. Tomar la primera letra y pasarla a mayúscula
string primeraLetra = textoLimpio.Substring(0, 1).ToUpper();

// 4. Tomar el resto del texto y pasarlo a minúsculas
string restoDelTexto = textoLimpio.Substring(1).ToLower();

// 5. Unir ambas partes
string resultadoFinal = primeraLetra + restoDelTexto;

// 6. Mostrar el resultado en la terminal
Console.WriteLine($"Original: '{textoSucio}'");
Console.WriteLine($"Resultado: '{resultadoFinal}'");

//_______

// 1. Pedir el número al usuario
Console.Write("Introduce un número para ver su tabla: ");
string entrada2 = Console.ReadLine();
int numero4 = Convert.ToInt32(entrada2);

// 2. Usar un bucle del 1 al 10 para multiplicar
for (int i = 1; i <= 10; i++)
{
    int resultado = numero4 * i;
    // Mostramos la operación ordenada (ej: 5 x 1 = 5)
    Console.WriteLine($"{numero4} x {i} = {resultado}");
}



//_____
// 1. Declarar dos variables de texto
string texto1 = "Hola";
string texto2 = "Mundo";

// 2. Concatenarlas (unirlas)
string resultadoUnido = texto1 + " " + texto2;
Console.WriteLine("Texto unido: " + resultadoUnido);

// 3. Mostrar la longitud (cantidad de letras) de cada uno
Console.WriteLine("Longitud del primero: " + texto1.Length);
Console.WriteLine("Longitud del segundo: " + texto2.Length);


//_____
// 1. El texto completo de origen
string textoCompleto = "Programación en C#";

// 2. Extraer la palabra "Programación" 
// (Empieza en la posición 0 y toma las primeras 12 letras)
string subcadena = textoCompleto.Substring(0, 12);

// 3. Mostrar la subcadena obtenida y cuántas letras mide
Console.WriteLine("La subcadena es: " + subcadena);
Console.WriteLine("Su longitud es: " + subcadena.Length);


