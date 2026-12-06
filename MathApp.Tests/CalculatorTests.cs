using MathApp;
using Xunit;

namespace MathApp.Tests;

public class CalculatorTests
{
    [Fact]
    public void Add_ReturnsCorrectSum()
    {
        var calc = new Calculator();
        Assert.Equal(5, calc.Add(2, 3));
        Assert.Equal(0, calc.Add(-1, 1));
    }

    [Fact]
    public void Subtract_ReturnsCorrectDifference()
    {
        var calc = new Calculator();
        Assert.Equal(1, calc.Subtract(3, 2));
    }
}