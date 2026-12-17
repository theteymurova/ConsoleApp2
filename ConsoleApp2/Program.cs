using System;

public class Doctor
{
    public string FullName { get; set; }
    public int Age { get; set; }
    public string Email { get; set; }
    public string Address { get; set; }

    public Doctor(string fullName, int age, string email, string address)
    {
        FullName = fullName;
        Age = age;
        Email = email;
        Address = address;
    }

    public override string ToString()
    {
        return $"{FullName} | Age: {Age} | Email: {Email} | Address: {Address}";
    }
}

public class DoctorService
{
    public Doctor[] Doctors =
    {
        new Doctor("Ali Mammadov", 45, "ali@mail.com", "Baku"),
        new Doctor("Leyla Hasanova", 32, "leyla@mail.com", "Baku"),
        new Doctor("Rashad Guliyev", 51, "rashad@mail.com", "Sumgait"),
        new Doctor("Aynur Aliyeva", 28, "aynur@mail.com", "Ganja"),
        new Doctor("Elvin Mammadli", 39, "elvin@mail.com", "Baku")
    };

    public void GetAll()
    {
        for (int i = 0; i < Doctors.Length; i++)
        {
            Console.WriteLine(Doctors[i]);
        }
    }

    public void SearchByFullName(string name)
    {
        bool found = false;

        for (int i = 0; i < Doctors.Length; i++)
        {
            if (Doctors[i].FullName.ToLower().Contains(name.ToLower()))
            {
                Console.WriteLine(Doctors[i]);
                found = true;
            }
        }

        if (found == false)
        {
            Console.WriteLine("Doctor not found");
        }
    }

    public void SortByAge()
    {
        for (int i = 0; i < Doctors.Length - 1; i++)
        {
            for (int j = 0; j < Doctors.Length - 1; j++)
            {
                if (Doctors[j].Age > Doctors[j + 1].Age)
                {
                    Doctor temp = Doctors[j];
                    Doctors[j] = Doctors[j + 1];
                    Doctors[j + 1] = temp;
                }
            }
        }

        GetAll();
    }

    public double GetAverageByAge()
    {
        int sum = 0;

        for (int i = 0; i < Doctors.Length; i++)
        {
            sum += Doctors[i].Age;
        }

        return (double)sum / Doctors.Length;
    }
}

public class Calculation
{
    public void Calculator(double num1, double num2, string operation)
    {
        if (operation == "+")
        {
            Console.WriteLine("Result: " + (num1 + num2));
        }
        else if (operation == "-")
        {
            Console.WriteLine("Result: " + (num1 - num2));
        }
        else if (operation == "*")
        {
            Console.WriteLine("Result: " + (num1 * num2));
        }
        else if (operation == "/")
        {
            if (num2 == 0)
            {
                Console.WriteLine("Cannot divide by zero");
            }
            else
            {
                Console.WriteLine("Result: " + (num1 / num2));
            }
        }
        else
        {
            Console.WriteLine("Wrong operation");
        }
    }
}

public class User
{
    public string Username { get; set; }

    private int _age;
    public int Age
    {
        get { return _age; }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Age cannot be negative");
            }
            else
            {
                _age = value;
            }
        }
    }

    private string _password;
    public string Password
    {
        get { return _password; }
        set
        {
            if (CheckPassword(value))
            {
                _password = value;
            }
            else
            {
                Console.WriteLine("Password is not valid");
            }
        }
    }

    public User(string username, string password)
    {
        Username = username;
        Password = password;
    }

    public bool CheckPassword(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            return false;
        }

        if (password.Length < 8)
        {
            return false;
        }

        bool hasUpper = false;
        bool hasDigit = false;

        for (int i = 0; i < password.Length; i++)
        {
            if (char.IsUpper(password[i]))
            {
                hasUpper = true;
            }

            if (char.IsDigit(password[i]))
            {
                hasDigit = true;
            }
        }

        return hasUpper && hasDigit;
    }
}
internal class Program
{
    static void Main(string[] args)
    {
        DoctorService service = new DoctorService();

        Console.WriteLine("--- All doctors ---");
        service.GetAll();

        Console.WriteLine("--- Search ---");
        Console.Write("Enter name: ");
        string name = Console.ReadLine();
        service.SearchByFullName(name);

        Console.WriteLine("--- Sort by age ---");
        service.SortByAge();

        Console.WriteLine("--- Average age ---");
        Console.WriteLine(service.GetAverageByAge());

        Calculation calc = new Calculation();
        double num1;
        double num2;

        Console.Write("Enter first number: ");
        while (!double.TryParse(Console.ReadLine(), out num1))
        {
            Console.Write("Not a number. Enter again: ");
        }

        Console.Write("Enter operation (+ - * /): ");
        string operation = Console.ReadLine();
        while (operation != "+" && operation != "-" && operation != "*" && operation != "/")
        {
            Console.Write("Wrong operation. Enter again: ");
            operation = Console.ReadLine();
        }

        Console.Write("Enter second number: ");
        while (!double.TryParse(Console.ReadLine(), out num2))
        {
            Console.Write("Not a number. Enter again: ");
        }

        calc.Calculator(num1, num2, operation);

        User user = new User("ali123", "Salam1234");
        user.Age = 20;
        Console.WriteLine("Username: " + user.Username + ", Age: " + user.Age);

        User wrongUser = new User("leyla", "abc");
        wrongUser.Age = -5;
    }
}