using SimpleLispInterpreter.Exceptions;
using SimpleLispInterpreter.Helpers;
using SimpleLispInterpreter.LispExpression.Interfaces;
using SimpleLispInterpreter.Vault.Interfaces;

namespace SimpleLispInterpreter.LispExpression.Operations
{
    public abstract class ArithmeticOperation(IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : LispOperation<int>(variableProvider, customFunctionProvider), IEvaluable<int>
    {
        public ICollection<IEvaluable<int>> Operands { get; init; } = [];

        protected abstract int Calculate(IEnumerable<int> operands);

        public override int Evaluate() =>
            Operands.Any()
            ? Calculate(Operands.Select(x => x.Evaluate()))
            : throw new LispExpressionException(Constants.ArgumentsAreRequired);
    }

    public class AddOperation(IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : ArithmeticOperation(variableProvider, customFunctionProvider)
    {
        protected override int Calculate(IEnumerable<int> operands) => operands.Sum();
        //todo: can we agree that (+ x) = (+ x 0) = x?
    }

    public class DivideOperation(IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : ArithmeticOperation(variableProvider, customFunctionProvider)
    {
        protected override int Calculate(IEnumerable<int> operands) =>
            operands.Skip(1).Contains(0)
            ? throw new LispExpressionException(Constants.DivisionByZeroBanned)
            : DivideNumbers(operands);

        //todo: can we agree that (/ x) = (/ x 1) = x?
        //todo: what is e.g. (/ 5 2)? Is it 2 or 2.5?

        //this should definitely work!
        static int DivideNumbers(IEnumerable<int> numbers)
        {
            var numbersArray = numbers.ToArray();
            var res = numbersArray[0];

            for( var i = 1; i < numbersArray.Length; i++) 
            {
                res /= numbersArray[i];
            }

            return res;
        }
    }

    public class MultiplyOperation(IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : ArithmeticOperation(variableProvider, customFunctionProvider)
    {
        protected override int Calculate(IEnumerable<int> operands) => operands.Aggregate(1, (res, next) => res * next);
        //todo: can we agree that (* x) = (* x 1) = x?
    }

    public class SubtractOperation(IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : ArithmeticOperation(variableProvider, customFunctionProvider)
    {
        protected override int Calculate(IEnumerable<int> operands) => operands.First() - operands.Skip(1).Sum();
        //todo: can we agree that (- x) = (- x 0) = x?
    }

    public class CustomFunctionOperation(IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : ArithmeticOperation(variableProvider, customFunctionProvider)
    {
        public CustomFunctionOperation(string functionName, IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : this(variableProvider, customFunctionProvider)
        {
            FunctionName = functionName;
        }

        public required string FunctionName { get; init; }

        protected override int Calculate(IEnumerable<int> operands)
        {
            var numberOfArgs = operands.Count();
            var functionNotFoundMsg = $"Method {FunctionName} (number of arguments: {numberOfArgs}) is not defined.";

            return numberOfArgs switch
            {
                > 2 => throw new LispExpressionException(Constants.MultiArgFunctionsNotSupported),//todo: enough for a test assignment
                1 => (CustomFunctionProvider.FetchUnaryFunctionDefinition(FunctionName) ?? throw new LispExpressionException(functionNotFoundMsg)).Compile()(operands.First()),
                2 => (CustomFunctionProvider.FetchBinaryFunctionDefinition(FunctionName) ?? throw new LispExpressionException(functionNotFoundMsg)).Compile()(operands.First(), operands.Last()),
                _ => throw new LispExpressionException(Constants.ArgumentsAreRequired)
            };
        }
    }
}
