using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;

namespace libCompEmp;


public class CEFactory : IDisposable
{
    private readonly Repository _repo;
    private bool _disposed;

    public CEFactory(Repository repository)
    {
        _repo = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Company CreateCompany(string companyName)
    {
        ThrowIfDisposed();

        if (string.IsNullOrWhiteSpace(companyName))
            throw new ArgumentException("Company name cannot be null or empty.", nameof(companyName));

        int newId = GenerateCompanyId(_repo.Context.Companies);

        
        var company = new Company(companyName, newId);

        _repo.Context.Companies.Add(company);

        return company;
    }

    public Employee? CreateEmployee(string employeeName, int companyId)
    {
        ThrowIfDisposed();

        if (string.IsNullOrWhiteSpace(employeeName))
            throw new ArgumentException("Employee name cannot be null or empty.", nameof(employeeName));

        var company = _repo.Context.Companies.FirstOrDefault(c => c.Id == companyId);
        if (company is null)
            return null;

        return CreateEmployeeInternal(employeeName, company);
    }
    public Employee? CreateEmployee(string employeeName, Company company)
    {
        ThrowIfDisposed();

        if (company is null)
            return null;

        if (string.IsNullOrWhiteSpace(employeeName))
            throw new ArgumentException("Employee name cannot be null or empty.", nameof(employeeName));

        return CreateEmployeeInternal(employeeName, company);
    }

    private Employee CreateEmployeeInternal(string employeeName, Company company)
    {
        int newId = GenerateEmployeeId(company);

        var employee = new Employee(employeeName, newId, company);

        company.Employees.Add(employee);

        return employee;
    }
    private static int GenerateCompanyId(ObservableCollection<Company> companies)
    {
        if (companies.Count == 0)
            return 1;

        return companies.Max(c => c.Id) + 1;
    }

    private static int GenerateEmployeeId(Company company)
    {
        if (company.Employees.Count == 0)
            return 1;

        return company.Employees.Max(e => e.Id) + 1;
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(CEFactory));
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
