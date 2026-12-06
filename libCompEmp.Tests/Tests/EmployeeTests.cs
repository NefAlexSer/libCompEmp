using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class EmployeeTests
{
    private static (ApplicationContext Context, Repository Repo) CreateRepoWithFactory()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        return (context, repo);
    }

    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);

        var company = new Company("TestCompany", 1);
        context.Companies.Add(company);

        var result = repo.AddEmployee("Ivan", company);

        Assert.Null(result);
    }

    [Fact]
    public void AddEmployee_ByCompanyObject()
    {
        var (_, repo) = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;

        var employee = repo.AddEmployee("Ivan", company);

        Assert.NotNull(employee);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Same(company, employee.Company);
        Assert.Contains(employee, company.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompanyId()
    {
        var (_, repo) = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;

        var employee = repo.AddEmployee("Petrov", company.Id);

        Assert.NotNull(employee);
        Assert.Contains(employee, company.Employees);
    }

    [Fact]
    public void AddEmployees_TwoEmployeesToSameCompany()
    {
        var (_, repo) = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;

        var emp1 = repo.AddEmployee("First", company);
        var emp2 = repo.AddEmployee("Second", company);

        Assert.NotNull(emp1);
        Assert.NotNull(emp2);

        Assert.Equal(1, emp1!.Id);
        Assert.Equal(2, emp2!.Id);
    }

    [Fact]
    public void GetAllCompanyEmployees()
    {
        var (_, repo) = CreateRepoWithFactory();
        var company = repo.AddCompany("GetEmps")!;
        repo.AddEmployee("A", company);
        repo.AddEmployee("B", company);
        repo.AddEmployee("C", company);

        var employees = repo.GetEmployees(company).ToList();

        Assert.NotEmpty(employees);
        Assert.Equal(3, employees.Count);
    }

    [Fact]
    public void GetEmployeeById()
    {
        var (_, repo) = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;
        var created = repo.AddEmployee("Ivan", company)!;

        var found = repo.GetEmployee(created.Id, company.Id);

        Assert.NotNull(found);
        Assert.Same(created, found);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(-1, -1)]
    public void GetEmployee_ByInvalidIds(int employeeId, int companyId)
    {
        var (_, repo) = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;
        var employee = repo.AddEmployee("Ivan", company)!;

        var result = repo.GetEmployee(employeeId, companyId);

        Assert.Null(result);
    }

    [Fact]
    public void UpdateEmployee_ChangesNameAndKeepsId()
    {
        var (_, repo) = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;
        var employee = repo.AddEmployee("OldName", company)!;
        int originalId = employee.Id;

        var updatedData = new Employee("NewName", originalId, company);

        var result = repo.UpdateEmployee(updatedData, company);

        Assert.NotNull(result);
        Assert.Equal("NewName", result!.Name);
        Assert.Equal(originalId, result.Id);
    }

    [Fact]
    public void RemoveEmployee()
    {
        var (_, repo) = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;
        var emp1 = repo.AddEmployee("ToRemove", company)!;


        repo.RemoveEmployee(emp1, company);

        Assert.DoesNotContain(emp1, company.Employees);
    }
}
