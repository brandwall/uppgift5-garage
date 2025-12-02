using GarageApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GarageApplication
{
	public static class Seeddata
	{
		public static IEnumerable<Vehicle> GetVehicles()
		{
			return new List<Vehicle>()
			{
				new Airplane() { Brand = "Boeing", RegistrationNumber = "N747BA", Color = "Vit", Seats = 366 },
				new Car() { Brand = "BMW", RegistrationNumber = "XPK771", Color = "Blå", Seats = 5 },
				new Car() { Brand = "Saab", RegistrationNumber = "RWC127", Color = "Blå", Seats = 7 },
				new Car() { Brand = "Mini Cooper", RegistrationNumber = "XTN125", Color = "Grön", Seats = 5, Convertible = true },
				new Motorcycle() { Brand = "BMW", RegistrationNumber = "RSY731", Color = "Svart", Seats = 2, Sidecar = true },
				new Boat() { Brand = "Bayliner", RegistrationNumber = "SE-CA 1234AB", Color = "Vit" },
				new Car() { Brand = "Volvo", RegistrationNumber = "ABC123", Color = "Röd", Seats = 5 },
				new Car() { Brand = "Saab", RegistrationNumber = "SAB456", Color = "Svart", Seats = 5 },
				new Airplane() { Brand = "Airbus", RegistrationNumber = "SE-AIR", Color = "Grå", Seats = 180 },
				new Airplane() { Brand = "Cessna", RegistrationNumber = "SE-CES", Color = "Vit", Seats = 4 },
				new Motorcycle() { Brand = "Honda", RegistrationNumber = "HON987", Color = "Röd", Seats = 2, Sidecar = false },
				new Motorcycle() { Brand = "Kawasaki", RegistrationNumber = "KAW654", Color = "Grön", Seats = 2, Sidecar = false },
				new Boat() { Brand = "Yamarin", RegistrationNumber = "SE-YAM56", Color = "Blå" },
				new Boat() { Brand = "Nimbus", RegistrationNumber = "SE-NIM30", Color = "Vit" },
				new Car() { Brand = "Volkswagen", RegistrationNumber = "VWG112", Color = "Blå", Seats = 5 },
				new Car() { Brand = "Tesla", RegistrationNumber = "TES789", Color = "Vit", Seats = 5, Convertible = false },
				new Airplane() { Brand = "Pilatus", RegistrationNumber = "SE-PIL", Color = "Blå", Seats = 9 },
				new Motorcycle() { Brand = "Ducati", RegistrationNumber = "DUC821", Color = "Röd", Seats = 2, Sidecar = false },
				new Boat() { Brand = "Nimbus", RegistrationNumber = "SE-BEL63", Color = "Röd" }
				//new Airplane() { Brand = "Boeing", Model = "747", RegistrationNumber = "N747BA", Color = "Vit", Seats = 366, Type = "Trafikflygplan" },
				//new Car() { Brand = "BMW", Model = "iX3", RegistrationNumber = "XPK771", Color = "Blå", Seats = 5, Type = "Stadsjeep" },
				//new Car() { Brand = "Chrysler", Model = "Town & Country", RegistrationNumber = "RWC127", Color = "Blå", Seats = 7, Type = "Minivan"  },
				//new Car() { Brand = "Mini Cooper", Model = "Cabrio", RegistrationNumber = "XTN125", Color = "Grön", Seats = 5, Type = "Cabriolet", Convertible = true },
				//new Motorcycle() { Brand = "Yamaha", Model = "MT-07", RegistrationNumber = "RSY731", Color = "Svart", Seats = 2, Sidecar = true, Type = "Naked Bike" },
				//new Boat() { Brand = "Bayliner", Model = "Element E18", RegistrationNumber = "SE-CA 1234AB", Color = "Vit", Type = "Bowrider" },
				//new Car() { Brand = "Volvo", Model = "XC90", RegistrationNumber = "ABC123", Color = "Röd", Seats = 5, Type = "SUV" },
				//new Car() { Brand = "Saab", Model = "9-3", RegistrationNumber = "SAB456", Color = "Svart", Seats = 5, Type = "Sedan" },
				//new Airplane() { Brand = "Airbus", Model = "A320", RegistrationNumber = "SE-AIR", Color = "Grå", Seats = 180, Type = "Trafikflygplan" },
				//new Airplane() { Brand = "Cessna", Model = "172", RegistrationNumber = "SE-CES", Color = "Vit", Seats = 4, Type = "Privatflygplan" },
				//new Motorcycle() { Brand = "Honda", Model = "CB500F", RegistrationNumber = "HON987", Color = "Röd", Seats = 2, Sidecar = false, Type = "Naked Bike" },
				//new Motorcycle() { Brand = "Kawasaki", Model = "Ninja 650", RegistrationNumber = "KAW654", Color = "Grön", Seats = 2, Sidecar = false, Type = "Sportmotorcykel" },
				//new Boat() { Brand = "Yamarin", Model = "56 DC", RegistrationNumber = "SE-YAM56", Color = "Blå", Type = "Daycruiser" },
				//new Boat() { Brand = "Nimbus", Model = "305 Coupé", RegistrationNumber = "SE-NIM30", Color = "Vit", Type = "Coupébåt" },
				//new Car() { Brand = "Volkswagen", Model = "Golf", RegistrationNumber = "VWG112", Color = "Blå", Seats = 5, Type = "Halvkombi" },
				//new Car() { Brand = "Tesla", Model = "Model 3", RegistrationNumber = "TES789", Color = "Vit", Seats = 5, Type = "Sedan", Convertible = false },
				//new Airplane() { Brand = "Pilatus", Model = "PC-12", RegistrationNumber = "SE-PIL", Color = "Blå", Seats = 9, Type = "Privatflygplan" },
				//new Motorcycle() { Brand = "Ducati", Model = "Monster 821", RegistrationNumber = "DUC821", Color = "Röd", Seats = 2, Sidecar = false, Type = "Naked Bike" },
				//new Boat() { Brand = "Bella", Model = "630 C", RegistrationNumber = "SE-BEL63", Color = "Röd", Type = "Cabrioletbåt" }
			};
		}
	}
}
