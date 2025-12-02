using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GarageApplication.Models
{
	public class Car : Vehicle
	{
		public int Seats { get; set; }
		public bool Convertible { get; set; } = false;
	}
}
