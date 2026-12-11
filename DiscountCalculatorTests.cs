
using System;
using Xunit;
using ShoppingApp;

namespace ShoppingApp.Tests
{
    public class DiscountCalculatorTests
    {
        private readonly DiscountCalculator calculator = new DiscountCalculator();

        // Test 1: Standard Discount
        [Fact]
        public void CalculateFinalPrice_With10PercentDiscount_Returns900()
        {
            decimal result = calculator.CalculateFinalPrice(1000, 10);

            Assert.Equal(900, result);
        }

        // Test 2: Zero Discount
        [Fact]
        public void CalculateFinalPrice_WithZeroDiscount_ReturnsOriginalPrice()
        {
            decimal result = calculator.CalculateFinalPrice(1000, 0);

            Assert.Equal(1000, result);
        }

        // Test 3: Invalid Discount Exception
        [Fact]
        public void CalculateFinalPrice_WithDiscountAbove100_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(1000, 120));
        }

        // Test 4: Negative Price Exception
        [Fact]
        public void CalculateFinalPrice_WithNegativePrice_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(-100, 10));
        }
    }
}
