using SimpleLispInterpreter.Vault.Interfaces;

namespace SimpleLispInterpreter.Vault
{
    //todo: this class could be more sophisticated, good for now
    public class VariableProvider : IVariableProvider
    {
        private readonly Dictionary<string, int> _variablesDict;

        public VariableProvider()
        {
            _variablesDict = [];
        }

        public void AssignValueToVariable(string variableName, int variableValue)
        {
            if(!_variablesDict.TryAdd(variableName, variableValue)) _variablesDict[variableName] = variableValue;
        }

        public int? RetrieveVariableValue(string variableName) => _variablesDict.TryGetValue(variableName, out var result) ? result : null;
    }
}
