using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using GJBM.Strings;
using Xunit;

namespace GJBM.Strings.UnitTestXUnit
{
    public class StringManipulatorTest
    {
        [Fact]
        public void ReverseString_Hola_DeberiaSer_aloH()
        {
            // Arrange
            StringManipulator stringManipulator = new StringManipulator();
            string input = "Hola";

            // Act
            string result = stringManipulator.ReverseString(input);

            // Assert
            Assert.Equal("aloH", result);
        }

        [Fact]
        public void ReverseString_Palindromo_DeberiaSerIgual()
        {
            // Arrange
            StringManipulator stringManipulator = new StringManipulator();
            string input = "reconocer";

            // Act
            string result = stringManipulator.ReverseString(input);

            // Assert
            Assert.Equal("reconocer", result);
        }

        [Fact]
        public void ReverseString_Vacio_DeberiaSeguirVacio()
        {
            // Arrange
            StringManipulator stringManipulator = new StringManipulator();
            string input = string.Empty;

            // Act
            string result = stringManipulator.ReverseString(input);

            // Assert
            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public void ReverseString_Null_DeberiaRetornarVacio()
        {
            // Arrange
            StringManipulator stringManipulator = new StringManipulator();
            string input = null;

            // Act
            string result = stringManipulator.ReverseString(input);

            // Assert
            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public void RemoveSpaces_TextoConEspacios_DeberiaQuitarlosTodos()
        {
            // Arrange
            StringManipulator stringManipulator = new StringManipulator();
            string input = "hola mundo";

            // Act
            string result = stringManipulator.RemoveSpaces(input);

            // Assert
            Assert.Equal("holamundo", result);
        }

        [Fact]
        public void RemoveSpaces_EspaciosYTabsYLf_DeberiaQuitarlosTodos()
        {
            // Arrange
            StringManipulator stringManipulator = new StringManipulator();
            string input = "  Hola\tmundo \n  ";

            // Act
            string result = stringManipulator.RemoveSpaces(input);

            // Assert
            Assert.Equal("Holamundo", result);
        }

        [Fact]
        public void RemoveSpaces_Vacio_DeberiaSeguirVacio()
        {
            // Arrange
            StringManipulator stringManipulator = new StringManipulator();
            string input = string.Empty;

            // Act
            string result = stringManipulator.RemoveSpaces(input);

            // Assert
            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public void RemoveSpaces_Null_DeberiaRetornarVacio()
        {
            // Arrange
            StringManipulator stringManipulator = new StringManipulator();
            string input = null;

            // Act
            string result = stringManipulator.RemoveSpaces(input);

            // Assert
            Assert.Equal(string.Empty, result);
        }
    }
}
