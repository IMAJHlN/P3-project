using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GarageLog.Core.Models;

namespace GarageLog.Core.Interfaces
{
	public interface IFuelEntryRepository
	{
	void Add(FuelEntry fuelEntry);
		IEnumerable<FuelEntry> GetAll();
		FuelEntry GetById(int id);
		void Update(FuelEntry fuelEntry);
		void Delete(int id);
	}
}
