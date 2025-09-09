using NUnit.Framework;
using DEmo_Testing_using_NUnit;

namespace CalculatorTests
{
    [TestFixture]
    public class CalculatorTests
    {
        private Calculator calculator;

        [SetUp]
        public void Setup()
        {
            calculator = new Calculator();  // Test fixture setup
        }

        [Test]
        public void Add_ReturnsCorrectSum()
        {
            Assert.AreEqual(5, calculator.Add(2, 3));
        }

        [Test]
        public void Subtract_ReturnsCorrectDifference()
        {
            Assert.AreEqual(1, calculator.Subtract(5, 4));
        }

        [Test]
        public void Multiply_ReturnsCorrectProduct()
        {
            Assert.AreEqual(6, calculator.Multiply(2, 3));
        }

        [Test]
        public void Divide_ReturnsCorrectQuotient()
        {
            Assert.AreEqual(2, calculator.Divide(6, 3));
        }

        [Test]
        public void Divide_ByZero_ThrowsException()
        {
            Assert.Throws<DivideByZeroException>(() => calculator.Divide(5, 0));
        }
    }
}
