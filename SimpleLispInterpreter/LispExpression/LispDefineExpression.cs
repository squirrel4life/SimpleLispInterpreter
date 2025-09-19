using SimpleLispInterpreter.LispExpression.Interfaces;
using SimpleLispInterpreter.Vault.Interfaces;
using System.Linq.Expressions;
using SimpleLispInterpreter.Exceptions;
using SimpleLispInterpreter.Helpers;
using SimpleLispInterpreter.LispExpression.Base;
using SimpleLispInterpreter.LispExpression.Operations;

namespace SimpleLispInterpreter.LispExpression
{
    public class LispDefineExpression(IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : LispExpressionBase(variableProvider, customFunctionProvider)
    {
        public required string NameToDefine { get; init; }
        
        protected virtual string ExecutionMsg { get; }

        protected virtual void Define()
        {
            if (Constants.ReservedWords.Split(',').Contains(NameToDefine.ToUpper())) throw new LispExpressionException(Constants.IdentifierNotAllowed);
        }

        public override string Execute()
        {
            Define();
            return ExecutionMsg;
        }
    }

    public class DefineVariableExpression : LispDefineExpression
    {
        public DefineVariableExpression(IEvaluable<int> valueToAssign, IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : base(variableProvider, customFunctionProvider)
        {
            ValueToAssign = valueToAssign;
            ValueToAssignCalculated = ValueToAssign.Evaluate();
        }

        public IEvaluable<int> ValueToAssign { get; init; }

        protected override string ExecutionMsg => $"The variable {NameToDefine} has been assigned a value of {ValueToAssignCalculated}.";

        private int ValueToAssignCalculated { get; }

        protected override void Define()
        {
            base.Define();
            VariableProvider.AssignValueToVariable(NameToDefine, ValueToAssignCalculated);
        }
    }

    public class DefineFunctionExpression : LispDefineExpression
    {
        //todo: for now, we will let users define only arithmetic functions; void ones or ones returning just a constant are too boring
        public required ArithmeticOperation FunctionDefinition { get; init; }

        private IEnumerable<ParameterExpression> FunctionArguments { get; }

        public DefineFunctionExpression(IEnumerable<string> functionArgumentNames, IVariableProvider variableProvider, ICustomFunctionProvider customFunctionProvider) : base(variableProvider, customFunctionProvider)
        {
            //DON'T ASK ME WHY
            //it only works this way
            var argsCount = functionArgumentNames.Count();
            if (argsCount > 2) throw new LispExpressionException(Constants.MultiArgFunctionsNotSupported);
            if (argsCount == 0) throw new LispExpressionException(Constants.ArgumentsAreRequired);
            if (argsCount == 1)
            {
                var arg = Expression.Parameter(typeof(int), functionArgumentNames.First());
                FunctionArguments = [arg];
            }
            if (argsCount == 2)
            {
                var arg1 = Expression.Parameter(typeof(int), functionArgumentNames.First());
                var args2 = Expression.Parameter(typeof(int), functionArgumentNames.Last());
                FunctionArguments = [arg1, args2];
            }
        }

        protected override string ExecutionMsg => $"The function {NameToDefine} has been successfully registered.";

        protected override void Define()
        {
            base.Define();

            var expr = GetArithmeticExpression(FunctionDefinition);
            var argsCount = FunctionArguments.Count();

            if(argsCount == 1 )
            {
                var arg = FunctionArguments.First();
                var resultUnary = Expression.Lambda<Func<int, int>>(expr, arg);

                CustomFunctionProvider.RegisterUnaryFunction(NameToDefine, resultUnary);
            }
            if (argsCount == 2)
            {
                var arg1 = FunctionArguments.First();
                var arg2 = FunctionArguments.Last();
                var resultBinary = Expression.Lambda<Func<int, int, int>>(expr, arg1, arg2);

                CustomFunctionProvider.RegisterBinaryFunction(NameToDefine, resultBinary);
            }
            //todo: yeah, I believe it would be possible to implement registration of functions with arbitrary number of arguments, however, I reckon it would be too complicated for a test assignment; for now, max two args 'cause I'm pretty tired
        }

        //todo: for now, a user will be able to define custom arithmetic functions (i.e. containing only operations +, -, *, /)
        private Expression GetExpression(IEvaluable<int> operation) =>
            operation switch
            {
                ConstantOperation constantOperation => Expression.Constant(constantOperation.Evaluate()),
                VariableOperation variableOperation => FunctionArguments.SingleOrDefault(x => x.Name == variableOperation.Value) ?? throw new LispExpressionException($"The implementation of the function {NameToDefine} contains an unknown variable {variableOperation.Value}."),
                ArithmeticOperation arithmeticOperation => GetArithmeticExpression(arithmeticOperation),
                _ => throw new LispExpressionException(Constants.NotSupportedMethodDefinition)
            };

        private BinaryExpression GetArithmeticExpression(ArithmeticOperation arithmeticOperation) 
        {
            var arguments = arithmeticOperation.Operands.Select(x => GetExpression(x)).ToArray();

            if (arguments.Length < 2) throw new LispExpressionException(Constants.IncompleteFuncDef);
            
            var result = arguments.First();
            
            for ( var i = 1; i < arguments.Length; i++)
            {
                result = arithmeticOperation switch
                {
                    AddOperation addOperation => Expression.Add(result, arguments[i]),
                    SubtractOperation addOperation => Expression.Subtract(result, arguments[i]),
                    MultiplyOperation addOperation => Expression.Multiply(result, arguments[i]),
                    DivideOperation addOperation => Expression.Divide(result, arguments[i]),
                    _ => throw new LispExpressionException(Constants.NotSupportedMethodDefinition)
                };
            }
            
            return result as BinaryExpression; 
        }
    }
}
