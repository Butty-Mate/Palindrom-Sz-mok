using System;
using System.IO;

class Program
{
    static void Main()
    {
        // Beolvassuk a fájlt
        string[] sorok = File.ReadAllLines("szamok.txt");
        
        // 20x20-as tömb létrehozása
        int[,] tomb = new int[20, 20];
        
        // Feltöltjük a tömböt
        for (int i = 0; i < 20; i++)
        {
            string[] szamok = sorok[i].Split(' ');
            for (int j = 0; j < 20; j++)
            {
                tomb[i, j] = int.Parse(szamok[j]);
            }
        }
        
        int legnagyobb = 0;
        
        // Vízszintesen (jobbra)
        for (int i = 0; i < 20; i++)
        {
            for (int j = 0; j < 17; j++) // csak 17-ig, mert 4 szám kell
            {
                int szorzat = tomb[i, j] * tomb[i, j + 1] * tomb[i, j + 2] * tomb[i, j + 3];
                if (szorzat > legnagyobb)
                {
                    legnagyobb = szorzat;
                }
            }
        }
        
        // Függőlegesen (lefelé)
        for (int i = 0; i < 17; i++) // csak 17-ig, mert 4 szám kell
        {
            for (int j = 0; j < 20; j++)
            {
                int szorzat = tomb[i, j] * tomb[i + 1, j] * tomb[i + 2, j] * tomb[i + 3, j];
                if (szorzat > legnagyobb)
                {
                    legnagyobb = szorzat;
                }
            }
        }
        
        // Átlósan jobbra le
        for (int i = 0; i < 17; i++)
        {
            for (int j = 0; j < 17; j++)
            {
                int szorzat = tomb[i, j] * tomb[i + 1, j + 1] * tomb[i + 2, j + 2] * tomb[i + 3, j + 3];
                if (szorzat > legnagyobb)
                {
                    legnagyobb = szorzat;
                }
            }
        }
        
        // Átlósan balra le
        for (int i = 0; i < 17; i++)
        {
            for (int j = 3; j < 20; j++) // 3-tól kezdjük, mert balra megyünk
            {
                int szorzat = tomb[i, j] * tomb[i + 1, j - 1] * tomb[i + 2, j - 2] * tomb[i + 3, j - 3];
                if (szorzat > legnagyobb)
                {
                    legnagyobb = szorzat;
                }
            }
        }
        
        Console.WriteLine("A legnagyobb szorzat: " + legnagyobb);
    }
}