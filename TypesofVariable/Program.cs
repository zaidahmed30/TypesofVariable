public class Program
{
    int x; // Non-static variable
    static int y = 200; // Static variable
    const float pi = 3.14f; // Constant variable
    readonly bool flag; // Readonly variable
    public Program(int x, bool flag)
    {
        this.x = x;
        this.flag = flag;
    }
    static void Main()
    {
        Console.WriteLine(y);
        Console.WriteLine(pi);
        Program p1 = new Program(50, true);
        Program p2 = new Program(150, false);
        Console.WriteLine(p1.x+" "+p2.x);
        Console.WriteLine(p1.flag + " " + p2.flag);

    }
}