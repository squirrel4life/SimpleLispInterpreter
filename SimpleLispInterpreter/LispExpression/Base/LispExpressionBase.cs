using SimpleLispInterpreter.LispExpression.Interfaces;
using SimpleLispInterpreter.Vault.Interfaces;

namespace SimpleLispInterpreter.LispExpression.Base
{
    public class LispExpressionBase(IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : ILispExpression
    {
        public IVariableProvider VariableProvider { get; init; } = variableProvider;
        public ICustomFunctionProvider CustomFunctionProvider { get; init; } = customFunctionProvider;

        public virtual string Execute() => "Executed a lisp expression.";
    }
}