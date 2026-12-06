using libCompEmp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEConsole;

public static class ViewUtils
{
    public static void PrintHeader(string title)
    {
        Console.Clear();
        Console.WriteLine("____________________");
        Console.WriteLine($" {title}");
        Console.WriteLine("____________________");
    }

    public static void PrintSeparator()
    {
        Console.WriteLine("--------------------");
    }

    public static void PrintMessage(string message)
    {
        Console.WriteLine(message);
    }

    public static void PrintError(string message)
    {
        Console.WriteLine($"ОШИБКА: {message}");
    }

    public static void PrintCompanyInfo(Company company)
    {
        if (company is null)
        {
            PrintError("Компания не найдена.");
            return;
        }

        Console.WriteLine($"[ID: {company.Id}] {company.Name} (сотрудников: {company.Employees.Count})");
    }

    public static void PrintEmployeeInfo(Employee employee)
    {
        if (employee is null)
        {
            PrintError("Сотрудник не найден.");
            return;
        }

        string companyName = employee.Company?.Name ?? "Неизвестно";
        Console.WriteLine($"[Emp.ID: {employee.Id}] {employee.Name}  Компания: [{companyName}]");
    }
}
