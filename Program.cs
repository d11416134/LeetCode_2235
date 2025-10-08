internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("第一個數字：");
        int a = int.Parse(Console.ReadLine());
        Console.Write("第二個數字：");
        int b = int.Parse(Console.ReadLine());

        Console.Write("二相加等於：");
        Console.Write(Sum(a, b));
        Console.Read();

        int Sum(int num1, int num2)
        {
            //1.輸入
            //int num1,int num2

            return (num1 + num2);


        }
    }
}
