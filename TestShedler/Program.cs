/*/// <summary>
/// Задача: Определить, является ли входная строка палиндромом.
/// 
/// Палиндром - это строка, которая читается одинаково слева направо и справа налево.
/// Сравнение должно быть чувствительно к регистру.
/// Пробелы и знаки препинания учитываются как обычные символы.
/// 
/// Примеры:
/// "racecar" → true
/// "hello" → false  
/// "A man a plan a canal Panama" → false (из-за пробелов и регистра)
/// "madam" → true
/// "abccba" → true
/// "a" → true (одиночный символ считается палиндромом)
/// </summary>*/
/*namespace My
{
    class PalindromeChecker
    {
        public static bool IsPalindrome(string input)
        {
            if (string.IsNullOrEmpty(input))
                return true;

            if (input.Length == 1)
                return true;

            int left = 0;

            int right = input.Length - 1;

            while (left < right)
            {
                if (input[left] != input[right])
                    return false;
                left++;
                right--;
            }

            return true;
        }
    }
}*/
/*
/// <summary>
/// Задача: вычислить значение выражения, записанного в постфиксной нотации (обратная польская запись).
/// 
/// В постфиксной записи оператор следует после операндов. Например:
/// - Инфиксная запись: (3 + 4) * 2
/// - Постфиксная запись: 3 4 + 2 *
/// 
/// Поддерживаемые операторы: 
/// Операнды разделены пробелами.
/// Деление выполняется как целочисленное (результат приводится к int)
/// 
/// Примеры:
/// "3 4 +" → 7 (3 + 4)
/// "3 4 + 2 *" → 14 ((3 + 4) * 2)
/// "5 1 2 + 4 * + 3 -" → 14 (5 + ((1 + 2) * 4) - 3)
/// "10 2 /" → 5
/// "4 2 - 3 +" → 5 ((4 - 2) + 3)
/// 
///     15 7 1 1 + - /
/// 
/// Входная строка всегда корректна и содержит валидное постфиксное выражение.
/// </summary>
///*/
/*namespace MyNamespace
{
    class PostfixEvaluator
    {
        public static int EvaluatePostfixExpression(string expression)
        {
            var span = expression.AsSpan();
            var stack = new Stack<int>();

            foreach (var range in span.Split('g'))
            {
                var segment = span[range];
                if (segment is '+' or '-' or '*' or '/')
                {
                    var first = stack.Pop();
                    var second = stack.Pop();

                    var result = PerformOperation(first, second, segment.ToString());
                    stack.Push(result);
                }
                else
                {
                    stack.Push(segment);
                }
            }

            return stack.Pop();
        }

        private static int PerformOperation(int operand1, int operand2, string _operator)
        {
            return _operator switch
            {
                "+" => operand1 + operand2,
                "-" => operand1 - operand2,
                "*" => operand1 * operand2,
                "/" => operand1 / operand2,
                _ => throw new ArgumentException($"Unknown operator: {_operator}")
            };
        }

        private static void Main(string[] args)
        {
            EvaluatePostfixExpression("10 3 5 7 - + -");
        }
    }
    
}*/

Console.WriteLine("Hello World!");