using SimpleLispInterpreter.Exceptions;
using SimpleLispInterpreter.LispExpression.Interfaces;
using SimpleLispInterpreter.LispParser.Interfaces;
using SimpleLispInterpreter.Vault.Interfaces;
using SimpleLispInterpreter.Helpers;
using SimpleLispInterpreter.LispExpression;
using SimpleLispInterpreter.LispExpression.Operations;
using SimpleLispInterpreter.LispExpression.Base;

namespace SimpleLispInterpreter.LispParser
{
    public class LispParser(IVariableProvider VariableProvider, ICustomFunctionProvider CustomFunctionProvider) : ILispParser
    {
        //todo: probably we could introduce an advanced grammar here and check the input based on that; however, current solution also looks fine, most commom syntax error are caught here; or evaluation will eventually fail

        public ILispExpression ParseLispExpression(string input)
        {
            if(string.IsNullOrEmpty(input)) throw new LispParserException(Constants.EmptyInput);

            var symbols = input
                .Replace("(", " ( ")
                .Replace(")", " ) ")
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if(symbols is not ["(", .., ")"]) throw new LispParserException(Constants.BadSurrounding);

            try
            {
                return ParseLispExpresstion(new Queue<string>(symbols));
            }
            catch(LispParserException)
            {
                throw;
            }
            catch (InvalidOperationException ioe)
            {
                //this will probably happen if we have no more symbols in the input but our code still tries to perform the Dequeue
                //i.e. it should be a syntax error which hasn't been caught in the code below
                throw new LispParserException($"Unexpected format of the input. Contact developers to understand what the following text means. {ioe.Message}", ioe);
            }
            catch(Exception e) 
            {
                //just in case
                throw new LispParserException($"Absolutely unexpected error. Message: {e.Message}", e);
            }
        }

        private LispExpressionBase ParseLispExpresstion(Queue<string> chunks)
        {
            _ = chunks.Dequeue();//skipping the first '('
            var currentChunk = chunks.Dequeue();

            return currentChunk.ToUpper() switch
            {
                Constants.PlusSign or Constants.MinusSign or Constants.MultiplySign or Constants.DivideSign => ParseArithmeticOperation(chunks, currentChunk),
                Constants.MoreThanSign or Constants.LessThanSign or Constants.EqualSign or Constants.NotEqualSign or Constants.MoreOrEqualSign or Constants.LessOrEqualSign => ParseConditionOperation(chunks, currentChunk),
                Constants.IfKeyword => ParseConditionalExpression(chunks),
                Constants.DefineKeyword => ParseDefineExpression(chunks),
                _ => ParseCustomFunctionOperation(chunks, currentChunk)
            };
        }

        private LispConditionalExpression ParseConditionalExpression(Queue<string> chunks) 
        {
            var curChunk = chunks.Dequeue();
                        
            if(curChunk != Constants.OpeningBracketSign) throw new LispParserException(Constants.UnexpectedSymbol + curChunk);
            
            curChunk = chunks.Dequeue();

            var predicate = ParseConditionOperation(chunks, curChunk);
            var cases = FetchOperands(chunks);

            if (cases is not [IEvaluable<int>, IEvaluable<int>]) throw new LispParserException(Constants.TwoCasesForIfStatememnt);
            
            return new LispConditionalExpression(VariableProvider, CustomFunctionProvider) { Predicate = predicate, OptimisticCase = cases.First(), PessimisticCase = cases.Last() };
        }

        private LispDefineExpression ParseDefineExpression(Queue<string> chunks) 
        {
            var curChunk = chunks.Dequeue();
            return curChunk switch
            {
                Constants.OpeningBracketSign => BuildDefineFunctionExpression(chunks, chunks.Dequeue()),
                _ => BuildDefineVariableExpression(chunks, curChunk)
            };
        }

        private DefineVariableExpression BuildDefineVariableExpression(Queue<string> chunks, string variableName)
        {
            var variableValue = FetchOperands(chunks);

            if (variableValue is not [IEvaluable<int>]) throw new LispParserException(Constants.OneValueToAssign);

            return new DefineVariableExpression(variableValue.First(), VariableProvider, CustomFunctionProvider) { NameToDefine = variableName };
        }

        private DefineFunctionExpression BuildDefineFunctionExpression(Queue<string> chunks, string functionName) 
        {
            var funcDeclaration = ParseCustomFunctionOperation(chunks, functionName);
            var funcDef = FetchOperands(chunks).SingleOrDefault() as ArithmeticOperation ?? throw new LispParserException(Constants.OneFuncDefOnly);
            var funcArgs = funcDeclaration.Operands.OfType<VariableOperation>().Select(x => x.Value).ToArray();

            return new DefineFunctionExpression(funcArgs, VariableProvider, CustomFunctionProvider) { FunctionDefinition = funcDef, NameToDefine = functionName };
        }

        private ArithmeticOperation ParseArithmeticOperation(Queue<string> chunks, string operatorSign)
        {
            ArithmeticOperation result = operatorSign switch
            {
                Constants.PlusSign => new AddOperation(VariableProvider, CustomFunctionProvider),
                Constants.MinusSign => new SubtractOperation(VariableProvider, CustomFunctionProvider),
                Constants.MultiplySign => new MultiplyOperation(VariableProvider, CustomFunctionProvider),
                Constants.DivideSign => new DivideOperation(VariableProvider, CustomFunctionProvider),
                _ => throw new LispParserException(Constants.UnexpectedSymbol + operatorSign)
            };

            ParseArithmeticOperands(chunks, result);

            return result;
        }

        private void ParseArithmeticOperands(Queue<string> chunks, ArithmeticOperation result)
        {
            foreach (var operand in FetchOperands(chunks)) result.Operands.Add(operand);
        }

        private List<IEvaluable<int>> FetchOperands(Queue<string> chunks)
        {
            IEvaluable<int> curOperand;
            var curChunk = chunks.Dequeue();
            var operands = new List<IEvaluable<int>>();
            while (curChunk != Constants.ClosingBracketSign)
            {
                curOperand = curChunk switch
                {
                    Constants.OpeningBracketSign => BuildArithmeticOrCustomFunction(chunks),//nested expression
                    _ => BuildConstantOrVariable(curChunk)//number or variable
                };
                operands.Add(curOperand);
                curChunk = chunks.Dequeue();
            }

            return operands;

            IEvaluable<int> BuildConstantOrVariable(string chunk) => int.TryParse(chunk, out var number) ? new ConstantOperation(VariableProvider, CustomFunctionProvider) { Value = number } : new VariableOperation(VariableProvider, CustomFunctionProvider) { Value = chunk };

            IEvaluable<int> BuildArithmeticOrCustomFunction(Queue<string> chunks) =>
                chunks.Peek() switch
                {
                    Constants.PlusSign or Constants.MinusSign or Constants.MultiplySign or Constants.DivideSign => ParseArithmeticOperation(chunks, chunks.Dequeue()),
                    _ => ParseCustomFunctionOperation(chunks, chunks.Dequeue())
                };
        }

        private CustomFunctionOperation ParseCustomFunctionOperation(Queue<string> chunks, string functionName)
        {
            var result = new CustomFunctionOperation(VariableProvider, CustomFunctionProvider) { FunctionName = functionName };

            ParseArithmeticOperands(chunks, result);
            
            return result;
        }

        private ConditionOperation ParseConditionOperation(Queue<string> chunks, string boolOperator)
        {
            var operands = FetchOperands(chunks);
            
            if (operands is not [IEvaluable<int>, IEvaluable<int>]) throw new LispParserException(Constants.TwoOperandsInBool);
            
            return boolOperator switch
            {
                Constants.MoreThanSign => new MoreOperation(VariableProvider, CustomFunctionProvider) { LeftOperand = operands.First(), RightOperand = operands.Last() },
                Constants.LessThanSign => new LessOperation(VariableProvider, CustomFunctionProvider) { LeftOperand = operands.First(), RightOperand = operands.Last() },
                Constants.EqualSign => new EqualOperation(VariableProvider, CustomFunctionProvider) { LeftOperand = operands.First(), RightOperand = operands.Last() },
                Constants.LessOrEqualSign => new LessOrEqualOperation(VariableProvider, CustomFunctionProvider) { LeftOperand = operands.First(), RightOperand = operands.Last() },
                Constants.MoreOrEqualSign => new MoreOrEqualOperation(VariableProvider, CustomFunctionProvider) { LeftOperand = operands.First(), RightOperand = operands.Last() },
                Constants.NotEqualSign => new NotEqualOperation(VariableProvider, CustomFunctionProvider) { LeftOperand = operands.First(), RightOperand = operands.Last() },
                _ => throw new LispParserException(Constants.UnexpectedSymbol + boolOperator)
            };
        }
    }
}
