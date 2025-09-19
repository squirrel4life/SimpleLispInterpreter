namespace SimpleLispInterpreter.Vault.Interfaces
{
    public interface IVariableProvider
    {
        int? RetrieveVariableValue(string variableName);
        void AssignValueToVariable(string variableName, int variableValue);
    }
}
