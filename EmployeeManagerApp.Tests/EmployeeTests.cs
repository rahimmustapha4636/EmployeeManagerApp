using EmployeeManagerApp.Models;
using NUnit.Framework;

namespace EmployeeManagerApp.Tests;

[TestFixture]
public class EmployeeTests
{
    [Test]
    public void CalculateAnnualBonus_ValidSalary_ReturnsTenPercent()
    {
        // Arrange
        var employee = new Employee
        {
            FullName = "Jane Doe",
            Department = "Engineering",
            Salary = 60000m
        };

        // Act
        var bonus = employee.CalculateAnnualBonus();

        // Assert
        Assert.That(bonus, Is.EqualTo(6000m));
    }

    [Test]
    public void CalculateAnnualBonus_NegativeSalary_ThrowsArgumentException()
    {
        // Arrange
        var employee = new Employee
        {
            FullName = "John Doe",
            Department = "Engineering",
            Salary = -5000m
        };

        // Act
        TestDelegate act = () => employee.CalculateAnnualBonus();

        // Assert
        Assert.That(act, Throws.TypeOf<ArgumentException>()
            .With.Message.EqualTo("Salary cannot be negative."));
    }
}
