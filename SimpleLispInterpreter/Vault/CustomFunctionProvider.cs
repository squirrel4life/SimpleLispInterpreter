using SimpleLispInterpreter.Vault.Interfaces;
using System.Linq.Expressions;

namespace SimpleLispInterpreter.Vault
{
    //todo: this class could be more sophisticated, good for now
    public class CustomFunctionProvider : ICustomFunctionProvider
    {
        private readonly Dictionary<string, Expression<Func<int, int>>> _unaryFuncDict;
        private readonly Dictionary<string, Expression<Func<int, int, int>>> _binaryFuncDict;

        public CustomFunctionProvider() 
        {
            _unaryFuncDict = [];
            _binaryFuncDict = [];
        }
        public Expression<Func<int, int, int>> FetchBinaryFunctionDefinition(string functionName) => _binaryFuncDict.GetValueOrDefault(functionName);

        public Expression<Func<int, int>> FetchUnaryFunctionDefinition(string functionName) => _unaryFuncDict.GetValueOrDefault(functionName);

        public void RegisterBinaryFunction(string functionName, Expression<Func<int, int, int>> methodDefinition)
        {
            if(!_binaryFuncDict.TryAdd(functionName, methodDefinition)) _binaryFuncDict[functionName] = methodDefinition;
        }

        public void RegisterUnaryFunction(string functionName, Expression<Func<int, int>> methodDefinition)
        {
            if (!_unaryFuncDict.TryAdd(functionName, methodDefinition)) _unaryFuncDict[functionName] = methodDefinition;
        }
    }
}
