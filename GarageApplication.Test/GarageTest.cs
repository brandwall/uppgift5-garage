using Moq;
using Xunit.Sdk;
using GarageApplication.UI;
using GarageApplication.Collections;
using GarageApplication.Models;

namespace GarageApplication.Test
{
	public class GarageTest
	{
		//[Fact]
		//public void AskForString_ShouldReturnExpectedString()
		//{
		//	//// Arrange
		//	//const string expected = "some value";
		//	//var mockUI = new MockUI(); // Istället för att göra Mock classer för testning så kan man använda ramverk som Moq
		//	//mockUI.SetInput = expected;

		//	//// Act
		//	//var actual = Util.AskForString("", mockUI);

		//	//// Assert
		//	//Assert.Equal(expected, actual);




		//	//// Arrange
		//	//const string expected = "some value";
		//	//var mockUI = new Mock<IUI>(); // Istället för att göra Mock classer för testning så kan man använda ramverk som Moq
		//	//mockUI.Setup(ui => ui.Input()).Returns(expected);

		//	//// Act
		//	//var actual = Util.AskForString("", mockUI.Object);

		//	//// Assert
		//	//Assert.Equal(expected, actual);

		/*
		 * Arrange:
		 * Employee emp = new Employee(...);
		 * 
		 * Act:
		 * emp.PerformWork();
		 * 
		 * Assert:
		 * Assert.Equal(1, emp.NumberOfHoursWorked);
		 * 
		 */
		//}

		[Fact]
		public void Constructor_WithValidCapacity_CreatesEmptyGarage()
		{
			// Arrange
			// Act
			var garage = new Garage<Vehicle>(10);

			// Assert
			Assert.Equal(0, garage.Count);
		}

		[Theory]
		[InlineData(-1)]
		[InlineData(0)]

		public void Constructor_WithNegativeOrZeroCapacity_ThrowsInvalidOperation(int capacity)
		{		
			Assert.Throws<InvalidOperationException>(() => new Garage<Vehicle>(capacity));
		}

		[Fact]
		public void Constructor_WithSeedData_CreatesPopulatedGarage()
		{
			// Arrange
			var seedData = Seeddata.GetVehicles();
			var garage = new Garage<Vehicle>(seedData);

			// Act
			var count = seedData.Count();

			// Assert
			Assert.Equal(garage.Count, count);
		}


		[Fact]
		public void Indexer_GetVehicle_ReturnsVehicle()
		{
			var expectedCar = new Car() { RegistrationNumber = "XTN123" };
			var garage = new Garage<Vehicle>(new[] {expectedCar});

			var car = garage["XTN123"];
			Assert.Same(expectedCar, car);
		}

		[Fact]
		public void Indexer_GetVehicle_ThrowsIfNotFound()
		{
			var expectedCar = new Car() { RegistrationNumber = "XTN123" };
			var garage = new Garage<Vehicle>(new[] { expectedCar });

			// Non existing registration number
			Assert.Throws<KeyNotFoundException>(() => garage["ABC123"]);
		}
		[Fact]
		public void Indexer_SetVehicle_ReturnsVehicle()
		{
			var expectedCar = new Car() { RegistrationNumber = "XTN123" };
			var garage = new Garage<Vehicle>(new[] { expectedCar });
			var anotherCar = new Car() { RegistrationNumber = "NEW123" };

			garage["XTN123"] = anotherCar;
			Assert.Equal(garage["NEW123"], anotherCar);
		}
		[Fact]
		public void Indexer_SetVehicle_ThrowsIfNotFound()
		{
			var expectedCar = new Car() { RegistrationNumber = "XTN123" };
			var garage = new Garage<Vehicle>(new[] { expectedCar });
			var anotherCar = new Car() { RegistrationNumber = "NEW123" };

			// Non existing registration number
			Assert.Throws<KeyNotFoundException>(() => garage["ABC123"] = anotherCar);
		}


		[Fact]
		public void CheckIfExists_Successful_ReturnsTrue()
		{
			var expectedCar = new Car() { RegistrationNumber = "XTN123" };
			var garage = new Garage<Vehicle>(new[] { expectedCar });

			bool result = garage.Exists("XTN123");

			Assert.True(result);
		}
		[Fact]
		public void CheckIfExists_Fail_ReturnsFalse()
		{
			var expectedCar = new Car() { RegistrationNumber = "XTN123" };
			var garage = new Garage<Vehicle>(new[] { expectedCar });

			bool result = garage.Exists("NEW123");

			Assert.False(result);
		}

		// ToDo: testa TryGet method

		// ToDo: testa TryRemove
		[Fact]
		public void Add_WhenFull_ReturnFalse()
		{
			var car = new Car() { RegistrationNumber = "XTN123" };
			// creates garage with only capacity for one car
			var garage = new Garage<Vehicle>(new[] { car });
			var anotherCar = new Car() { RegistrationNumber = "NEW123" };

			bool result = garage.TryAdd(anotherCar);

			Assert.False(result);
		}
		[Fact]
		public void Add_WhenEmpty_ReturnTrue()
		{

			// creates garage with capacity of 5
			var garage = new Garage<Vehicle>(5);
			var car = new Car() { RegistrationNumber = "NEW123" };

			bool result = garage.TryAdd(car);

			Assert.True(result);
			Assert.Same(garage["NEW123"], car);
		}


		[Fact]
		public void Get_Successful_ReturnsTrueAndVehicle()
		{
			var expectedCar = new Car() { RegistrationNumber = "XTN123" };
			var garage = new Garage<Vehicle>(new[] { expectedCar });

			bool result = garage.TryGet("XTN123", out Vehicle vehicle);

			Assert.True(result);

			Assert.Same(expectedCar, vehicle);
		}
		[Fact]
		public void Get_Fail_ReturnsFalseAndNull()
		{
			var expectedCar = new Car() { RegistrationNumber = "XTN123" };
			var garage = new Garage<Vehicle>(new[] { expectedCar });

			bool result = garage.TryGet("NOTXTN123", out Vehicle vehicle);

			Assert.False(result);

			Assert.Equal(null, vehicle);
		}

		[Theory]
		[InlineData("")]
		[InlineData("ABC123")]
		public void Remove_Fail_ReturnsFalse(string regNr)
		{
			var expectedCar = new Car() { RegistrationNumber = "XTN123" };
			var garage = new Garage<Vehicle>(new[] { expectedCar });

			bool result = garage.TryRemove(regNr);

			Assert.False(result);
		}

		// copy the array but remove the last element
	}
}
