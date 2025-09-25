using CargoCostCalculator.Domain.Interfaces;
using CargoCostCalculator.Domain.Models;
using System;

namespace CargoCostCalculator.Infrastructure.Calculators
{
    public class AirTransportCalculator : ICostCalculator
    {
        public string TransportType => "Воздушный транспорт";

        public decimal CalculateCost(decimal weight, decimal distance, CargoSettings cargoSettings)
        {
            ValidateLimits(weight, distance, cargoSettings);

            // Базовая стоимость + стоимость за кг + стоимость за км + страховка + обработка
            decimal baseCost = 1000m;
            decimal weightCost = weight * 15m;
            decimal distanceCost = distance * 2m;
            decimal insuranceCost = (baseCost + weightCost + distanceCost) * (cargoSettings.InsuranceMultiplier - 1);
            decimal totalCost = baseCost + weightCost + distanceCost + insuranceCost + cargoSettings.HandlingFee;

            return totalCost;
        }

        private void ValidateLimits(decimal weight, decimal distance, CargoSettings cargoSettings)
        {
            if (weight > cargoSettings.WeightLimit)
                throw new ArgumentException($"Вес превышает допустимый предел в {cargoSettings.WeightLimit} кг для {cargoSettings.Type}");
            if (distance > cargoSettings.DistanceLimit)
                throw new ArgumentException($"Расстояние превышает допустимый предел в {cargoSettings.DistanceLimit} км для {cargoSettings.Type}");
        }
    }
}
