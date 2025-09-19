using SimpleLispInterpreter.Exceptions;
using SimpleLispInterpreter.LispExpression.Interfaces;
using SimpleLispInterpreter.Vault.Interfaces;

namespace SimpleLispInterpreter.LispExpression.Operations
{
    public class ValueRetrievingOperation<TValue>(IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : LispOperation<int>(variableProvider, customFunctionProvider)
    {
        public required TValue Value { get; init; }
    }

    public class ConstantOperation(IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : ValueRetrievingOperation<int>(variableProvider, customFunctionProvider), IEvaluable<int>
    {
        public override int Evaluate() => Value;
    }

    public class VariableOperation(IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : ValueRetrievingOperation<string>(variableProvider, customFunctionProvider), IEvaluable<int>
    {
        public override int Evaluate() => VariableProvider.RetrieveVariableValue(Value) ?? throw new LispExpressionException($"Variable {Value} is not defined.");
    }
}
