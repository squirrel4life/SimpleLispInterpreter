using SimpleLispInterpreter.LispExpression.Base;
using SimpleLispInterpreter.LispExpression.Interfaces;
using SimpleLispInterpreter.LispExpression.Operations;
using SimpleLispInterpreter.Vault.Interfaces;

namespace SimpleLispInterpreter.LispExpression
{
    public class LispConditionalExpression(IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : LispExpressionBase(variableProvider, customFunctionProvider)
    {
        public required ConditionOperation Predicate { get; init; }
        public required IEvaluable<int> OptimisticCase { get; init; }
        public required IEvaluable<int> PessimisticCase { get; init; }

        public override string Execute() => Predicate.Evaluate() ? OptimisticCase.Evaluate().ToString() : PessimisticCase.Evaluate().ToString();
    }
}
