using GarageApplication.Collections;
using GarageApplication.Extensions;
using GarageApplication.Models;
using GarageApplication.Services;
using GarageApplication.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;

namespace GarageApplication
{
	internal class GarageApp
	{
		private IUI _ui;
		private GarageService<Vehicle> _service;
		public GarageApp(IUI ui)
		{
			_ui = ui;
		}

		// ToDo: Lägg till menyn
		// ToDo: Lägg till sökfunktion

		internal void Run()
		{
			Init();
			MainMenu();
		}
		private void Init()
		{
			_ui.Print($"Välj kapacitet på garaget (0 för att få seedad data): ");
			int number = _ui.InputNumber();

			if (number > 0)
				_service = new GarageService<Vehicle>(number);
			else
				_service = new GarageService<Vehicle>();
		}

		private void MainMenu()
		{
			while (true)
			{
				_ui.Print(
					$"  1.    Lista alla parkerade fordon \n" +
					$"  2.    Sök efter ett parkerat fordon (reg nr) \n" + 
					$"  3.    Lägg till ett fordon \n" +
					$"  4.    Ta bort ett fordon \n" +
					$"  0.    Avsluta \n" +
					$"Välj val med nummer: ");

				char choice = _ui.GetKey();

				switch (choice)
				{
					case '1':
						if (_service.Count == 0)
							_ui.Print("Garaget är tomt. ");
						else
							ListParkedVehicles();
						break;
					case '2':
						if (_service.Count == 0)
							_ui.Print("Garaget är tomt. ");
						else
							SearchForVehicle();
						break;
					case '3':
						if (_service.IsFull)
							_ui.Print("Garaget är fullt. ");
						else
							AddVehicle();
						break;
					case '4':
						if (_service.Count == 0)
							_ui.Print("Garaget är tomt. ");
						else
							RemoveVehicle();
						break;
					case '0':
						_ui.Exit();
						break;
					default:
						_ui.Print("Felaktig inmatning. Försök igen.");
						break;
				}

			}
		}

		private void RemoveVehicle()
		{
			_ui.Print("Ange registreringsnummer: ");
			string regNr = _ui.Input();

			if (_service.Delete(regNr))
				_ui.Print("Fordonet har lämnat garaget. ");
			else
				_ui.Print("Inget fordon hittades med det registreringsnumret.");
		}

		private void AddVehicle()
		{
			bool run = true;
			while (run)
			{
				_ui.Print(
					$"  1.    Airplane \n" +
					$"  2.    Boat \n" +
					$"  3.    Car \n" +
					$"  4.    Motorcycle \n" +
					$"  0.    Gå tillbaka \n" +
					$"Välj vilket typ av fordon du vill skapa: ");

				char choice = _ui.GetKey();

				switch (choice)
				{
					case '1':
						Vehicle airplane = CreateVehicle(typeof(Airplane));
						_service.Create(airplane);
						run = false;
						break;
					case '2':
						Vehicle boat = CreateVehicle(typeof(Boat));
						_service.Create(boat);
						run = false;
						break;
					case '3':
						Vehicle car = CreateVehicle(typeof(Car));
						_service.Create(car);
						run = false;
						break;
					case '4':
						Vehicle motorcycle = CreateVehicle(typeof(Motorcycle));
						_service.Create(motorcycle);
						run = false;
						break;
					case '0':;
						run = false;
						break;
					default:
						_ui.Print("Felaktig inmatning. Försök igen.");
						break;
				}

			}
		}

		private void SearchForVehicle()
		{
			_ui.Print("Ange registreringsnummer (eller blank om du vill filtrera sökning efter properties): ");
			string input = _ui.Input();

			if (input == "")
			{
				_ui.Print("Ange färg (lämna blank för att ignorera):");
				string color = _ui.Input();

				_ui.Print("Ange märke (lämna blank för att ignorera):");
				string brand = _ui.Input();

				IEnumerable<Vehicle> filtered;

				if(color != string.Empty && brand != string.Empty)
				{
					filtered = _service.Get(v => v.Color.ToUpper() == color.ToUpper() && v.Brand.ToUpper() == brand.ToUpper());
				}
				else if(color != string.Empty)
				{
					filtered = _service.Get(v => v.Color.ToUpper() == color.ToUpper());
				}
				else if(brand != string.Empty)
				{
					filtered = _service.Get(v => v.Brand.ToUpper() == brand.ToUpper());
				}
				else
				{
					_ui.Print("Inga properties angivna. ");
					return;
				}
				foreach(var v in filtered)
				{
					_ui.Print(v.ToString(false));
				}
			}
			else
			{
				if (_service.Get(input, out Vehicle vehicle))
					PrintVehicle(vehicle);
				else
					_ui.Print("Inget fordon hittades med det registreringsnumret.");
			}

		}

		private void ListParkedVehicles()
		{
			var garage = _service.Get();

			_ui.Print($"Vehicles parked: {garage.Count}/{garage.Capacity}");
			_ui.Print($"REGISTRERINGSNUMMER  |       MÄRKE         |        FÄRG         |       FORDON        ", false);
			_ui.Print("");
			foreach (var v in garage)
			{
				if (v != null)
				{
					_ui.Print($"" +
						$" {v.RegistrationNumber.Fit(19)} |" +
						$" {v.Brand.Fit(19)} |" +
						$" {v.Color.Fit(19)} |" +
						$" {v.GetType().Name.Fit(19)}",
						false);
					_ui.Print("");

				}
			}
		}

		private void PrintVehicle(Vehicle vehicle, bool vehiclePropsOnly = false)
		{
			_ui.Print(vehicle.ToString(false));
		}

		private Vehicle CreateVehicle(Type vtype)
		{
			_ui.Print("Registreringsnummer: ", false);
			string regNr = _ui.Input();

			_ui.Print("Märke: ", false);
			string brand = _ui.Input();

			_ui.Print("Färg: ", false);
			string color = _ui.Input();


			if (vtype == typeof(Car))
			{
				_ui.Print("Säten: ", false);
				int seats = _ui.InputNumber();

				_ui.Print("Cabriolet (1/0): ", false);
				bool convertible = _ui.InputBool();

				return new Car()
				{
					RegistrationNumber = regNr,
					Brand = brand,
					Color = color,
					Seats = seats,
					Convertible = convertible
				};
			}
			if (vtype == typeof(Boat))
			{
				return new Boat()
				{
					RegistrationNumber = regNr,
					Brand = brand,
					Color = color
				};
			}
			if (vtype == typeof(Airplane))
			{
				_ui.Print("Säten: ", false);
				int seats = _ui.InputNumber();

				return new Airplane()
				{
					RegistrationNumber = regNr,
					Brand = brand,
					Color = color,
					Seats = seats
				};
			}
			if (vtype == typeof(Motorcycle))
			{
				_ui.Print("Säten: ", false);
				int seats = _ui.InputNumber();

				_ui.Print("Sidovagn (1/0): ", false);
				bool sidecar = _ui.InputBool();



				return new Motorcycle()
				{
					RegistrationNumber = regNr,
					Brand = brand,
					Color = color,
					Seats = seats,
					Sidecar = sidecar
				};
			}
			return null;
		}
	}
}
