using System;
using System.Collections.Generic;
using System.Linq;
using GarageLog.Core.Interfaces;
using GarageLog.Core.Models;
using GarageLog.Infrastructure.Data;

namespace GarageLog.Infrastructure.Repositories
{
	public class FuelEntryRepository : IFuelEntryRepository
	{
		private readonly GarageLogDbContext _context;

		public FuelEntryRepository(GarageLogDbContext context)
		{
			_context = context;
		}

		public void Add(FuelEntry fuelEntry)
		{
			_context.FuelEntries.Add(fuelEntry);
			_context.SaveChanges();
		}

		public IEnumerable<FuelEntry> GetAll()
		{
			return _context.FuelEntries.ToList();
		}

		public FuelEntry GetById(int id)
		{
			return _context.FuelEntries.Find(id);
		}

		public void Update(FuelEntry fuelEntry)
		{
			_context.FuelEntries.Update(fuelEntry);
			_context.SaveChanges();
		}

		public void Delete(int id)
		{
			var fuelEntry = _context.FuelEntries.Find(id);
			if (fuelEntry != null)
			{
				_context.FuelEntries.Remove(fuelEntry);
				_context.SaveChanges();
			}
		}
	}
}