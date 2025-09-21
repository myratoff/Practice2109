//Задача: Запросите у пользователя два числа и операцию (+, -, *, /). Выполните операцию и выведите результат. Учтите деление на ноль.
using Practice2109.Models;

Dictionary<int, string> menu = new Dictionary<int, string>()
{
    {1, "Сложение"},
    {2, "Вычитание" },
    {3, "Умножение" },
    {4, "Деление" },
};

while (true)
{
    ConsoleMenu();
    var operation = InitealisOperation();
    Calculate(operation);
}

#region MainLogic
void ConsoleMenu()
{
    foreach (var menuItem in menu)
        Console.WriteLine(menuItem.Key + " - " + menuItem.Value);
}

Operation InitealisOperation()
{
    Console.Write("Выберите операцию: ");
    var operation = new OperationRepository().GetById(Convert.ToInt32(Console.ReadLine()));
    return operation;
}

void Calculate(Operation operation)
{
    if (operation.Id != 0)
    {

        Console.Write("Введите число №1: ");
        operation.Number1 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введите число №2: ");
        operation.Number2 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Результат {1}: {0}", operation.Result, operation.Name);
    }
    else
    {
        Console.WriteLine("Такой операции не существует");
    }
}
#endregion