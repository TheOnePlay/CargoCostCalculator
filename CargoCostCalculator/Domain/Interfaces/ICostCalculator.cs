using CargoCostCalculator.Domain.Models;

namespace CargoCostCalculator.Domain.Interfaces
{
    public interface ICostCalculator
    {
        decimal CalculateCost(decimal weight, decimal distance, CargoSettings cargoSettings);
        string TransportType { get; }
    }
}
