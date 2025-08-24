using Xunit;

namespace CoffeeShopDecorator.Tests
{
    public class CoffeeTests
    {
        [Fact]
        public void SimpleCoffee_ShouldReturn_CorrectCostAndDescription()
        {
            // Arrange
            ICoffee coffee = new SimpleCoffee();

            // Act
            var description = coffee.GetDescription();
            var cost = coffee.Cost();

            // Assert
            Assert.Equal("Simple Coffee", description);
            Assert.Equal(5.0, cost);
        }

        [Fact]
        public void MilkDecorator_ShouldAdd_CostAndDescription()
        {
            // Arrange
            ICoffee simpleCoffee = new SimpleCoffee();
            ICoffee milkCoffee = new MilkDecorator(simpleCoffee);

            // Act
            var description = milkCoffee.GetDescription();
            var cost = milkCoffee.Cost();

            // Assert
            Assert.Equal("Simple Coffee, Milk", description);
            Assert.Equal(6.5, cost); // 5.0 + 1.5
        }

        [Fact]
        public void SugarDecorator_ShouldAdd_CostAndDescription()
        {
            // Arrange
            ICoffee simpleCoffee = new SimpleCoffee();
            ICoffee sugarCoffee = new SugarDecorator(simpleCoffee);

            // Act
            var description = sugarCoffee.GetDescription();
            var cost = sugarCoffee.Cost();

            // Assert
            Assert.Equal("Simple Coffee, Sugar", description);
            Assert.Equal(5.5, cost); // 5.0 + 0.5
        }

        [Fact]
        public void WhippedCreamDecorator_ShouldAdd_CostAndDescription()
        {
            // Arrange
            ICoffee simpleCoffee = new SimpleCoffee();
            ICoffee whippedCoffee = new WhippedCreamDecorator(simpleCoffee);

            // Act
            var description = whippedCoffee.GetDescription();
            var cost = whippedCoffee.Cost();

            // Assert
            Assert.Equal("Simple Coffee, Whipped Cream", description);
            Assert.Equal(7.0, cost); // 5.0 + 2.0
        }

        [Fact]
        public void MultipleDecorators_ShouldAdd_CostAndDescriptionCorrectly()
        {
            // Arrange
            ICoffee complexCoffee = new MilkDecorator(new SugarDecorator(new SimpleCoffee()));

            // Act
            var description = complexCoffee.GetDescription();
            var cost = complexCoffee.Cost();

            // Assert
            Assert.Equal("Simple Coffee, Sugar, Milk", description);
            Assert.Equal(7.0, cost); // 5.0 + 0.5 + 1.5
        }

        [Fact]
        public void ThreeDecorators_ShouldWork_Correctly()
        {
            // Arrange
            ICoffee deluxeCoffee = new WhippedCreamDecorator(
                new MilkDecorator(
                    new SugarDecorator(
                        new SimpleCoffee())));

            // Act
            var description = deluxeCoffee.GetDescription();
            var cost = deluxeCoffee.Cost();

            // Assert
            Assert.Equal("Simple Coffee, Sugar, Milk, Whipped Cream", description);
            Assert.Equal(9.0, cost); // 5.0 + 0.5 + 1.5 + 2.0
        }

        [Fact]
        public void DecoratorOrder_ShouldNotAffect_Cost()
        {
            // Arrange - Different order of decorators
            ICoffee coffee1 = new MilkDecorator(new SugarDecorator(new SimpleCoffee()));
            ICoffee coffee2 = new SugarDecorator(new MilkDecorator(new SimpleCoffee()));

            // Act
            var cost1 = coffee1.Cost();
            var cost2 = coffee2.Cost();

            // Assert - Cost should be the same regardless of order
            Assert.Equal(cost1, cost2);
            Assert.Equal(7.0, cost1); // Both should be 7.0
        }
    }
}