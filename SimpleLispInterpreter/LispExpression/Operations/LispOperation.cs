using SimpleLispInterpreter.LispExpression.Base;
using SimpleLispInterpreter.Vault.Interfaces;

namespace SimpleLispInterpreter.LispExpression.Operations
{
    public class LispOperation<TResult>(IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : LispExpressionBase(variableProvider, customFunctionProvider) where TResult : struct
    {
        public virtual TResult Evaluate() => default;

        public override string Execute() => Evaluate().ToString();
    }
}
