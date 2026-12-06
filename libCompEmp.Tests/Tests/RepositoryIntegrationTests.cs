using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void CreateCompaniesAndEmployees()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var techCorp = repo.AddCompany("TechCorp")!;
        var softStudio = repo.AddCompany("SoftStudio")!;

        var ivan = repo.AddEmployee("Ivan", techCorp)!;
        var maria = repo.AddEmployee("Maria", techCorp)!;

        var alex = repo.AddEmployee("Alex", softStudio)!;


        Assert.Contains(techCorp, context.Companies);
        Assert.Contains(softStudio, context.Companies);

        Assert.Contains(ivan, techCorp.Employees);
        Assert.Contains(maria, techCorp.Employees);

        Assert.Contains(alex, softStudio.Employees);

        Assert.Same(techCorp, repo.GetCompany(techCorp.Id));
        Assert.Same(softStudio, repo.GetCompany(softStudio.Id));

        Assert.Same(ivan, repo.GetEmployee(ivan.Id, techCorp.Id));
        Assert.Same(maria, repo.GetEmployee(maria.Id, techCorp.Id));
        Assert.Same(alex, repo.GetEmployee(alex.Id, softStudio.Id));

        var techEmployees = repo.GetEmployees(techCorp).ToList();
        Assert.Contains(ivan, techEmployees);
        Assert.Contains(maria, techEmployees);

        var softEmployees = repo.GetEmployees(softStudio).ToList();
        Assert.Contains(alex, softEmployees);
    }

    [Fact]
    public void RemoveCompanyWithEmployees()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("CascadeCompany")!;
        var emp1 = repo.AddEmployee("Employee 1", company)!;
        var emp2 = repo.AddEmployee("Employee 2", company)!;

        int companyId = company.Id;
        int emp1Id = emp1.Id;

        repo.RemoveCompany(company);

        Assert.Null(repo.GetCompany(companyId));
        Assert.DoesNotContain(company, context.Companies);

        Assert.Null(repo.GetEmployee(emp1Id, companyId));
        Assert.Null(repo.GetEmployee(emp2.Id, companyId));

        Assert.Null(emp1.Company);
        Assert.Null(emp2.Company);
    }
}
