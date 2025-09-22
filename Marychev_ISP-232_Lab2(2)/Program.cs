//double number = 313.213123123;
//Console.WriteLine($"{number:F0}");
//Console.WriteLine($"{number:C}");
//Console.WriteLine($"{number:P}");
//int number = int.Parse(Console.ReadLine());
//if (number > 0)
//{
//    Console.WriteLine("Число положительное");
//}
//else if (number == 0)
//{
//    Console.WriteLine("Число 0");
//} else
//    {
//        Console.WriteLine("Число отрицательное");
//    }

//int x = int.Parse(Console.ReadLine());
//int y = int.Parse(Console.ReadLine());
//int z = (x > y) ? (x + y) : (x - y);

string nameGame = Console.ReadLine().ToLower();
switch (nameGame)
{
    case "minecraft":
        Console.WriteLine("Ваша игра Minecraft");
        break;
    case "dota 2":
        Console.WriteLine("Ваша игра Dota 2");
        break;
    default:
        Console.WriteLine("Игра не найдена");
        break;
}