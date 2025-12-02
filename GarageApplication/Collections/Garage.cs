using GarageApplication.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GarageApplication.Collections
{
	public class Garage<T> : IEnumerable<T> where T : Vehicle
	{
		private int _count; // current amount of elements
		private T[] _vehicles; // where the vehicles are stored
		public bool IsFull => _count >= _capacity;

		// to get the count of vehicles currently populating the array outside of the class
		// this way is faster than using LINQ extension method "Count()"
		public int Count => _count;

		private int _capacity;

		public int Capacity
		{
			get { return _capacity; }
			private set { _capacity = value; }
		}


		public Garage(int capacity)
		{
			var list = new List<T>();
			if (capacity <= 0)
				throw new InvalidOperationException(nameof(capacity));
			_capacity = capacity;
			_vehicles = new T[_capacity];
		}

		public Garage(IEnumerable<T> seeddata)
		{
			_vehicles = seeddata.ToArray();
			_count = _vehicles.Length;
			_capacity = _vehicles.Length;
		}

		public T this[string regNr]
		{
			get
			{
				var vehicle = _vehicles.FirstOrDefault(v => v.RegistrationNumber.ToUpper() == regNr.ToUpper() && v is not null);

				return vehicle ?? throw new KeyNotFoundException($"No vehicle found with '{regNr}'. ");
			}
			set
			{
				var index = Array.FindIndex(_vehicles, v => v.RegistrationNumber.ToUpper() == regNr.ToUpper() && v is not null);

				if (index == -1)
					throw new KeyNotFoundException($"No vehicle found with registration number '{regNr}'. ");

				_vehicles[index] = value;
			}
		}

		public void Add(T vehicle)
		{
			if(!TryAdd(vehicle))
				throw new InvalidOperationException("Garage is full. ");
		}

		public bool TryAdd(T vehicle)
		{
			for (int i = 0; i < _vehicles.Length; i++)
			{
				// om en plats i arrayen är null så betyder det att den kan ersättas. Om inget nullvärde hittas return false
				if (_vehicles[i] is null)
				{
					_vehicles[i] = vehicle;
					_count++;
					return true;
				}
			}
			return false;
		}

		public bool TryGet(string id, out T vehicle)
		{
			vehicle = _vehicles.FirstOrDefault(v => v != null && v.RegistrationNumber.ToUpper() == id.ToUpper() );

			return vehicle != null;
		}

		public bool TryRemove(string id)
		{
			// hitta indexen för den sen gör den till null
			var index = Array.FindIndex(_vehicles, v => v.RegistrationNumber.ToUpper() == id.ToUpper() && v != null);
			if (index == -1)
				return false;

			_vehicles[index] = null;
			_count--;
			return true;
		}
		public bool Exists(string id) => _vehicles.Any(v => v != null && v.RegistrationNumber.ToUpper() == id.ToUpper());

		public IEnumerator<T> GetEnumerator()
		{
			for(int i=0; i < _capacity; i++)
			{
				yield return _vehicles[i];
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}
}
