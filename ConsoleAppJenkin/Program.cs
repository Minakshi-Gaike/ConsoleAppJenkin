class Program 
{
    public void Add()
    {
        int a = 1;
        int b= 2;
        int c = a + b;
        Console.WriteLine("Add="+c);
    }
    public static void main(string[] args)
    {
        Program p=new Program();
        p.Add();
    }

}
