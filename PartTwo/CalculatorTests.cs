using NUnit.Framework;
using CalculatorApp;

namespace CalculatorTests;

[TestFixture]
public class CalculatorTests
{
    [Test]
    public void Calculate_Addition_PositiveNumbers_ReturnsCorrectResult()
    {
        // Arrange
        var calculator = new Calculator(10, 5, '+');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(15));
    }

    [Test]
    public void Calculate_Addition_NegativeNumbers_ReturnsCorrectResult()
    {
        // Arrange
        var calculator = new Calculator(-10, -5, '+');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(-15));
    }

    [Test]
    public void Calculate_Addition_MixedSigns_ReturnsCorrectResult()
    {
        // Arrange
        var calculator = new Calculator(10, -5, '+');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(5));
    }

    [Test]
    public void Calculate_Addition_WithZero_ReturnsCorrectResult()
    {
        // Arrange
        var calculator = new Calculator(10, 0, '+');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(10));
    }

    [Test]
    public void Calculate_Addition_DecimalNumbers_ReturnsCorrectResult()
    {
        // Arrange
        var calculator = new Calculator(10.5, 5.3, '+');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(15.8).Within(0.0001));
    }

    [Test]
    public void Calculate_Addition_LargeNumbers_ReturnsCorrectResult()
    {
        // Arrange
        var calculator = new Calculator(1000000, 2000000, '+');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(3000000));
    }

    [Test]
    public void Calculate_Subtraction_PositiveNumbers_ReturnsCorrectResult()
    {
        // Arrange
        var calculator = new Calculator(10, 5, '-');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(5));
    }

    [Test]
    public void Calculate_Subtraction_NegativeResult_ReturnsCorrectResult()
    {
        // Arrange
        var calculator = new Calculator(5, 10, '-');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(-5));
    }

    [Test]
    public void Calculate_Subtraction_NegativeNumbers_ReturnsCorrectResult()
    {
        // Arrange
        var calculator = new Calculator(-10, -5, '-');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(-5));
    }

    [Test]
    public void Calculate_Subtraction_WithZero_ReturnsCorrectResult()
    {
        // Arrange
        var calculator = new Calculator(10, 0, '-');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(10));
    }

    [Test]
    public void Calculate_Subtraction_FromZero_ReturnsCorrectResult()
    {
        // Arrange
        var calculator = new Calculator(0, 10, '-');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(-10));
    }

    [Test]
    public void Calculate_Subtraction_DecimalNumbers_ReturnsCorrectResult()
    {
        // Arrange
        var calculator = new Calculator(10.5, 5.3, '-');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(5.2).Within(0.0001));
    }

    [Test]
    public void Calculate_Multiplication_PositiveNumbers_ReturnsCorrectResult()
    {
        // Arrange
        var calculator = new Calculator(10, 5, '*');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(50));
    }

    [Test]
    public void Calculate_Multiplication_WithZero_ReturnsZero()
    {
        // Arrange
        var calculator = new Calculator(10, 0, '*');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void Calculate_Multiplication_NegativeNumbers_ReturnsPositiveResult()
    {
        // Arrange
        var calculator = new Calculator(-10, -5, '*');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(50));
    }

    [Test]
    public void Calculate_Multiplication_MixedSigns_ReturnsNegativeResult()
    {
        // Arrange
        var calculator = new Calculator(-10, 5, '*');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(-50));
    }

    [Test]
    public void Calculate_Multiplication_DecimalNumbers_ReturnsCorrectResult()
    {
        // Arrange
        var calculator = new Calculator(10.5, 2, '*');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(21));
    }

    [Test]
    public void Calculate_Multiplication_ByOne_ReturnsOriginalNumber()
    {
        // Arrange
        var calculator = new Calculator(10, 1, '*');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(10));
    }

    [Test]
    public void Calculate_Multiplication_LargeNumbers_ReturnsCorrectResult()
    {
        // Arrange
        var calculator = new Calculator(1000, 2000, '*');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(2000000));
    }

    [Test]
    public void Calculate_Division_PositiveNumbers_ReturnsCorrectResult()
    {
        // Arrange
        var calculator = new Calculator(10, 5, '/');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(2));
    }

    [Test]
    public void Calculate_Division_DecimalResult_ReturnsCorrectResult()
    {
        // Arrange
        var calculator = new Calculator(7, 2, '/');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(3.5));
    }

    [Test]
    public void Calculate_Division_NegativeNumbers_ReturnsPositiveResult()
    {
        // Arrange
        var calculator = new Calculator(-10, -5, '/');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(2));
    }

    [Test]
    public void Calculate_Division_MixedSigns_ReturnsNegativeResult()
    {
        // Arrange
        var calculator = new Calculator(-10, 5, '/');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(-2));
    }

    [Test]
    public void Calculate_Division_DecimalNumbers_ReturnsCorrectResult()
    {
        // Arrange
        var calculator = new Calculator(10.5, 2.5, '/');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(4.2).Within(0.0001));
    }

    [Test]
    public void Calculate_Division_ByOne_ReturnsOriginalNumber()
    {
        // Arrange
        var calculator = new Calculator(10, 1, '/');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(10));
    }

    [Test]
    public void Calculate_Division_SmallNumbers_ReturnsCorrectResult()
    {
        // Arrange
        var calculator = new Calculator(1, 2, '/');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(0.5));
    }

    [Test]
    public void Calculate_Division_ByZero_ThrowsDivideByZeroException()
    {
        // Arrange
        var calculator = new Calculator(10, 0, '/');

        // Act & Assert
        var ex = Assert.Throws<DivideByZeroException>(() => calculator.Calculate());
        Assert.That(ex!.Message, Does.Contain("Cannot divide by zero"));
    }

    [Test]
    public void Calculate_Division_NegativeNumberByZero_ThrowsDivideByZeroException()
    {
        // Arrange
        var calculator = new Calculator(-10, 0, '/');

        // Act & Assert
        Assert.Throws<DivideByZeroException>(() => calculator.Calculate());
    }

    [Test]
    public void Calculate_Division_ZeroByZero_ThrowsDivideByZeroException()
    {
        // Arrange
        var calculator = new Calculator(0, 0, '/');

        // Act & Assert
        Assert.Throws<DivideByZeroException>(() => calculator.Calculate());
    }

    [Test]
    public void Calculate_InvalidOperation_ThrowsArgumentException()
    {
        // Arrange
        var calculator = new Calculator(10, 5, '%');

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() => calculator.Calculate());
        Assert.That(ex!.Message, Does.Contain("Invalid operation"));
    }

    [Test]
    public void Calculate_InvalidOperation_WithLetter_ThrowsArgumentException()
    {
        // Arrange
        var calculator = new Calculator(10, 5, 'x');

        // Act & Assert
        Assert.Throws<ArgumentException>(() => calculator.Calculate());
    }

    [Test]
    public void Calculate_InvalidOperation_WithSpecialCharacter_ThrowsArgumentException()
    {
        // Arrange
        var calculator = new Calculator(10, 5, '@');

        // Act & Assert
        Assert.Throws<ArgumentException>(() => calculator.Calculate());
    }

    [Test]
    public void Calculator_Properties_ReturnCorrectValues()
    {
        // Arrange
        var calculator = new Calculator(10, 5, '+');

        // Act & Assert
        Assert.That(calculator.A, Is.EqualTo(10));
        Assert.That(calculator.B, Is.EqualTo(5));
        Assert.That(calculator.Operation, Is.EqualTo('+'));
    }

    [Test]
    public void Calculate_Addition_VeryLargeNumbers_ReturnsCorrectResult()
    {
        // Arrange
        var calculator = new Calculator(double.MaxValue / 2, double.MaxValue / 2, '+');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.GreaterThan(0));
    }

    [Test]
    public void Calculate_Subtraction_VerySmallNumbers_ReturnsCorrectResult()
    {
        // Arrange
        var calculator = new Calculator(0.0001, 0.0002, '-');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(-0.0001).Within(0.0000001));
    }

    [Test]
    public void Calculate_Multiplication_ByZero_ReturnsZero()
    {
        // Arrange
        var calculator = new Calculator(0, 100, '*');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void Calculate_Division_ZeroByNonZero_ReturnsZero()
    {
        // Arrange
        var calculator = new Calculator(0, 5, '/');

        // Act
        var result = calculator.Calculate();

        // Assert
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void Calculate_AllOperations_WithSameNumbers_ReturnsDifferentResults()
    {
        // Arrange
        var addCalc = new Calculator(10, 5, '+');
        var subCalc = new Calculator(10, 5, '-');
        var mulCalc = new Calculator(10, 5, '*');
        var divCalc = new Calculator(10, 5, '/');

        // Act
        var addResult = addCalc.Calculate();
        var subResult = subCalc.Calculate();
        var mulResult = mulCalc.Calculate();
        var divResult = divCalc.Calculate();

        // Assert
        Assert.That(addResult, Is.EqualTo(15));
        Assert.That(subResult, Is.EqualTo(5));
        Assert.That(mulResult, Is.EqualTo(50));
        Assert.That(divResult, Is.EqualTo(2));
    }
}

