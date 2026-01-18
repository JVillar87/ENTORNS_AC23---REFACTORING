using System;
using System.ComponentModel.DataAnnotations.Schema;

/*EJERCICIO 1: RENOMBRAR VARIABLES
Tareas:
    Renombra las variables x, y, z con nombres descriptivos
    Renombra los métodos calc y prnt con nombres claros
    Añade parámetros al método de cálculo en lugar de variables globales*/

public class Calculator
{
    public int Add(int firstNumber, int secondNumber)
    {
        return firstNumber + secondNumber;
    }

    public void PrintResult(int result)
    {
        Console.WriteLine(result);
    }
}
partial class Program
{
    static void Main()
    {
        var calculator = new Calculator();
        int result = calculator.Add(10, 20);
        calculator.PrintResult(result);
    }
}



/*EJERCICIO 2: IDENTIFICAR CODE SMELLS
Preguntas:
        ¿Qué nombres de parámetros podrían ser mejores?
        NAME, AGE, MAIL
        ¿Cuántos niveles de anidamiento hay? 
        3 NIVELES DE ANIDAMIENTO
        ¿Es excesivo? 
        SÍ, ES EXCESIVO
        ¿Cómo podrías simplificar la lógica condicional?*/
public class UserManager
{
    public void ProcessUser(string name, int age, string email)
    {
        if (age <= 18)
        {
            Console.WriteLine("El usuario es menor de edad");
            return;
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Nombre vacío");
            return;
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            Console.WriteLine("Email vacío");
            return;
        }

        Console.WriteLine("El usuario ha sido creado");
    }
}

internal class NewBaseType
{
    public Customer Customer { get; private set; }

    private void SaveOrder(Order order)
    {
        database.SaveOrder(order);
    }
}

public class NewBaseType
{
}

/*EJERCICIO 3: REFACTORIZAR MÉTODOS CON MÚLTIPLES RESPONSABILIDADES
Tareas:
    Crea un método para validar el pedido
    Crea un método para calcular el total
    Crea un método para aplicar descuentos
    Refactoriza el método principal para que simplemente orqueste estos métodos*/

public class OrderProcessor (Order order) : NewBaseType
{
    public void ProcessOrder()
    {
        if (!IsOrderValid(order)) return;
        decimal total = CalculateTotal(order);
        total = ApplyVipDiscount(order.Customer, total);

        SaveOrder(order);
        SendOrderConfirmation(order.Customer, total);
    }
    private bool IsOrderValid(Order order)
    {
        return order.Items.Any() && order.Customer != null;
    }

    private decimal CalculateTotal(Order order)
    {
        decimal total = 0;
        foreach (var item in order.Items)
        {
            total += item.Price * item.Quantity;
        }
        return total;
    }

    private decimal ApplyVipDiscount(Customer customer, decimal total)
    {
        {
            total *= 0.9m; // Aplicar descuento 10%
        }
    }

    private void SendOrderConfirmation(Customer customer, decimal total)
    {
        string message = $"Su pedido total es {total:}.";
        emailService.Send(customer.Email, message);
    }
}

/* EJERCICIO 4: MEJORAR COMENTARIOS
 Tareas:
    Renombra las variables para que sean autoexplicativas
    Renombra la función con un nombre que describa su propósito real
    Elimina todos los comentarios redundantes*/

public class CalculateTotal
{
    public int CalculateSum(int firstValue, int secondValue)
    {
        int sum = firstValue + secondValue;
        int doubled = sum * 2;
        int finalResult = doubled - 5;
        return finalResult;
    }
}


/* EJERCICIO 5: CASO REAL - REFACTORIZAR CÓDIGO LEGACY
Tareas Completas:
    Renombra la clase de manera descriptiva
    Renombra todas las variables con camelCase descriptivo
    Renombra los métodos describiendo QUÉ hacen
    Mejora la validación de datos
    Añade comentarios solo donde sea necesario
    Considera separar responsabilidades si es necesario*/

public class User
{
    public int UserId { get; }
    public int Age { get; }
    public string Name { get; }
    public string Email { get; }

    public User(int userId, int age, string name, string email)
    {
        UserId = userId;
        Age = age;
        Name = name;
        Email = email;
    }

    public bool IsAdult()
    {
        return Age >= 18;
    }

    public bool HasValidEmail()
    {
        return !string.IsNullOrWhiteSpace(Email);
    }
}

/*EJERCICIO 6: REFACTORIZAR Y EXPLICAR PATRÓN DE REFACTORIZACIÓN
Tareas Completas:
    Renombra la clase de manera descriptiva
    Renombra todas las variables con camelCase descriptivo
    Renombra los métodos describiendo QUÉ hacen
    Mejora la validación de datos
    Añade comentarios solo donde sea necesario
    Considera separar responsabilidades si es necesario*/

class UserInfoCollector
{
    public string FullName()
    {
        Console.WriteLine("Enter your name: ");
        return Console.ReadLine() ?? string.Empty;
    }

    public string Address()
    {
        Console.WriteLine("Enter your address: ");
        return Console.ReadLine() ?? string.Empty;
    }

    public int UserAge()
    {
        Console.WriteLine("Enter your age: ");
        return Convert.ToInt32(Console.ReadLine());
    }

    public string PhoneNumber()
    {
        Console.WriteLine("Enter your phone number: ");
        return Console.ReadLine() ?? string.Empty;
    }

    public void DisplayUserInfo(string name, string address, int age, string phoneNumber)
    {
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Address: " + address);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("Phone Number: " + phoneNumber);
    }
}
partial class Program
{
    static void Principal()
    {
        var userInfoCollector = new UserInfoCollector();

        string name = userInfoCollector.FullName();
        string address = userInfoCollector.Address();
        int age = userInfoCollector.UserAge();
        string phoneNumber = userInfoCollector.PhoneNumber();

        userInfoCollector.DisplayUserInfo(name, address, age, phoneNumber);

        Console.ReadLine();
    }
}