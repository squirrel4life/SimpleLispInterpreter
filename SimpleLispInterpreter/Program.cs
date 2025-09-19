using SimpleLispInterpreter.Bootstrap;
using SimpleLispInterpreter.Exceptions;

var interpreter = new KindaBootstrap().GetLispInterpreter();

Console.WriteLine("Hello, World!");
Console.WriteLine("This is your Lisp interpreter. Please type your command here.");
Console.WriteLine("""If you wanna exit, please enter "quit".""");

var input = Console.ReadLine() ?? string.Empty;

while (!input.Equals("quit", StringComparison.CurrentCultureIgnoreCase))
{
	try
	{
		Console.WriteLine(interpreter.Interpret(input));
	}
	catch (LispParserException lpe)
	{
		Console.WriteLine($"Syntax error occurred! {lpe.Message}");
	}
	catch (LispExpressionException lee)
	{
		Console.WriteLine($"Error occurred during the expression evaluation! {lee.Message}");
	}
	catch (Exception e)
	{
		Console.WriteLine($"Fatal error! {e.Message}");
	}
	finally
	{
		input = Console.ReadLine() ?? string.Empty;
	}
}
