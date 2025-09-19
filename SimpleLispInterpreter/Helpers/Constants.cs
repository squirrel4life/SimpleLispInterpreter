namespace SimpleLispInterpreter.Helpers
{
    public static class Constants
    {
        //Error messages
        public const string MultiArgFunctionsNotSupported = "Functions with more than two arguments are not supported yet.";
        public const string ArgumentsAreRequired = "Arguments are required for the operation.";
        public const string DivisionByZeroBanned = "Division by 0 is not supported since we don't know from which side it's approached.";
        public const string NotSupportedMethodDefinition = "This type of custom methods is not supported yet.";
        public const string IncompleteFuncDef = "This function's definition is not complete, try to include more operands.";
        public const string EmptyInput = "The input string is empty.";
        public const string IdentifierNotAllowed = "Such identifier cannot be registered since this word is reserved.";
        public const string BadSurrounding = "A Lisp expression must start with '(' and end with ')'.";
        public const string UnexpectedSymbol = "Unexpected symbol ";
        public const string TwoOperandsInBool = "A boolean operation must accept exactly two evaluable operands to compare.";
        public const string TwoCasesForIfStatememnt = "A conditional statement must have exactly two possible outcomes.";
        public const string OneValueToAssign = "Exactly one value at a time can be assigned to a variable.";
        public const string IncorrectFuncDefSyntax = "Incorrect syntax of a function definition. It should look like this: (define (<func_name> <args>) (<arithmetic_expression_with_args>)).";
        public const string OneFuncDefOnly = "Multiple function definitions are not allowed.";

        //Keywords
        public const string DefineKeyword = "DEFINE";
        public const string IfKeyword = "IF";
        public const string PlusSign = "+";
        public const string MinusSign = "-";
        public const string MultiplySign = "*";
        public const string DivideSign = "/";
        public const string MoreThanSign = ">";
        public const string LessThanSign = "<";
        public const string EqualSign = "=";
        public const string NotEqualSign = "!=";
        public const string MoreOrEqualSign = ">=";
        public const string LessOrEqualSign = "<=";
        public const string OpeningBracketSign = "(";
        public const string ClosingBracketSign = ")";
        public const string ReservedWords = $"{DefineKeyword},{IfKeyword},{PlusSign},{MinusSign},{MultiplySign},{DivideSign},{MoreThanSign},{LessThanSign},{EqualSign},{NotEqualSign},{MoreOrEqualSign},{LessOrEqualSign},{OpeningBracketSign},{ClosingBracketSign}";
    }
}
