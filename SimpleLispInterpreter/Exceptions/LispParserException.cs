namespace SimpleLispInterpreter.Exceptions
{
    public class LispParserException : Exception
    {
        public LispParserException() { }

        public LispParserException(string message) : base(message) { }

        public LispParserException(string message, Exception innerException) : base(message, innerException) { }
    }
}
