using System;
using System.Windows;
using CargoCostCalculator.Domain.Interfaces;
using CargoCostCalculator.Infrastructure.Calculators;
using CargoCostCalculator.Infrastructure.Logging;
using CargoCostCalculator.ViewModels;
using Microsoft.Extensions.DependencyInjection;
namespace CargoCostCalculator
{
    public partial class App : Application
    {
        private IServiceProvider _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ConfigureServices();
            var mainWindow = _serviceProvider.GetService<MainWindow>();
            mainWindow.Show();
        }

        private void ConfigureServices()
        {
            var services = new ServiceCollection();

            // Регистрация калькуляторов
            services.AddTransient<ICostCalculator, AirTransportCalculator>();
            services.AddTransient<ICostCalculator, SeaTransportCalculator>();
            services.AddTransient<ICostCalculator, RoadTransportCalculator>();

            // Регистрация логгера
            services.AddSingleton<ILogger, ILogger>();

            // Регистрация ViewModel
            services.AddTransient<MainViewModel>();

            // Регистрация MainWindow
            services.AddTransient<MainWindow>();

            _serviceProvider = services.BuildServiceProvider();
        }
    }
}
