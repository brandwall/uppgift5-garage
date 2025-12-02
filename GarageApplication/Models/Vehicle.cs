using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GarageApplication.Models
{
	public abstract class Vehicle
	{
		// RegistrationNumber är unique identifier
		public string RegistrationNumber { get; set; }
		public string Brand { get; set; }
		//public string Model { get; set; }
		public string Color { get; set; }
		//public string Type { get; set; }

		protected Vehicle()
		{
		}

	}
}
