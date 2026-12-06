using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly Repository _repo;

    public Menu()
    {
        _repo = AppContextInitializer.CreateRepository();
    }

    public void Run()
    {
        while (true)
        {
            ViewUtils.PrintHeader("ГЛАВНОЕ МЕНЮ");
            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр данных");
            Console.WriteLine("4. Очистка всех данных");
            Console.WriteLine("5. Выход");

            int choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1: ShowCompanyMenu(); break;
                case 2: ShowEmployeeMenu(); break;
                case 3: ShowDataView(); break;
                case 4: ClearAllData(); break;
                case 5: return;
                default:
                    ViewUtils.PrintError("Неверный пункт меню.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private void ShowCompanyMenu()
    {
        while (true)
        {
            ViewUtils.PrintHeader("УПРАВЛЕНИЕ КОМПАНИЯМИ");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Показать список компаний");
            Console.WriteLine("3. Обновить компанию");
            Console.WriteLine("4. Удалить компанию");
            Console.WriteLine("5. Назад");

            int choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1: AddCompany(); break;
                case 2: ListCompanies(); break;
                case 3: UpdateCompany(); break;
                case 4: DeleteCompany(); break;
                case 5: return;
                default:
                    ViewUtils.PrintError("Неверный пункт меню.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private void AddCompany()
    {
        ViewUtils.PrintHeader("ДОБАВЛЕНИЕ КОМПАНИИ");
        string name = ConsoleInput.ReadString("Введите название компании: ");

        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Название не может быть пустым.");
        }
        else
        {
            var company = _repo.AddCompany(name);
            if (company != null)
            {
                ViewUtils.PrintMessage("Компания успешно добавлена:");
                ViewUtils.PrintCompanyInfo(company);
            }
            else
            {
                ViewUtils.PrintError("Не удалось добавить компанию.");
            }
        }
        Console.ReadKey();
    }

    private void ListCompanies()
    {
        ViewUtils.PrintHeader("СПИСОК КОМПАНИЙ");
        var companies = _repo.GetCompanies().ToList();

        if (companies.Count == 0)
        {
            ViewUtils.PrintMessage("Список компаний пуст.");
        }
        else
        {
            foreach (var c in companies)
            {
                ViewUtils.PrintCompanyInfo(c);
            }
        }
        Console.ReadKey();
    }

    private void UpdateCompany()
    {
        ViewUtils.PrintHeader("ОБНОВЛЕНИЕ КОМПАНИИ");
        int id = ConsoleInput.ReadInt("Введите ID компании для обновления: ");

        var company = _repo.GetCompany(id);
        if (company == null)
        {
            ViewUtils.PrintError("Компания с таким ID не найдена.");
            Console.ReadKey();
            return;
        }

        ViewUtils.PrintMessage("Текущие данные:");
        ViewUtils.PrintCompanyInfo(company);

        string newName = ConsoleInput.ReadString("Новое название: ");
        if (string.IsNullOrWhiteSpace(newName))
        {
            ViewUtils.PrintError("Название не может быть пустым.");
        }
        else
        {
            var updated = new Company(newName, id);
            var result = _repo.UpdateCompany(updated);
            if (result != null)
            {
                ViewUtils.PrintMessage("Компания успешно обновлена:");
                ViewUtils.PrintCompanyInfo(result);
            }
            else
            {
                ViewUtils.PrintError("Не удалось обновить компанию.");
            }
        }
        Console.ReadKey();
    }

    private void DeleteCompany()
    {
        ViewUtils.PrintHeader("УДАЛЕНИЕ КОМПАНИИ");
        int id = ConsoleInput.ReadInt("Введите ID компании для удаления: ");

        var company = _repo.GetCompany(id);
        if (company == null)
        {
            ViewUtils.PrintError("Компания с таким ID не найдена.");
            Console.ReadKey();
            return;
        }

        ViewUtils.PrintMessage("Удаляемая компания:");
        ViewUtils.PrintCompanyInfo(company);

        if (ConsoleInput.Confirm($"Вы уверены, что хотите удалить компанию '{company.Name}'? (y/n): "))
        {
            _repo.RemoveCompany(company);
            ViewUtils.PrintMessage("Компания удалена.");
        }
        else
        {
            ViewUtils.PrintMessage("Удаление отменено.");
        }
        Console.ReadKey();
    }

    private void ShowEmployeeMenu()
    {
        while (true)
        {
            ViewUtils.PrintHeader("УПРАВЛЕНИЕ СОТРУДНИКАМИ");
            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Показать сотрудников");
            Console.WriteLine("3. Обновить сотрудника");
            Console.WriteLine("4. Удалить сотрудника");
            Console.WriteLine("5. Назад");

            int choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1: AddEmployee(); break;
                case 2: ListEmployees(); break;
                case 3: UpdateEmployee(); break;
                case 4: DeleteEmployee(); break;
                case 5: return;
                default:
                    ViewUtils.PrintError("Неверный пункт меню.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private void AddEmployee()
    {
        ViewUtils.PrintHeader("ДОБАВЛЕНИЕ СОТРУДНИКА");
        int companyId = ConsoleInput.ReadInt("Введите ID компании: ");

        var company = _repo.GetCompany(companyId);
        if (company == null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Console.ReadKey();
            return;
        }

        string name = ConsoleInput.ReadString("Введите имя сотрудника: ");
        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Имя не может быть пустым.");
        }
        else
        {
            var emp = _repo.AddEmployee(name, company);
            if (emp != null)
            {
                ViewUtils.PrintMessage("Сотрудник успешно добавлен:");
                ViewUtils.PrintEmployeeInfo(emp);
            }
            else
            {
                ViewUtils.PrintError("Не удалось добавить сотрудника.");
            }
        }
        Console.ReadKey();
    }

    private void ListEmployees()
    {
        ViewUtils.PrintHeader("СПИСОК СОТРУДНИКОВ");
        int companyId = ConsoleInput.ReadInt("Введите ID компании для просмотра сотрудников: ");

        var company = _repo.GetCompany(companyId);
        if (company == null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Console.ReadKey();
            return;
        }

        ViewUtils.PrintMessage($"Сотрудники компании '{company.Name}':");
        var employees = _repo.GetEmployees(company).ToList();

        if (employees.Count == 0)
        {
            ViewUtils.PrintMessage("В этой компании нет сотрудников.");
        }
        else
        {
            foreach (var e in employees)
            {
                ViewUtils.PrintEmployeeInfo(e);
            }
        }
        Console.ReadKey();
    }

    private void UpdateEmployee()
    {
        ViewUtils.PrintHeader("ОБНОВЛЕНИЕ СОТРУДНИКА");
        int companyId = ConsoleInput.ReadInt("Введите ID компании: ");

        var company = _repo.GetCompany(companyId);
        if (company == null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Console.ReadKey();
            return;
        }

        int empId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
        var employee = _repo.GetEmployee(empId, companyId);
        if (employee == null)
        {
            ViewUtils.PrintError("Сотрудник с таким ID не найден в данной компании.");
            Console.ReadKey();
            return;
        }

        ViewUtils.PrintMessage("Текущие данные:");
        ViewUtils.PrintEmployeeInfo(employee);

        string newName = ConsoleInput.ReadString("Новое имя: ");
        if (string.IsNullOrWhiteSpace(newName))
        {
            ViewUtils.PrintError("Имя не может быть пустым.");
        }
        else
        {
            var updated = new Employee(newName, empId, company);
            var result = _repo.UpdateEmployee(updated, company);
            if (result != null)
            {
                ViewUtils.PrintMessage("Сотрудник успешно обновлён:");
                ViewUtils.PrintEmployeeInfo(result);
            }
            else
            {
                ViewUtils.PrintError("Не удалось обновить сотрудника.");
            }
        }
        Console.ReadKey();
    }

    private void DeleteEmployee()
    {
        ViewUtils.PrintHeader("УДАЛЕНИЕ СОТРУДНИКА");
        int companyId = ConsoleInput.ReadInt("Введите ID компании: ");

        var company = _repo.GetCompany(companyId);
        if (company == null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Console.ReadKey();
            return;
        }

        int empId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
        var employee = _repo.GetEmployee(empId, companyId);
        if (employee == null)
        {
            ViewUtils.PrintError("Сотрудник не найден.");
            Console.ReadKey();
            return;
        }

        ViewUtils.PrintMessage("Удаляемый сотрудник:");
        ViewUtils.PrintEmployeeInfo(employee);

        if (ConsoleInput.Confirm($"Вы уверены, что хотите удалить сотрудника '{employee.Name}'? (y/n): "))
        {
            _repo.RemoveEmployee(employee, company);
            ViewUtils.PrintMessage("Сотрудник удалён.");
        }
        else
        {
            ViewUtils.PrintMessage("Удаление отменено.");
        }
        Console.ReadKey();
    }
    private void ShowDataView()
    {
        ViewUtils.PrintHeader("ПРОСМОТР ДАННЫХ");
        var companies = _repo.GetCompanies().ToList();

        ViewUtils.PrintMessage($"Всего компаний: {companies.Count}");

        if (companies.Count == 0)
        {
            ViewUtils.PrintMessage("Данных нет.");
        }
        else
        {
            ViewUtils.PrintSeparator();
            foreach (var c in companies)
            {
                ViewUtils.PrintCompanyInfo(c);

                foreach (var e in c.Employees)
                {
                    Console.Write("    ");
                    ViewUtils.PrintEmployeeInfo(e);
                }
            }
        }

        Console.WriteLine();
        ViewUtils.PrintMessage("Нажмите любую клавишу для возврата...");
        Console.ReadKey();
    }

    private void ClearAllData()
    {
        ViewUtils.PrintHeader("ОЧИСТКА ВСЕХ ДАННЫХ");

        if (ConsoleInput.Confirm("Вы уверены, что хотите удалить ВСЕ данные? Это действие необратимо. (y/n): "))
        {
            _repo.Context.Companies.Clear();
            ViewUtils.PrintMessage("Все данные успешно очищены.");
        }
        else
        {
            ViewUtils.PrintMessage("Очистка отменена.");
        }
        Console.ReadKey();
    }
}
