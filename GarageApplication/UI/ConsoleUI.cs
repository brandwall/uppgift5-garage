using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace GarageApplication.UI
{
	internal class ConsoleUI : IUI
	{
		public ConsoleUI()
		{
			Console.SetWindowSize(150, 30);
		}
		public void Exit()
		{
			Environment.Exit(0);
		}

		public char GetKey()
		{
			Console.Write("> ");
			var key = Console.ReadKey();
			Console.WriteLine("");
			return key.KeyChar;
		}

		public string Input()
		{
			Console.Write("> ");
			return Console.ReadLine() ?? "";
		}

		public int InputNumber(bool onlyPositiveNumbers = true)
		{
			while(true)
			{
				if (int.TryParse(Input(), out var number))
				{
					if(onlyPositiveNumbers && number > 0)
						return number;
					
					return number;
				}
				else
					Console.WriteLine("Felaktig inmatning. Försök igen. ");
			}
		}

		public bool InputBool()
		{
			while (true)
			{
				int number = InputNumber(false);
				if(number == 1 || number == 0)
					return number == 1 ? true : false;
				else
					Console.WriteLine("Felaktig inmatning. Försök igen. ");
			}
		}

		public void Print(string text, bool newLine = true)
		{
			if (newLine)
				Console.WriteLine(text);
			else
				Console.Write(text);
		}
	}
}
