Console.WriteLine("Введите двоичное число:");
string num = Console.ReadLine();
int res = Convert.ToInt32(num, 2);
Console.WriteLine("Число в десятичной системе счисления: " + res);

Console.WriteLine("Введите десятичное число:");
string numTwo = Console.ReadLine();
int numberTwo = Convert.ToInt32(numTwo, 10);
string resTwo = Convert.ToString(numberTwo, 2);
Console.WriteLine("Число в двоичной системе счисления: " + resTwo);

Console.WriteLine("Введите Часы:");
string hours = Console.ReadLine();
Console.WriteLine("Введите Минуты:");
string minutes = Console.ReadLine();
int hourZ = Convert.ToInt32(hours, 10);
int minuteZ = Convert.ToInt32(minutes, 10);
int resThree = hourZ * 60 + minuteZ;
Console.WriteLine("Всего минут: " + resThree);
