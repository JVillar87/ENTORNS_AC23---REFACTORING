using System;
using System.Collections.Generic;

class Database
{
    public void SaveOrder(Order order)
    {
        Console.WriteLine("Order saved to database");
    }
}

class EmailService
{
    public void Send(string email, string message)
    {
        Console.WriteLine($"Email sent to {email}: {message}");
    }
}

class Order
{
    public Customer Customer { get; set; }
    public List<OrderItem> Items { get; set; }
}

class Customer
{
    public string Email { get; set; } = string.Empty;
    public bool IsVIP { get; set; }
}

class OrderItem
{
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}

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
            Console.WriteLine("El usuario menor de edad");
            return;
        }

        if (string.IsNullOrEmpty(name))
        {
            Console.WriteLine("Nombre vacío");
            return;
        }

        if (string.IsNullOrEmpty(email))
        {
            Console.WriteLine("Email vacío");
            return;
        }

        Console.WriteLine("El usuario ha sido creado");
    }
}

/*EJERCICIO 3: REFACTORIZAR MÉTODOS CON MÚLTIPLES RESPONSABILIDADES
Tareas:
    Crea un método para validar el pedido
    Crea un método para calcular el total
    Crea un método para aplicar descuentos
    Refactoriza el método principal para que simplemente orqueste estos métodos*/

class OrderProcessor
{
    private Database database = new Database();
    private EmailService emailService = new EmailService();

    public void CreateAndProcessOrder()
    {
        var newOrder = new Order
        {
            Customer = new Customer
            {
                Email = "cliente@email.com",
                IsVIP = true
            },
            Items = new List<OrderItem>
            {
                new OrderItem { Price = 100, Quantity = 2 }
            }
        };

        ProcessOrder(newOrder);
    }

    public void ProcessOrder(Order order)
    {
        if (!IsValidOrder(order))
            return;

        decimal total = CalculateTotal(order);
        total = ApplyDiscount(order, total);

        SaveOrder(order);
        SendConfirmationEmail(order, total);
    }

    private bool IsValidOrder(Order order)
    {
        if (order == null)
            return false;
        if (order.Customer == null)
            return false;
        if (order.Items == null || order.Items.Count == 0)
            return false;

        return true;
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


    private decimal ApplyDiscount(Order order, decimal total)
    {
        if (order.Customer.IsVIP)
        {
            total *= 0.9m;
        }
        return total;
    }


    private void SaveOrder(Order order)
    {
        database.SaveOrder(order);
    }


    private void SendConfirmationEmail(Order order, decimal total)
    {
        string message = $"Tu pedido es: {total}";
        emailService.Send(order.Customer.Email, message);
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
        int multiplicar = sum * 2;
        int finalResult = multiplicar - 5;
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
        if (age < 0)
            Console.WriteLine("La edad no puede ser negativa");

        if (string.IsNullOrEmpty(name))
            Console.WriteLine("Se requiere un nombre válido");

        UserId = userId;
        Age = age;
        Name = name;
        Email = email;
    }

    public bool IsAdult() => Age >= 18;

    static void Main()
    {
        var user = new User(1, 25, "Ana", "ana@email.com");

        if (user.IsAdult())
        {
            var emailService = new EmailService();
            emailService.Send(user.Email, "Welcome!");
        }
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
        return Console.ReadLine();
    }

    public string Address()
    {
        Console.WriteLine("Enter your address: ");
        return Console.ReadLine();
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











