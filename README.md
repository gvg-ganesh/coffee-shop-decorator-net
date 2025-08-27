<<<<<<< HEAD
Set-Content -Path "README.md" -Value @'
# Coffee Shop Decorator Pattern Implementation

## Assignment Details
- Student: Gumma Venkata Ganesh
- ID: 112201031
- Assignment: #23 - Decorator – Coffee Shop (.NET)
- Course: CS5617-S-2025

## Overview
This project demonstrates the implementation of the Decorator Design Pattern in C# for a coffee shop scenario. The pattern allows dynamically adding new functionality (like ingredients) to objects (coffee types) without modifying their structure.

## Design Pattern: Decorator
The Decorator pattern is a structural design pattern that lets you attach new behaviors to objects by placing these objects inside special wrapper objects that contain the behaviors.

### Key Components
1. `ICoffee`: The component interface that defines operations for all concrete components and decorators.
2. `SimpleCoffee`: The concrete component that implements the basic coffee.
3. `CoffeeDecorator`: The abstract decorator class that implements `ICoffee` and contains a reference to a wrapped `ICoffee` object.
4. `MilkDecorator`, `SugarDecorator`, `WhippedCreamDecorator`: Concrete decorators that add specific functionality (ingredients) to the coffee.

## How to Run

### Prerequisites
- .NET 8.0 SDK or later

### Running the Application
```bash
# Navigate to the project directory
cd CoffeeShopDecorator

# Restore dependencies
dotnet restore

# Run the application
=======
Set-Content -Path "README.md" -Value @'
# Coffee Shop Decorator Pattern Implementation

## Assignment Details
- Student: Gumma Venkata Ganesh
- ID: 112201031
- Assignment: #23 - Decorator – Coffee Shop (.NET)
- Course: CS5617-S-2025

## Overview
This project demonstrates the implementation of the Decorator Design Pattern in C# for a coffee shop scenario. The pattern allows dynamically adding new functionality (like ingredients) to objects (coffee types) without modifying their structure.

## Design Pattern: Decorator
The Decorator pattern is a structural design pattern that lets you attach new behaviors to objects by placing these objects inside special wrapper objects that contain the behaviors.

### Key Components
1. `ICoffee`: The component interface that defines operations for all concrete components and decorators.
2. `SimpleCoffee`: The concrete component that implements the basic coffee.
3. `CoffeeDecorator`: The abstract decorator class that implements `ICoffee` and contains a reference to a wrapped `ICoffee` object.
4. `MilkDecorator`, `SugarDecorator`, `WhippedCreamDecorator`: Concrete decorators that add specific functionality (ingredients) to the coffee.

## How to Run

### Prerequisites
- .NET 8.0 SDK or later

### Running the Application
```bash
# Navigate to the project directory
cd CoffeeShopDecorator

# Restore dependencies
dotnet restore

# Run the application
>>>>>>> a1110b3e82993814900a23fe626300d04169b9e2
dotnet run