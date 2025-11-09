namespace CalculatorApp;

public class Calculator
{
    private double _a;
    private double _b;
    private char _operation;

    public Calculator(double a, double b, char operation)
    {
        _a = a;
        _b = b;
        _operation = operation;
    }

    public double Calculate()
    {
        return _operation switch
        {
            '+' => _a + _b,
            '-' => _a - _b,
            '*' => _a * _b,
            '/' => _b != 0 ? _a / _b : throw new DivideByZeroException("Cannot divide by zero."),
            _ => throw new ArgumentException($"Invalid operation: {_operation}. Supported operations are: +, -, *, /")
        };
    }

    public double A => _a;
    public double B => _b;
    public char Operation => _operation;
}

