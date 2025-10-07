using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GJBM.Temperature;
using Microsoft.VisualStudio.TestTools.UnitTesting;


namespace GJBM.Temperatura.UnitTestMSTest
{
    [TestClass()]
    public class TemperaturaTest
    {
        [TestMethod()]
        public void CelsiusToFahrenheit_Convierte_0a32()
        {
            TemperatureConverter temp = new TemperatureConverter();
            double resultado = temp.CelsiusToFahrenheit(0);
            Assert.AreEqual(32, resultado);
        }

        [TestMethod()]
        public void CelsiusToFahrenheit_Convierte_100a212()
        {
            TemperatureConverter temp = new TemperatureConverter();
            double resultado = temp.CelsiusToFahrenheit(100);
            Assert.AreEqual(212, resultado);
        }

        [TestMethod()]
        public void CelsiusToFahrenheit_Menos40_Igual_Menos40()
        {
            TemperatureConverter temp = new TemperatureConverter();
            double resultado = temp.CelsiusToFahrenheit(-40);
            Assert.AreEqual(-40, resultado);
        }

        [TestMethod()]
        public void FahrenheitToCelsius_Convierte_32a0()
        {
            TemperatureConverter temp = new TemperatureConverter();
            double resultado = temp.FahrenheitToCelsius(32);
            Assert.AreEqual(0, resultado);
        }

        [TestMethod()]
        public void FahrenheitToCelsius_Convierte_212a100()
        {
            TemperatureConverter temp = new TemperatureConverter();
            double resultado = temp.FahrenheitToCelsius(212);
            Assert.AreEqual(100, resultado);
        }

        [TestMethod()]
        public void FahrenheitToCelsius_Convierte_98p6a37()
        {
            TemperatureConverter temp = new TemperatureConverter();
            double resultado = temp.FahrenheitToCelsius(98.6);
            Assert.AreEqual(37, resultado, 0.1);
        }
    }
}
