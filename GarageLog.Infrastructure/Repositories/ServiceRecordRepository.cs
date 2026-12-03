using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GarageLog.Core.Interfaces;
using GarageLog.Core.Models;
using GarageLog.Infrastructure.Data;

namespace GarageLog.Infrastructure.Repositories
{
	public class ServiceRecordRepository : IServiceRecordRepository
	{
		private readonly GarageLogDbContext _context;
		public ServiceRecordRepository(GarageLogDbContext context)
		{
			_context = context;
		}
		public void Add(ServiceRecord serviceRecord)
		{
			_context.ServiceRecords.Add(serviceRecord);
			_context.SaveChanges();
		}
		public IEnumerable<ServiceRecord> GetAll()
		{
			return _context.ServiceRecords.ToList();
		}
		public ServiceRecord GetById(int id)
		{
			return _context.ServiceRecords.FirstOrDefault(sr => sr.Id == id);
		}
		public void Update(ServiceRecord serviceRecord)
		{
			_context.ServiceRecords.Update(serviceRecord);
			_context.SaveChanges();
		}
		public void Delete(int id)
		{
			var serviceRecord = _context.ServiceRecords.FirstOrDefault(sr => sr.Id == id);
			if (serviceRecord != null)
			{
				_context.ServiceRecords.Remove(serviceRecord);
				_context.SaveChanges();
			}

		}
	}
}
