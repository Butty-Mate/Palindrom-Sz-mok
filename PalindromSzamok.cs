using System;

class Program
{
    static void Main()
    {
        int osszeg = 0;
        
        for (int i = 1; i < 1000000; i++)
        {
            string tizes = i.ToString();
            string kettes = Convert.ToString(i, 2);
            
            if (Palindrom(tizes) && Palindrom(kettes))
            {
                osszeg = osszeg + i;
            }
        }
        
        Console.WriteLine("Eredmény: " + osszeg);
    }
    
    static bool Palindrom(string szoveg)
    {
        int hossz = szoveg.Length;
        
        for (int i = 0; i < hossz / 2; i++)
        {
            string elso = szoveg.Substring(i, 1);
            string utolso = szoveg.Substring(hossz - 1 - i, 1);
            
            if (elso != utolso)
            {
                return false;
            }
        }
        
        return true;
    }
}