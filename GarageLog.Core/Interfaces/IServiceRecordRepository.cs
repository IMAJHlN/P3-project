using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GarageLog.Core.Models;

namespace GarageLog.Core.Interfaces
{
	public interface IServiceRecordRepository
	{
	void Add(ServiceRecord serviceRecord);
		IEnumerable<ServiceRecord> GetAll();
		ServiceRecord GetById(int id);
		void Update(ServiceRecord serviceRecord);
		void Delete(int id);
	}
}
