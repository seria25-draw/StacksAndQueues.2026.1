using StacksAngQueues.Backend;

var stack = new StacksUsingArray<string>(5);
var option = string.Empty;

do
{
    option = Menu();
    switch(option)
    {
        case "1":
            Console.Write("Digite el elemento a apilar: ");
            var item = Console.ReadLine() ?? string.Empty;
            stack.Push(item);
            Console.WriteLine($"Elemento '{item}' apilado.");
            break;
        case "2":
            try
            {
                var poppedItem = stack.Pop();
                Console.WriteLine($"Elemento '{poppedItem}' desapilado.");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            break;
        case "3":
            try
            {
                var topItem = stack.Peek();
                Console.WriteLine($"El tope de la pila es: '{topItem}'.");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            break;
        case "0":
            Console.WriteLine("Saliendo del programa...");
            break;
        default:
            Console.WriteLine("Opción no válida. Por favor, intente de nuevo.");
            break;
    }

}while (option != "0");

string Menu() 
{
    Console.WriteLine("1. Apilar");
    Console.WriteLine("2. Desapilar");
    Console.WriteLine("3. Ver Tope");
    Console.WriteLine("0. Salir");

    Console.Write("Digite su opción: ");

    return Console.ReadLine() ?? string.Empty;
}

try
{
   
  

}
catch (Exception ex)
{
    Console.WriteLine($"An error occurred: {ex.Message}");
}
