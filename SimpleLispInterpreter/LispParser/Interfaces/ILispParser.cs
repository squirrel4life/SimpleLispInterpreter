using SimpleLispInterpreter.LispExpression.Interfaces;

namespace SimpleLispInterpreter.LispParser.Interfaces
{
    public interface ILispParser
    {
        ILispExpression ParseLispExpression(string input);
    }
}
