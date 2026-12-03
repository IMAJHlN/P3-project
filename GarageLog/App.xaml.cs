using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using GarageLog.Core.Interfaces;
using GarageLog.Infrastructure.Data;
using GarageLog.Infrastructure.Repositories;
using GarageLog.WPF.ViewModels;

namespace GarageLog.WPF
{
	public partial class App : Application
	{
		private ServiceProvider _serviceProvider;

		public App()
		{
			var services = new ServiceCollection();
			ConfigureServices(services);
			_serviceProvider = services.BuildServiceProvider();
		}

		private void ConfigureServices(ServiceCollection services)
		{
			services.AddDbContext<GarageLogDbContext>();
			services.AddTransient<IVehicleRepository, VehicleRepository>();
			services.AddTransient<IServiceRecordRepository, ServiceRecordRepository>();
			services.AddTransient<IFuelEntryRepository, FuelEntryRepository>();
			services.AddTransient<MainViewModel>();
			services.AddTransient<MainWindow>();
		}

		private void Application_Startup(object sender, StartupEventArgs e)
		{
			try
			{

				var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
				Application.Current.MainWindow = mainWindow;
				mainWindow.Show();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Bład przy starcie\n" + ex.Message, "Krytyczny Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
	}
}