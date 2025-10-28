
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