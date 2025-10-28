

//20
//средний уровень

Console.WriteLine("Введите t:");
double t = double.Parse(Console.ReadLine());
Console.WriteLine("Введите l:");
double l = double.Parse(Console.ReadLine());
Console.WriteLine("Введите y:");
double y = double.Parse(Console.ReadLine());
Console.WriteLine("Введите e:");
double e = double.Parse(Console.ReadLine());

Console.WriteLine("K=" + (2*(t*t) + 3*l + 7.2) / Math.Log(y) + Math.Pow(e, 21));