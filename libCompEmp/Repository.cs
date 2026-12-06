using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libCompEmp;

public class Repository : IRepository
{
    private CEFactory? _factory;

    public ApplicationContext Context { get; }

    public Repository(ApplicationContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
    }
    
    public void FactoryRegistration(CEFactory factory)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    public Company? AddCompany(string companyName)
    {
        if (_factory is null)
            return null;

        return _factory.CreateCompany(companyName);
    }

    public int AddCompanies(List<Company> companieslist)
    {
        if (_factory is null)
            return 0;

        if (companieslist is null)
            throw new ArgumentNullException(nameof(companieslist));

        int added = 0;
        foreach (var company in companieslist)
        {
            if (company is null)
                continue;

            var created = _factory.CreateCompany(company.Name);
            if (created is not null)
                added++;
        }
        return added;
    }

    public Company? UpdateCompany(Company company)
    {
        if (company is null)
            throw new ArgumentNullException(nameof(company));

        var existing = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
        if (existing is null)
            return null;

        if (string.IsNullOrWhiteSpace(company.Name))
            throw new ArgumentException("Company name cannot be null or empty.", nameof(company));

        existing.Name = company.Name;
        return existing;
    }

    public void RemoveCompany(Company company)
    {
        if (company is null)
            throw new ArgumentNullException(nameof(company));

        var existing = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
        if (existing is null)
            return;

        foreach (var employee in existing.Employees)
            employee.Company = null;

        Context.Companies.Remove(existing);
    }

    public IEnumerable<Company> GetCompanies()
    {
        return Context.Companies;
    }

    public Company? GetCompany(int id)
    {
        return Context.Companies.FirstOrDefault(c => c.Id == id);
    }

    public Employee? AddEmployee(string employeeName, Company company)
    {
        if (_factory is null)
            return null;

        return _factory.CreateEmployee(employeeName, company);
    }

    public Employee? AddEmployee(string employeeName, int companyId)
    {
        if (_factory is null)
            return null;

        return _factory.CreateEmployee(employeeName, companyId);
    }

    public int AddEmployees(List<Employee> emplist, Company company)
    {
        if (_factory is null)
            return 0;

        if (emplist is null)
            throw new ArgumentNullException(nameof(emplist));
        if (company is null)
            throw new ArgumentNullException(nameof(company));

        int added = 0;
        foreach (var employee in emplist)
        {
            if (employee is null)
                continue;

            var created = _factory.CreateEmployee(employee.Name, company);
            if (created is not null)
                added++;
        }
        return added;
    }

    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        if (employee is null)
            throw new ArgumentNullException(nameof(employee));
        if (company is null)
            throw new ArgumentNullException(nameof(company));

        var existing = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
        if (existing is null)
            return null;

        if (string.IsNullOrWhiteSpace(employee.Name))
            throw new ArgumentException("Employee name cannot be null or empty.", nameof(employee));

        existing.Name = employee.Name;
        return existing;
    }
    public void RemoveEmployee(Employee employee, Company company)
    {
        if (employee is null)
            throw new ArgumentNullException(nameof(employee));
        if (company is null)
            throw new ArgumentNullException(nameof(company));

        var existing = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
        if (existing is null)
            return;

        company.Employees.Remove(existing);
    }
    public IEnumerable<Employee> GetEmployees(Company company)
    {
        if (company is null)
            throw new ArgumentNullException(nameof(company));

        return company.Employees;
    }

    public Employee? GetEmployee(int employeeId, int companyId)
    {
        if (employeeId <= 0 || companyId <= 0)
            return null;

        var company = Context.Companies.FirstOrDefault(c => c.Id == companyId);

        if (company is null)
            return null;

        return company.Employees.FirstOrDefault(e => e.Id == employeeId);
    }
}
