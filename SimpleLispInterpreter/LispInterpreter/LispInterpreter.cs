using SimpleLispInterpreter.LispInterpreter.Interfaces;
using SimpleLispInterpreter.LispParser.Interfaces;

namespace SimpleLispInterpreter.LispInterpreter
{
    public class LispInterpreter(ILispParser LispParser) : ILispInterpreter
    {
        public string Interpret(string input) => LispParser.ParseLispExpression(input).Execute();
    }
}
