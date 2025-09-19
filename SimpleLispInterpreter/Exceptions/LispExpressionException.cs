namespace SimpleLispInterpreter.Exceptions
{
    public class LispExpressionException : Exception
    {
        public LispExpressionException() { }
        public LispExpressionException(string message) : base(message) { }
    }
}
