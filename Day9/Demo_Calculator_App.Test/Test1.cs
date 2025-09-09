using Microsoft.VisualStudio.TestTools.UnitTesting;
using Demo_Calculator_App;
namespace CalculatorApp.Tests
{
    [TestClass]
    public class CalculatorTests
    {
        [TestMethod]
        public void Add_TwoNumbers_ReturnsSum()
        {
            var calc = new Calculator();
            int result = calc.Add(3, 5);
            Assert.AreEqual(8, result);
        }

        [TestMethod]
        public void Divide_ValidNumbers_ReturnsQuotient()
        {
            var calc = new Calculator();
            int result = calc.Divide(10, 2);
            Assert.AreEqual(5, result);
        }

        [TestMethod]
        [ExpectedException(typeof(DivideByZeroException))]
        public void Divide_ByZero_ThrowsException()
        {
            var calc = new Calculator();
            calc.Divide(10, 0);
        }
    }
}