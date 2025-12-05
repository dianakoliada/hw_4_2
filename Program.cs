int result = 0;
Console.WriteLine("Enter two integers:");
int num1 = Convert.ToInt32(Console.ReadLine());
int num2 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Enter operation +, -, *, /");
char operation = Console.ReadKey().KeyChar;
Console.WriteLine();

switch (operation) {
    case '+': result = num1 + num2; break;
    case '-': result = num1 - num2; break;
    case '*': result = num1 * num2; break;
    case '/':
        if (num2 != 0)
        {
            result = num1 / num2;
        }
        else {
            Console.WriteLine("Cannot divide by zero!");
        }
        break;
    default:
        Console.WriteLine("Unsupported operation");
        break;

}
;
Console.WriteLine(result);

