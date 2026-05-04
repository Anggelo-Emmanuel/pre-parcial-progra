
using System.ComponentModel.Design;

internal class Program

{
    private static void Main(string[] args)
    {
        //variables
        double saldo = 1000;
        int intentos = 0;
        int pinCorrecto = 1234;
        int pin;

        //validar el pin /acceso
        while (intentos < 3)
        {
            Console.Write("Ingrese su PIN: ");
            if (int.TryParse(Console.ReadLine(), out pin))
            {
                if (pin == pinCorrecto)
                {
                    Console.WriteLine("Acceso concedido");

                    int opcion = 0;
                    //Menu del cajero
                    while (opcion != 4)
                    {
                        Console.WriteLine("=====Cajero BI======");
                        Console.WriteLine("1: Consutar su saldo");
                        Console.WriteLine("2: Depositar dinero");
                        Console.WriteLine("3: Retirar dinero");
                        Console.WriteLine("4: Salir");
                        Console.Write("Seleccione una opcion: ");

                        int.TryParse(Console.ReadLine(), out opcion);

                        switch (opcion)
                        {
                            case 1:
                                Console.WriteLine("Consultar saldo");
                                Console.WriteLine("Saldo actual: Q: "+ saldo);
                                break;
                            case 2:
                                Console.WriteLine("Depositar dinero");
                                Console.WriteLine("Ingresar el monto a depositar: ");
                                double depositar;
                                if (double.TryParse(Console.ReadLine(), out depositar) && depositar>0)
                                {
                                    saldo += depositar;
                                    Console.WriteLine("Deposito realizado con exito\n nuevo saldo: "+saldo);
                                }
                                else
                                {
                                    Console.WriteLine("Monto invalido");
                                }
                                break;
                            case 3:
                                Console.WriteLine("Retirar dinero");
                                Console.WriteLine("Ingrese el monto a reirar Q: ");
                                double retirar;
                                if (double.TryParse(Console.ReadLine(), out retirar) && retirar > 0)
                                {
                                    if (retirar <= saldo)
                                    {
                                        saldo -= retirar;
                                        Console.WriteLine(" Retiro exitoso - Saldo nuevo: " + saldo);
                                    }
                                    else
                                    {
                                        Console.WriteLine("Fondos insuficientes");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Valor invalido");
                                }
                                break;
                            case 4:
                                Console.WriteLine("Gracias por su preferencia a BI");
                                break;

                            default:
                                Console.WriteLine("Opcion Invalida");
                                break;

                        }
                        Console.WriteLine(); //Salto de linea
                    }
                    return; //Retornar al programa
                }
                else
                {
                    intentos++;
                    Console.WriteLine("PIN incorrecto, intentos "+intentos+" de 3\n");    
                }
            }
            else
            {
                Console.WriteLine("Ingrese un PIN válido\n");
            }
        }
        //Bloqueo de la tarjeta
        Console.WriteLine("Tarjeta bloqueada\n Usaste todos los intentos");
        Console.ReadKey();
                
    }
}