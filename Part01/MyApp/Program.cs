namespace MyApp
{
    class Program
    {
		static void Main()
		{
			#region Problem 1: String to Integer Conversion with Exception Handling

			// Problem: Accept a string input and convert it using int.Parse and Convert.ToInt32
			//          Handle exceptions using try-catch blocks.
			Console.Write("string input ...");
			string UserInput = Console.ReadLine();
			// int.parse
			//int IntParse = int.Parse(UserInput);

			// converte.ToInt32
			//int ConToInt = Convert.ToInt32(UserInput);

			// try/catch
			try
			{
				// Using int.Parse
				int IntParse = int.Parse(UserInput);
				Console.WriteLine($"int.Parse succeeded: {IntParse}");

				// Using Convert.ToInt32
				int ConToInt = Convert.ToInt32(UserInput);
				Console.WriteLine($"Convert.ToInt32 succeeded: {ConToInt}");
			}
			catch (FormatException)
			{
				Console.WriteLine("Input was not in a valid numeric format.");
			}
			catch (OverflowException)
			{
				Console.WriteLine("Input value was too large or too small for an Int32.");
			}
			#endregion

			#region Problem 2: Validating Input with TryParse

			// Problem: Prompt user for input and validate using int.TryParse.

			Console.Write("input number ...");

			string UserPrompt = Console.ReadLine();
			bool ValidInt = int.TryParse(UserPrompt, out int parsedValue);

			if (ValidInt) { Console.WriteLine($"this is a valid int: {parsedValue}"); }
			else { Console.WriteLine($"this is an invalid input"); }

			#endregion

			#region Problem 3: Object and GetHashCode()

			// Problem: Assign different types (int, string, double) to an object and print GetHashCode.
			object obj;

			obj = 101;
			Console.WriteLine($"int : {obj.GetHashCode()}");

			obj = "hello world!";
			Console.WriteLine($"string : {obj.GetHashCode()}");

			obj = 1.34567;
			Console.WriteLine($"double : {obj.GetHashCode()}");

			obj = true;
			Console.WriteLine($"bool : {obj.GetHashCode()}");
			#endregion

			#region Problem 4: Reference Equality Behavior

			// Problem: Show how modifying one reference affects another when both point to the same object.
			Person person1 = new Person();
			person1.Name = "Saef";

			Person person2 = person1;
			person2.Name = "Mohamed";
			Console.WriteLine(person1.Name); // output: mohamed
			#endregion

			#region Problem 5: String Immutability

			// Problem: Modify a string by concatenation and print its GetHashCode before and after.
			string regards = "my name is saef";
			regards += "Hi Willy";
			Console.WriteLine($"HashCode: {greeting.GetHashCode()}");
			#endregion

			#region Problem 6: Using StringBuilder

			// Problem: Append text to a string using StringBuilder and print GetHashCode before/after.
			StringBuilder sb = new StringBuilder("Hi");
			Console.WriteLine($"HashCode: {sb.GetHashCode()}");
			sb.Append("Willy");
			Console.WriteLine($"HashCode: {sb.GetHashCode()}");
			#endregion

			#region Problem 7: Display Sum with Formatting

			// Problem: Accept two integers and display the sum using:
			//          o Concatenation
			//          o Composite formatting
			//          o String interpolation

			Console.Write(" input num1 ...");
			int num1 = int.Parse(Console.ReadLine());

			Console.Write(" input num2 ...");
			int num2 = int.Parse(Console.ReadLine());

			int SUM = Console.WriteLine($" sum of num1 + num2 {num1 + num2}");

			Console.WriteLine("Composite formatting: {0}+{1} = {2}", input1, input2, SUM);
         
         // String interpolation
         Console.WriteLine($"String interpolation: Sum is {input1}+{input2} = {SUM}");
         
			#endregion

			#region Problem 8: StringBuilder Manipulation

			// Problem: Use StringBuilder to append, replace, insert, and remove text.
          StringBuilder sb = new StringBuilder("Hello");
            sb.Append(" World");
            sb.Replace("World", "C#");
            sb.Insert(0, "Say: ");
            sb.Remove(0, 5);
			#endregion
		}
    }
}
