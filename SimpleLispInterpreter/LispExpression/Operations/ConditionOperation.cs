using SimpleLispInterpreter.LispExpression.Interfaces;
using SimpleLispInterpreter.Vault.Interfaces;

namespace SimpleLispInterpreter.LispExpression.Operations
{
    public class ConditionOperation(IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : LispOperation<bool>(variableProvider, customFunctionProvider)
    {
        public required IEvaluable<int> LeftOperand { get; init; }
        public required IEvaluable<int> RightOperand { get; init; }
        protected virtual Func<int, int, bool> Comparison { get; } = (x, y) => true;

        public override bool Evaluate() => Comparison(LeftOperand.Evaluate(), RightOperand.Evaluate());
    }

    public class MoreOperation(IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : ConditionOperation(variableProvider, customFunctionProvider)
    {
        protected override Func<int, int, bool> Comparison => (x, y) => x > y;
    }

    public class LessOperation(IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : ConditionOperation(variableProvider, customFunctionProvider)
    {
        protected override Func<int, int, bool> Comparison => (x, y) => x < y;
    }

    public class EqualOperation(IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : ConditionOperation(variableProvider, customFunctionProvider)
    {
        protected override Func<int, int, bool> Comparison => (x, y) => x == y;
    }

    public class MoreOrEqualOperation(IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : ConditionOperation(variableProvider, customFunctionProvider)
    {
        protected override Func<int, int, bool> Comparison => (x, y) => x >= y;
    }

    public class LessOrEqualOperation(IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : ConditionOperation(variableProvider, customFunctionProvider)
    {
        protected override Func<int, int, bool> Comparison => (x, y) => x < y;
    }

    public class NotEqualOperation(IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : ConditionOperation(variableProvider, customFunctionProvider)
    {
        protected override Func<int, int, bool> Comparison => (x, y) => x != y;
    }
}
