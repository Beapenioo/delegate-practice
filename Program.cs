
/*
void sum(int x, int y)
{
    Console.WriteLine(x + y);
}

void multiply(int x, int y)
{
    Console.WriteLine(x * y);
}

MathOperation mathDel = new MathOperation(sum);

mathDel(3, 4);

mathDel = new MathOperation(multiply);

mathDel(3, 4);


MathOperation sumDel = new MathOperation(sum);
MathOperation multiplyDel = new MathOperation(multiply);


mathDel = sumDel + multiplyDel;

mathDel(3, 4);

delegate void MathOperation(int a, int b);
*/

/*
void sum(int x, int y)
{
    Console.WriteLine(x + y);
}

void multiply(int x, int y)
{
    Console.WriteLine(x * y);
}

Action<int, int> sumDel = sum;
Action<int, int> multiplyDel = multiply;

sumDel(3, 4);
multiplyDel(3, 4);

int sum2(int x, int y)
{
    return x + y;
}

int multiply2(int x, int y)
{
    return x * y;
}

Func<int, int, int> sumDel2 = sum2;
Func<int, int, int> multiplyDel2 = multiply2;

Console.WriteLine(sumDel2(3, 4));
Console.WriteLine(multiplyDel2(3, 4));

*/


Action<int, int> sumDel = (x, y) => Console.WriteLine(x + y);
Action<int, int> multiplyDel = (x, y) => Console.WriteLine(x * y);

Func<int, int, int> sumDel2 = (x, y) => x + y;
Func<int, int, int> multiplyDel2 = (x, y) => x * y;

sumDel(3, 4);
multiplyDel(3, 4);

Console.WriteLine(sumDel2(3, 4));
Console.WriteLine(multiplyDel2(3, 4));


TemperatureSensor temp = new TemperatureSensor();
temp.OnHighTemperature += (x) => Console.WriteLine("Temp is 50, this is important call.");
temp.OnHighTemperature += (y) => Console.WriteLine("Temp is 60, this is urgent call.");

temp.CheckTemperature(40);
Console.WriteLine("------");
temp.CheckTemperature(50);
Console.WriteLine("------");
temp.CheckTemperature(60);


