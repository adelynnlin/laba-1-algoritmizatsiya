//20
//высокий уровень

Console.WriteLine("Введите y:");
double y = double.Parse(Console.ReadLine());
Console.WriteLine("Введите x:");
double x = double.Parse(Console.ReadLine());
Console.WriteLine("Введите a:");
double a = double.Parse(Console.ReadLine());
Console.WriteLine("Введите b:");
double b = double.Parse(Console.ReadLine());
Console.WriteLine("Введите c:");
double c = double.Parse(Console.ReadLine());

Console.WriteLine("U=" + Math.Pow(Math.Tan(y), 3) + (Math.Pow(Math.Sin(x), 5)*Math.Sqrt(b-c)) / Math.Sqrt(a-b+c));