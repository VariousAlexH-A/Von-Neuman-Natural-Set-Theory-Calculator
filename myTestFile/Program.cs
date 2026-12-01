static int myaddition(string a, string b)
{
    int A;
    int B;
    try
    {
        A = Convert.ToInt32(a);
        B = Convert.ToInt32(b);
        return A + B;
    }
    catch 
    {
        Console.WriteLine("Please ensure inputs are numbers");
    }
    return -999;
}



Console.WriteLine("Hello, World!");
