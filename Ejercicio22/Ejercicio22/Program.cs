string pass = "123456";
string inputUser = "";

while (pass != inputUser)
{
    Console.WriteLine("Ingrese su contraseña: ");
    inputUser = Console.ReadLine();
    if (pass != inputUser)
    {
        Console.WriteLine("Contraseña incorrecta \n");
    }
    
}
Console.WriteLine("Contraseña correcta");
