using GarageApplication.Collections;
using GarageApplication.Models;
using GarageApplication.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GarageApplication.Services
{
	internal class GarageService<T> where T : Vehicle
	{
		public int Count => _garage.Count;
		public bool IsFull => _garage.IsFull;
		private Garage<Vehicle> _garage;
		public GarageService(int capacity = 10)
		{
			_garage = new Garage<Vehicle>(capacity);
		}
		public GarageService()
		{
			var seedData = Seeddata.GetVehicles();
			_garage = new Garage<Vehicle>(seedData);
		}
		

		public Garage<Vehicle> Get()
		{
			return _garage;
		}

		public IEnumerable<Vehicle> Get(Func<Vehicle, bool> filter)
		{
			return _garage.Where(filter);
		}

		public bool Get(string id, out Vehicle? vehicle)
		{
			if(_garage.TryGet(id, out vehicle))
			{
				return true;
			}
			return false;
		}
		public bool Create(T vehicle)
		{
			if(!_garage.Exists(vehicle.RegistrationNumber))
				return _garage.TryAdd(vehicle);
			return false; 
		}

		public bool Update(string id, T vehicle)
		{
			if(_garage.Exists(id))
			{
				_garage[id] = vehicle;
				return true;
			}
			return false;
		}

		public bool Delete(string id)
		{
			if(_garage.Exists(id))
			{
				return _garage.TryRemove(id);
			}
			return false;

		}
	}
}
