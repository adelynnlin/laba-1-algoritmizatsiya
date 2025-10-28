
//20
//базовый уровень

Console.WriteLine("Введите e:");
double e = double.Parse(Console.ReadLine());
Console.WriteLine("Введите k:");
double k = double.Parse(Console.ReadLine());
Console.WriteLine("Введите y:");
double y = double.Parse(Console.ReadLine());
Console.WriteLine("Введите x:");
double x = double.Parse(Console.ReadLine());

Console.WriteLine("U=" +Math.Pow(e, k+y) + Math.Tan(x) * Math.Sqrt(y));
Console.ReadKey();