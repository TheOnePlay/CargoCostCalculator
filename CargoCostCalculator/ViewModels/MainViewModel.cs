using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using CargoCostCalculator.Domain.Interfaces;
using CargoCostCalculator.Domain.Models;
using CargoCostCalculator.Infrastructure.Logging;

namespace CargoCostCalculator.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IEnumerable<ICostCalculator> _calculators;
        private readonly ILogger _logger;

        private decimal _weight;
        private decimal _distance;
        private ICostCalculator _selectedCalculator;
        private decimal _calculatedCost;
        private CargoSettings _selectedCargoSettings;
        private string _errorMessage;

        public MainViewModel(IEnumerable<ICostCalculator> calculators, ILogger logger)
        {
            _calculators = calculators;
            _logger = logger;
            Calculators = new ObservableCollection<ICostCalculator>(calculators);
            if (Calculators.Any())
            {
                SelectedCalculator = Calculators.First();
            }
            else
            {
                _logger.Log("Внимание: Калькуляторы не предоставлены.");
            }

            // Инициализация типов грузов
            CargoTypes = Enum.GetValues(typeof(CargoType)).Cast<CargoType>().ToList();
            if (CargoTypes.Any())
            {
                SelectedCargoType = CargoTypes.First();
            }
            else
            {
                _logger.Log("Внимание: Типы грузов не предоставлены.");
            }
        }

        public ObservableCollection<ICostCalculator> Calculators { get; }

        public List<CargoType> CargoTypes { get; }

        public ICostCalculator SelectedCalculator
        {
            get => _selectedCalculator;
            set
            {
                _selectedCalculator = value;
                OnPropertyChanged();
                Calculate();
            }
        }

        public CargoType SelectedCargoType
        {
            get => _selectedCargoSettings.Type;
            set
            {
                _selectedCargoSettings = new CargoSettings(value);
                OnPropertyChanged();
                OnPropertyChanged(nameof(WeightLimit));
                OnPropertyChanged(nameof(DistanceLimit));
                Calculate();
            }
        }

        public decimal Weight
        {
            get => _weight;
            set
            {
                _weight = value;
                OnPropertyChanged();
                Calculate();
            }
        }

        public decimal Distance
        {
            get => _distance;
            set
            {
                _distance = value;
                OnPropertyChanged();
                Calculate();
            }
        }

        public decimal CalculatedCost
        {
            get => _calculatedCost;
            set
            {
                _calculatedCost = value;
                OnPropertyChanged();
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
            }
        }

        public decimal WeightLimit => _selectedCargoSettings.WeightLimit;
        public decimal DistanceLimit => _selectedCargoSettings.DistanceLimit;

        private void Calculate()
        {
            ErrorMessage = string.Empty;

            if ((Weight <= 0 || Distance <= 0))
            {
                CalculatedCost = 0;
                if (Weight <= 0 && Distance <= 0)
                {
                    ErrorMessage = "Введите вес и расстояние для расчета.";
                    _logger.Log("Сброс стоимости: Вес и расстояние не указаны.");
                }
                else if (Weight <= 0)
                {
                    ErrorMessage = "Введите вес для расчета.";
                    _logger.Log("Сброс стоимости: Вес не указан.");
                }
                else
                {
                    ErrorMessage = "Введите расстояние для расчета.";
                    _logger.Log("Сброс стоимости: Расстояние не указано.");
                }
                return;
            }   

            if (SelectedCalculator != null)
            {
                try
                {
                    CalculatedCost = SelectedCalculator.CalculateCost(Weight, Distance, _selectedCargoSettings);
                    _logger.Log($"Рассчитана стоимость с использованием {SelectedCalculator.TransportType} для {_selectedCargoSettings.Type}: {CalculatedCost:C}");
                }
                catch (ArgumentException ex)
                {
                    ErrorMessage = ex.Message;
                    CalculatedCost = 0;
                    _logger.Log($"Ошибка расчета: {ex.Message}");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}