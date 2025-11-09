# Part One and Part Two Projects

Two independent C# projects with NUnit tests.

## Project Structure

```
Part one/
├── PartOne/          # Geometric shapes project
│   ├── Shapes.cs
│   ├── Tests.cs
│   └── ShapesLibrary.Tests.csproj
│
└── PartTwo/         # Calculator project
    ├── Calculator.cs
    ├── CalculatorTests.cs
    └── Calculator.Tests.csproj
```

## Requirements

- .NET SDK 8.0 or higher
- NUnit (installed via NuGet)

## Part One - Geometric Shapes

Classes: Sphere, Cylinder, Rectangle, Cube implementing `IShape` interface.

### Run Tests
```bash
cd PartOne
dotnet test ShapesLibrary.Tests.csproj
```

### Build
```bash
cd PartOne
dotnet build ShapesLibrary.Tests.csproj
```

**Tests:** 12 test cases

## Part Two - Calculator

Calculator class for arithmetic operations (+, -, *, /).

### Run Tests
```bash
cd PartTwo
dotnet test Calculator.Tests.csproj
```

### Build
```bash
cd PartTwo
dotnet build Calculator.Tests.csproj
```

**Tests:** 38 test cases (including division by zero and invalid operations)

## Quick Start

Run all tests from root directory:
```bash
# Part One tests
cd PartOne && dotnet test && cd ..

# Part Two tests
cd PartTwo && dotnet test && cd ..
```
