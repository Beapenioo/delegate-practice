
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
