namespace ChessMSTesting
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using chess;

    [TestClass]
    public class ChessValidatorTests
    {
        [TestMethod]
        public void Valid_MiddlePosition()
        {
            Assert.IsTrue(ChessValidator.IsValidPosition(4, 5));
        }

        [TestMethod]
        public void Boundary_MinValues()
        {
            Assert.IsTrue(ChessValidator.IsValidPosition(1, 1));
        }

        [TestMethod]
        public void Boundary_MaxValues()
        {
            Assert.IsTrue(ChessValidator.IsValidPosition(8, 8));
        }

        [TestMethod]
        public void Row_BelowRange()
        {
            Assert.IsFalse(ChessValidator.IsValidPosition(0, 5));
        }

        [TestMethod]
        public void Row_AboveRange()
        {
            Assert.IsFalse(ChessValidator.IsValidPosition(9, 5));
        }

        [TestMethod]
        public void Column_BelowRange()
        {
            Assert.IsFalse(ChessValidator.IsValidPosition(5, 0));
        }

        [TestMethod]
        public void Column_AboveRange()
        {
            Assert.IsFalse(ChessValidator.IsValidPosition(5, 9));
        }
    }
}
