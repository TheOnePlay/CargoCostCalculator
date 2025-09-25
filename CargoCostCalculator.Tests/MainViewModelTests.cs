// CargoCostCalculator.Tests/MainViewModelTests.cs
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using CargoCostCalculator.Domain.Interfaces;
using CargoCostCalculator.ViewModels;
using CargoCostCalculator.Domain.Models;
using System.Collections.Generic;
using System;
using CargoCostCalculator.Infrastructure.Logging;

namespace CargoCostCalculator.Tests
{
    [TestClass]
    public class MainViewModelTests
    {
        private readonly Mock<ICostCalculator> _calculatorMock;
        private readonly Mock<ILogger> _loggerMock;
        private readonly MainViewModel _viewModel;

        public MainViewModelTests()
        {
            // Настройка мока для ICostCalculator
            _calculatorMock = new Mock<ICostCalculator>();
            _calculatorMock.Setup(c => c.TransportType).Returns("Тестовый транспорт");
            _calculatorMock.Setup(c => c.CalculateCost(It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<CargoSettings>()))
                .Returns(1000m);

            _loggerMock = new Mock<ILogger>();

            // Создаем коллекцию калькуляторов с одним мок-объектом
            var calculators = new List<ICostCalculator> { _calculatorMock.Object };

            // Создаем ViewModel
            _viewModel = new MainViewModel(calculators, _loggerMock.Object);
        }

        [TestMethod]
        public void MainViewModel_WhenWeightIsZero_SetsCalculatedCostToZero()
        {
            // Arrange
            _viewModel.Weight = 0m;
            _viewModel.Distance = 100m;

            // Act
            // (Calculate вызывается автоматически через сеттер)

            // Assert
            Assert.AreEqual(0m, _viewModel.CalculatedCost);
            Assert.AreEqual("Введите вес для расчета.", _viewModel.ErrorMessage);
        }

        [TestMethod]
        public void MainViewModel_WhenDistanceIsZero_SetsCalculatedCostToZero()
        {
            // Arrange
            _viewModel.Weight = 100m;
            _viewModel.Distance = 0m;

            // Act
            // (Calculate вызывается автоматически через сеттер)

            // Assert
            Assert.AreEqual(0m, _viewModel.CalculatedCost);
            Assert.AreEqual("Введите расстояние для расчета.", _viewModel.ErrorMessage);
        }

        [TestMethod]
        public void MainViewModel_WhenWeightAndDistanceAreValid_CalculatesCost()
        {
            // Arrange
            _viewModel.Weight = 100m;
            _viewModel.Distance = 200m;

            // Act
            // (Calculate вызывается автоматически через сеттер)

            // Assert
            Assert.AreEqual(1000m, _viewModel.CalculatedCost); // Возвращаемое значение мока
            Assert.AreEqual("", _viewModel.ErrorMessage);
        }

        [TestMethod]
        public void MainViewModel_WhenValidationFails_SetsCalculatedCostToZero()
        {
            // Arrange
            _calculatorMock.Setup(c => c.CalculateCost(It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<CargoSettings>()))
                .Throws(new ArgumentException("Тестовая ошибка валидации"));
            _viewModel.Weight = 100m;
            _viewModel.Distance = 200m;

            // Act
            // (Calculate вызывается автоматически через сеттер)

            // Assert
            Assert.AreEqual(0m, _viewModel.CalculatedCost);
            Assert.AreEqual("Тестовая ошибка валидации", _viewModel.ErrorMessage);
        }
    }
}