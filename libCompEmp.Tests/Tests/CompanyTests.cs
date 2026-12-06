
namespace libCompEmp.Tests.Tests;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using libCompEmp;
using Xunit;


public class CompanyTests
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
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);

        var result = repo.AddCompany("Test");

        Assert.Null(result);
        Assert.Empty(context.Companies);
    }

    [Fact]
    public void AddCompany_WithFactory_CreatesCompanyWithId1AndAddsToContext()
    {
        var (context, repo) = CreateRepoWithFactory();

        var company = repo.AddCompany("Test");

        Assert.NotNull(company);
        Assert.Equal(1, company!.Id);
        Assert.Equal("Test", company.Name);
        Assert.Contains(company, context.Companies);
        Assert.Single(context.Companies);
    }

    [Fact]
    public void AddCompanies_ThreeCompanies_AssignsSequentialIds()
    {
        var (context, repo) = CreateRepoWithFactory();

        var c1 = repo.AddCompany("Company 1");
        var c2 = repo.AddCompany("Company 2");
        var c3 = repo.AddCompany("Company 3");

        Assert.NotNull(c1);
        Assert.NotNull(c2);
        Assert.NotNull(c3);

        Assert.Equal(1, c1!.Id);
        Assert.Equal(2, c2!.Id);
        Assert.Equal(3, c3!.Id);
    }

    [Fact]
    public void GetCompanies_ReturnsAllCreatedCompanies()
    {
        var (context, repo) = CreateRepoWithFactory();
        repo.AddCompany("A");
        repo.AddCompany("B");

        var companies = repo.GetCompanies().ToList();

        Assert.NotEmpty(companies);
        Assert.Equal(2, companies.Count);
        Assert.Equal(context.Companies.Count, companies.Count);
    }

    [Fact]
    public void GetCompany_ByCorrectId_ReturnsSameCompany()
    {
        var (_, repo) = CreateRepoWithFactory();
        var created = repo.AddCompany("A")!;

        var found = repo.GetCompany(created.Id);

        Assert.NotNull(found);
        Assert.Same(created, found);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GetCompany_ByInvalidId_ReturnsNull(int invalidId)
    {
        var (_, repo) = CreateRepoWithFactory();
        repo.AddCompany("Existing");

        var result = repo.GetCompany(invalidId);

        Assert.Null(result);
    }

    [Fact]
    public void UpdateCompany_ChangesNameAndKeepsId()
    {
        var (context, repo) = CreateRepoWithFactory();
        var company = repo.AddCompany("OldName")!;
        int originalId = company.Id;

        var updated = new Company("NewName", originalId);

        var result = repo.UpdateCompany(updated);

        Assert.NotNull(result);
        Assert.Equal("NewName", result!.Name);
        Assert.Equal(originalId, result.Id);

        var inContext = context.Companies.First(c => c.Id == originalId);
        Assert.Equal("NewName", inContext.Name);
    }

    [Fact]
    public void RemoveCompany_RemovesCompanyAndDetachesEmployees()
    {
        var (context, repo) = CreateRepoWithFactory();
        var company = repo.AddCompany("ToDelete")!;
        var emp1 = repo.AddEmployee("Ivan", company)!;
        var emp2 = repo.AddEmployee("Petrov", company)!;
        int companyId = company.Id;

        Assert.Equal(2, company.Employees.Count);

        repo.RemoveCompany(company);

        Assert.DoesNotContain(company, context.Companies);
        Assert.Empty(context.Companies);

        Assert.Null(repo.GetCompany(companyId));

        Assert.Null(emp1.Company);
        Assert.Null(emp2.Company);
    }
}