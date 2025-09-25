namespace CargoCostCalculator.Domain.Models
{
    public enum CargoType
    {
        Standart,    // Обычный груз
        Breakable,   // Хрупкий груз
    }

    public class CargoSettings
    {
        public CargoType Type { get; set; }
        public decimal InsuranceMultiplier { get; set; } // Множитель страховки
        public decimal HandlingFee { get; set; }        // Плата за обработку
        public decimal WeightLimit { get; set; }        // Ограничение по весу
        public decimal DistanceLimit { get; set; }      // Ограничение по расстоянию

        public CargoSettings(CargoType type)
        {
            Type = type;
            switch (type)
            {
                case CargoType.Standart:
                    InsuranceMultiplier = 1.0m;
                    HandlingFee = 100m;
                    WeightLimit = 10000m;
                    DistanceLimit = 10000m;
                    break;
                case CargoType.Breakable:
                    InsuranceMultiplier = 1.5m;
                    HandlingFee = 300m;
                    WeightLimit = 5000m;
                    DistanceLimit = 5000m;
                    break;     
            }
        }
    }
}
