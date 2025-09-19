using SimpleLispInterpreter.LispInterpreter.Interfaces;
using SimpleLispInterpreter.Vault;

namespace SimpleLispInterpreter.Bootstrap
{
    public class KindaBootstrap
    {
        public KindaBootstrap() 
        {
            Register();
        }

        public ILispInterpreter GetLispInterpreter() => KindaContainer.LispInterpreter;

        private void Register()
        {
            var variableProvider = new VariableProvider();
            var custonFunctionProvider = new CustomFunctionProvider();
            var lispParser = new LispParser.LispParser(variableProvider, custonFunctionProvider);

            KindaContainer.LispInterpreter = new LispInterpreter.LispInterpreter(lispParser);
        }

        private static class KindaContainer
        {
            public static ILispInterpreter LispInterpreter { get; set; }    
        }
    }
}
