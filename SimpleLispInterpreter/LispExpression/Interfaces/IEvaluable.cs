namespace SimpleLispInterpreter.LispExpression.Interfaces
{
    public interface IEvaluable<TResult> where TResult : struct
    {
        TResult Evaluate();
    }
}
