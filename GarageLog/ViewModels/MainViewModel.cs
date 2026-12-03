using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using GarageLog.WPF.Helpers;

namespace GarageLog.WPF.ViewModels
{
	public class MainViewModel : ViewModelBase
	{
		private string _currentViewText = "Wybierz opcję z menu.";

		public string CurrentViewText
		{
			get { return _currentViewText; }
			set
			{
				_currentViewText = value;
				OnPropertyChanged();
			}
		}

		public ICommand ShowVehiclesCommand { get; }
		public ICommand ShowServicesCommand { get; }
		public ICommand ShowFuelCommand { get; }

		public MainViewModel()
		{
			ShowVehiclesCommand = new RelayCommand(o => CurrentViewText = "Lista pojazdów.");
			ShowServicesCommand = new RelayCommand(o => CurrentViewText = "Historia napraw.");
			ShowFuelCommand = new RelayCommand(o => CurrentViewText = "Statystyki tankowań.");
		}
	}
}