using System.Collections.Frozen;
using System.IO.Pipelines;
using System.Runtime;

class VNNumber
{
    public override bool Equals(object? obj)
    {
        if (obj is not VNNumber other)
        {
            return false;
        }
        return Elements.SetEquals(other.Elements);
    }

    public override int GetHashCode()
    {
        int hash = 0;

        foreach (VNNumber x in Elements)
        {
            hash ^= x.GetHashCode();
        }

        return hash;
    }
    // The 2 overrides effectively make it so that one instance of 6 in this and another instance of 6 equal each other 
    // instead of being 2 different sets, which means that a more mathematically pleasing method of comparing the sets is possible
    // e.g. instead of checking whether the value of 6 is greater than 5 it checks whether 6 contains the set of 5
    // This is more efficient in compute and is much more interesting as an implementation 

    public HashSet<VNNumber> Elements = new HashSet<VNNumber>();

    /// <summary> Constant value zero, or {}, this represents integer value 0 in the natural number set </summary>
    public static VNNumber Zero()
    {
        return new VNNumber(); // In Von-Neuman Natural numbers based on set theory this is 0 due to being an empty set
    }

    /// <summary>
    /// Gets the successor of the input, this function has the same effect as adding 1 to something 
    /// </summary>
    /// <param name="n"> An arbitrary VNNumber </param>
    /// <returns> Returns a VNNumber, this is the successor of n e.g. 
    /// Suc({{}, {{}},{{}, {{}}}}) = {{}, {{}},{{}, {{}}}, {{{}, {{}},{{}, {{}}}}}}
    /// Or in plain terms Suc(3) = 4 </returns>
    public static VNNumber Suc(VNNumber n)
    {
        VNNumber result = Zero();

        foreach (VNNumber x in n.Elements)
            result.Elements.Add(x);

        result.Elements.Add(n);
        return result;
    }
    /// <summary> Constant value one, or {{}}, this represents integer value 1 in the natural number set </summary>
    public static VNNumber One()
    {
        return Suc(Zero()); // Succesor of zero is one, this is obvious. Used as a constant throughout the code to prevent redefining 
    }

    /// <summary> Compares n and m in a greater than operation </summary>
    /// <param name="n"> Von-Neuman set number; must be of the VNNumber type</param>
    /// <param name="m"> Von-Neuman set number; must be of the VNNumber type </param>
    /// <returns> True if n > m. False if not</returns>
    public static bool GreaterThan(VNNumber n, VNNumber m)
    {
        return n.Elements.Contains(m); // Returns true or false based on if n contains m, if it does then n is greater.
    }
    /// <summary> Compares n and m in a less than operation </summary>
    /// <param name="n"> Von-Neuman set number; must be of the VNNumber type</param>
    /// <param name="m"> Von-Neuman set number; must be of the VNNumber type </param>
    /// <returns> True if n < m. False if not</returns>
    public static bool LessThan(VNNumber n, VNNumber m)
    {
        return m.Elements.Contains(n);
    }

    /// <summary>
    /// Checks if the VNNumber is equivilent to zero 
    /// </summary>
    /// <param name="n"> Arbitrary VNNumber; must be of the VNNumber type</param>
    /// <returns> true if parameter 'n' is equivilent to zero, false if not </returns>
    public static bool IsZero(VNNumber n)
    {
        if (n.Equals(Zero()))
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// Finds the previous number 
    /// </summary>
    /// <param name="n"> An arbitrary VNNumber </param>
    /// <returns> The VNNumber before </returns>
    public static VNNumber Pred(VNNumber n)
    {
        VNNumber result = Zero();
        foreach (VNNumber x in n.Elements)
        {
            foreach (VNNumber y in x.Elements)
            {
                result.Elements.Add(y);
            }
        }
        return result;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="n"></param>
    /// <param name="m"></param>
    /// <returns></returns>
    public static VNNumber VNAdd(VNNumber n, VNNumber m)
    {
        if (IsZero(m))
        {
            return n;
        }
        return Suc(VNAdd(n, Pred(m)));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="n"></param>
    /// <param name="m"></param>
    /// <returns></returns>
    public static VNNumber VNSub(VNNumber n, VNNumber m)
    {
        if (IsZero(m) || IsZero(n))
        {
            return n;
        }    
        return VNSub(Pred(n),Pred(m));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="n"></param>
    /// <param name="m"></param>
    /// <returns></returns>
    public static VNNumber VNMul(VNNumber n, VNNumber m)
    {
        if (IsZero(n))
        {
            return Zero(); 
        }
        return VNAdd(m,VNMul(Pred(n),m));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="n"></param>
    /// <param name="m"></param>
    /// <returns></returns>
    public static VNNumber VNExp(VNNumber n, VNNumber m)
    {
        if (IsZero(m))
        {
            return One();
        }
        return VNMul(m, VNExp(n,Pred(m)));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="n"></param>
    /// <returns></returns>
    public static VNNumber VNFac(VNNumber n)
    {
        if (IsZero(n))
        {
            return One();
        }
        return VNMul(n, VNFac(Pred(n)));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="n"></param>
    /// <param name="m"></param>
    /// <returns></returns>
    /// <exception cref="DivideByZeroException"></exception>
    public static VNNumber VNDiv(VNNumber n, VNNumber m)
    {
        if (IsZero(m))
        {
            throw new DivideByZeroException();
        }
        if (LessThan(n,m))
        {
            return Zero();
        }
        return Suc(VNDiv(VNSub(n,m),m));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="n"></param>
    /// <param name="m"></param>
    /// <returns></returns>
    public static VNNumber VNMod(VNNumber n, VNNumber m)
    {
        if (IsZero(m))
        {
            throw new DivideByZeroException();
        }
        if (LessThan(n, m))
        {
            return n;
        }
        return VNMod(VNSub(n, m), m);
    }
}

class Program
{
    static void Main()
    {
        string a = "";
        string b = "";
        VNNumber n = VNNumber.Zero();
        VNNumber m = VNNumber.Zero();
        string WantedFunc = "";
        bool Continue = true;
        
        while (Continue)
        {
            Console.WriteLine("0. Add \n1. Sub \n2. Multiply \n3. Divide \n4. Mod \n5. Factorial \n6. Exponent \n7. Quit");
            WantedFunc = Console.ReadLine() ?? "0";

            if (WantedFunc == "0") // Addition
            {
                Console.WriteLine("Add does operation n + m");
                Console.Write("Define n: ");
                a = Console.ReadLine() ?? "1";
                Console.Write("Define m: ");
                b = Console.ReadLine() ?? "1";

                // Try catch blocks are error checking 
                try
                {
                    Convert.ToUInt32(a);
                }
                catch
                {
                    Console.WriteLine("Number 'n' has some error");
                }
                try
                {
                    Convert.ToUInt32(b);
                }
                catch
                {
                    Console.WriteLine("Number 'm' has some error");
                }
                // Basic error checking over, now I just trust the user

                for (int i = 0; i < Convert.ToUInt32(a); i++)
                {
                    n = VNNumber.Suc(n);
                }
                for (int i = 0; i < Convert.ToUInt32(b); i++)
                {
                    m = VNNumber.Suc(m);            
                }
                Console.WriteLine("Result is: " + VNNumber.VNAdd(n,m).Elements.Count);
            }
            else if (WantedFunc == "1") // Subtraction
            {
                Console.WriteLine("Add does operation n - m");
                Console.Write("Define n: ");
                a = Console.ReadLine() ?? "1";
                Console.Write("Define m: ");
                b = Console.ReadLine() ?? "1";

                // Try catch blocks are error checking 
                try
                {
                    Convert.ToUInt32(a);
                }
                catch
                {
                    Console.WriteLine("Number 'n' has some error");
                }
                try
                {
                    Convert.ToUInt32(b);
                }
                catch
                {
                    Console.WriteLine("Number 'm' has some error");
                }
                // Basic error checking over, now I just trust the user

                for (int i = 0; i < Convert.ToUInt32(a); i++)
                {
                    n = VNNumber.Suc(n);
                }
                for (int i = 0; i < Convert.ToUInt32(b); i++)
                {
                    m = VNNumber.Suc(m);            
                }
                Console.WriteLine("Result is: " + VNNumber.VNSub(n,m).Elements.Count);
            }
            else if (WantedFunc == "2") // Multiplication
            {
                Console.WriteLine("Add does operation n * m");
                Console.Write("Define n: ");
                a = Console.ReadLine() ?? "1";
                Console.Write("Define m: ");
                b = Console.ReadLine() ?? "1";

                // Try catch blocks are error checking 
                try
                {
                    Convert.ToUInt32(a);
                }
                catch
                {
                    Console.WriteLine("Number 'n' has some error");
                }
                try
                {
                    Convert.ToUInt32(b);
                }
                catch
                {
                    Console.WriteLine("Number 'm' has some error");
                }
                // Basic error checking over, now I just trust the user

                for (int i = 0; i < Convert.ToUInt32(a); i++)
                {
                    n = VNNumber.Suc(n);
                }
                for (int i = 0; i < Convert.ToUInt32(b); i++)
                {
                    m = VNNumber.Suc(m);            
                }
                Console.WriteLine("Result is: " + VNNumber.VNMul(n,m).Elements.Count);
            }
            else if (WantedFunc == "3") // Division
            {
                Console.WriteLine("Add does operation n / m");
                Console.Write("Define n: ");
                a = Console.ReadLine() ?? "1";
                Console.Write("Define m: ");
                b = Console.ReadLine() ?? "1";

                // Try catch blocks are error checking 
                try
                {
                    Convert.ToUInt32(a);
                }
                catch
                {
                    Console.WriteLine("Number 'n' has some error");
                }
                try
                {
                    Convert.ToUInt32(b);
                }
                catch
                {
                    Console.WriteLine("Number 'm' has some error");
                }
                // Basic error checking over, now I just trust the user

                for (int i = 0; i < Convert.ToUInt32(a); i++)
                {
                    n = VNNumber.Suc(n);
                }
                for (int i = 0; i < Convert.ToUInt32(b); i++)
                {
                    m = VNNumber.Suc(m);            
                }
                Console.WriteLine("Result is: " + VNNumber.VNDiv(n,m).Elements.Count);
            }
            else if (WantedFunc == "4") // Modulus
            {
                Console.WriteLine("Add does operation Mod(n, m)");
                Console.Write("Define n: ");
                a = Console.ReadLine() ?? "1";
                Console.Write("Define m: ");
                b = Console.ReadLine() ?? "1";

                // Try catch blocks are error checking 
                try
                {
                    Convert.ToUInt32(a);
                }
                catch
                {
                    Console.WriteLine("Number 'n' has some error");
                }
                try
                {
                    Convert.ToUInt32(b);
                }
                catch
                {
                    Console.WriteLine("Number 'm' has some error");
                }
                // Basic error checking over, now I just trust the user

                for (int i = 0; i < Convert.ToUInt32(a); i++)
                {
                    n = VNNumber.Suc(n);
                }
                for (int i = 0; i < Convert.ToUInt32(b); i++)
                {
                    m = VNNumber.Suc(m);            
                }
                Console.WriteLine("Result is: " + VNNumber.VNMod(n,m).Elements.Count);   
            }
            else if (WantedFunc == "5") // Factorial
            {
                Console.WriteLine("Add does operation n!");
                Console.Write("Define n: ");
                a = Console.ReadLine() ?? "1";

                // Try catch blocks are error checking 
                try
                {
                    Convert.ToUInt32(a);
                }
                catch
                {
                    Console.WriteLine("Number 'n' has some error");
                }
                // Basic error checking over, now I just trust the user

                for (int i = 0; i < Convert.ToUInt32(a); i++)
                {
                    n = VNNumber.Suc(n);
                }
                Console.WriteLine("Result is: " + VNNumber.VNFac(n).Elements.Count);
            }
            else if (WantedFunc == "6") // Exponent
            {
                Console.WriteLine("Add does operation n^m");
                Console.Write("Define n: ");
                a = Console.ReadLine() ?? "1";
                Console.Write("Define m: ");
                b = Console.ReadLine() ?? "1";

                // Try catch blocks are error checking 
                try
                {
                    Convert.ToUInt32(a);
                }
                catch
                {
                    Console.WriteLine("Number 'n' has some error");
                }
                try
                {
                    Convert.ToUInt32(b);
                }
                catch
                {
                    Console.WriteLine("Number 'm' has some error");
                }
                // Basic error checking over, now I just trust the user

                for (int i = 0; i < Convert.ToUInt32(a); i++)
                {
                    n = VNNumber.Suc(n);
                }
                for (int i = 0; i < Convert.ToUInt32(b); i++)
                {
                    m = VNNumber.Suc(m);            
                }
                Console.WriteLine("Result is: " + VNNumber.VNExp(n,m).Elements.Count);
            }
            else if (WantedFunc == "6") // Quit
            {
                Continue = false;
            }
            else
            {
                Console.WriteLine("Command not recognised");
            } 
        }
    }
}
