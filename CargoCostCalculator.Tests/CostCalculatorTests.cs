// CargoCostCalculator.Tests/CostCalculatorTests.cs
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using CargoCostCalculator.Infrastructure.Calculators;
using CargoCostCalculator.Domain.Models;

namespace CargoCostCalculator.Tests
{
    [TestClass]
    public class CostCalculatorTests
    {
        [TestMethod]
        public void AirTransportCalculator_CalculateCost_ReturnsCorrectCost()
        {
            // Arrange
            var calculator = new AirTransportCalculator();
            var cargoSettings = new CargoSettings(CargoType.Standart);
            decimal weight = 100m;
            decimal distance = 200m;

            // Act
            decimal cost = calculator.CalculateCost(weight, distance, cargoSettings);

            // Assert
            // Базовая стоимость: 1000 + (вес * 15) + (расстояние * 2) + обработка (100) = 1000 + 1500 + 400 + 100 = 3000
            Assert.AreEqual(3000m, cost);
        }

        [TestMethod]
        public void SeaTransportCalculator_CalculateCost_ReturnsCorrectCost()
        {
            // Arrange
            var calculator = new SeaTransportCalculator();
            var cargoSettings = new CargoSettings(CargoType.Standart);
            decimal weight = 100m;
            decimal distance = 200m;

            // Act
            decimal cost = calculator.CalculateCost(weight, distance, cargoSettings);

            // Assert
            // Базовая стоимость: 500 + (вес * 5) + (расстояние * 1) + обработка (100) = 500 + 500 + 200 + 100 = 1300
            Assert.AreEqual(1300m, cost);
        }

        [TestMethod]
        public void RoadTransportCalculator_CalculateCost_ReturnsCorrectCost()
        {
            // Arrange
            var calculator = new RoadTransportCalculator();
            var cargoSettings = new CargoSettings(CargoType.Standart);
            decimal weight = 100m;
            decimal distance = 200m;

            // Act
            decimal cost = calculator.CalculateCost(weight, distance, cargoSettings);

            // Assert
            // Базовая стоимость: 300 + (вес * 10) + (расстояние * 1.5) + обработка (100) = 300 + 1000 + 300 + 100 = 1700
            Assert.AreEqual(1700m, cost);
        }

        [TestMethod]
        public void AirTransportCalculator_WithFragileCargo_ReturnsCorrectCost()
        {
            // Arrange
            var calculator = new AirTransportCalculator();
            var cargoSettings = new CargoSettings(CargoType.Breakable);
            decimal weight = 100m;
            decimal distance = 200m;

            // Act
            decimal cost = calculator.CalculateCost(weight, distance, cargoSettings);

            // Assert
            // Базовая стоимость: 1000 + (вес * 15) + (расстояние * 2) = 1000 + 1500 + 400 = 2900
            // Страховка: 2900 * (1.5 - 1) = 1450
            // Обработка: 300
            // Итого: 2900 + 1450 + 300 = 4650
            Assert.AreEqual(4650m, cost);
        }

        [TestMethod]
        public void AirTransportCalculator_WhenWeightExceedsLimit_ThrowsException()
        {
            // Arrange
            var calculator = new AirTransportCalculator();
            var cargoSettings = new CargoSettings(CargoType.Breakable); // Максимальный вес: 5000 кг
            decimal weight = 6000m; // Превышает лимит
            decimal distance = 1000m;

            // Act & Assert
            var exception = Assert.ThrowsException<ArgumentException>(() => calculator.CalculateCost(weight, distance, cargoSettings));
            Assert.AreEqual($"Вес превышает допустимый предел в {cargoSettings.WeightLimit} кг для {cargoSettings.Type}", exception.Message);
        }

        [TestMethod]
        public void AirTransportCalculator_WhenDistanceExceedsLimit_ThrowsException()
        {
            // Arrange
            var calculator = new AirTransportCalculator();
            var cargoSettings = new CargoSettings(CargoType.Breakable); // Максимальное расстояние: 5000 км
            decimal weight = 1000m;
            decimal distance = 6000m; // Превышает лимит

            // Act & Assert
            var exception = Assert.ThrowsException<ArgumentException>(() => calculator.CalculateCost(weight, distance, cargoSettings));
            Assert.AreEqual($"Расстояние превышает допустимый предел в {cargoSettings.DistanceLimit} км для {cargoSettings.Type}", exception.Message);
        }
    }
}