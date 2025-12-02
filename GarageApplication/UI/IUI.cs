using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GarageApplication.UI
{
	public interface IUI
	{
		void Print(string text, bool newLine = true);
		string Input();
		int InputNumber(bool onlyPositiveNumbers = true);
		bool InputBool();
		char GetKey();
		void Exit();
	}
}
