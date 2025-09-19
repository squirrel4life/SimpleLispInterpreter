using SimpleLispInterpreter.LispExpression;
using System.Linq.Expressions;

namespace SimpleLispInterpreter.Vault.Interfaces
{
    public interface ICustomFunctionProvider
    {
        Expression<Func<int, int>> FetchUnaryFunctionDefinition(string functionName);
        Expression<Func<int, int, int>> FetchBinaryFunctionDefinition(string functionName);
        void RegisterUnaryFunction(string functionName, Expression<Func<int, int>> methodDefinition);
        void RegisterBinaryFunction(string functionName, Expression<Func<int, int, int>> methodDefinition);
    }
}
