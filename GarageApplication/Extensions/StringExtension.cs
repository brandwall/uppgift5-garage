using GarageApplication.Models;
using GarageApplication.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GarageApplication.Extensions
{
	public static class StringExtension
	{
		public static string Fit(this string value, int width)
		{
			value ??= "";

			if (value.Length > width)
				return value.Substring(0, width - 3) + "...";

			return value.PadRight(width);
		}

		public static string ToString(this Vehicle vehicle, bool vehiclePropsOnly = false)
		{
			Type type = vehicle.GetType();
			var props = vehiclePropsOnly ? typeof(Vehicle).GetProperties() : type.GetProperties();

			string returnString = string.Empty;

			foreach (var prop in props)
			{
				object propertyValue = prop.GetValue(vehicle);
				if (propertyValue != null)
					returnString += $"{prop.Name}: {propertyValue},  ";
			}
			returnString += $"Type: {vehicle.GetType().Name}";

			return returnString;
		}
	}
}
