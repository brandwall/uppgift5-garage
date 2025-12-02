using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GarageApplication.Models
{
	public class Motorcycle : Vehicle
	{
		public int Seats { get; set; }
		public bool Sidecar { get; set; } = false;
	}
}
