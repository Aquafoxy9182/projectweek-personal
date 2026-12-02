using System.Globalization;
using WinkelDomein;
using BetaalSysteemMock;
using System.Runtime.CompilerServices;
using System.ComponentModel;
using System.Security.Cryptography;
using System.Threading.Channels;

namespace KassaApp;

//exual ticket
public class Ticked(string tickedId)
{
    string aantal = "1";
    public List<List<string>> Producten = new List<List<string>>();

    public void getInfo(string barcode)
    {
        string path = Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..", "..",
            "data",
            "producten.csv"
        );

        string[] info = File.ReadAllLines(path);

        foreach (string line in info)
        {
            string[] values = line.Split(';');

            if (values[0] == barcode)
            {
                List<string> Product = new List<string>();

                Product.Add(values[0]);//barcode
                Product.Add(values[1]);//name
                Product.Add(values[2]);//price
                Product.Add(values[3]);//btw
                Product.Add(tickedId);
                Product.Add(aantal);

                Producten.Add(Product);

                return;
            }
        }   
    }
}

public class Program
{
    public static void startupCVSCorecet()
    {
            int count = 0;
            string path = Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..", "..",
            "data",
            "producten.csv"
        );

        string[] info = File.ReadAllLines(path);

        foreach (string line in info)
        {
            count += 1;
        }
        Console.WriteLine($"lines in  vsc bestand {count}");
    }
    //ticket show screen
    public static void tickedScreen(Ticked ticked1)
    {
        Console.Clear();
        int lineLenght = 40;

        if(ticked1.Producten.Count == 0)
        {
            for (int line = 0; line < lineLenght; line++)
            Console.Write("-");

            Console.WriteLine("\nMERCATO 9000");
            Console.WriteLine($"Orderingsnummer: None");
            Console.WriteLine($"Datum en tijd: {DateTime.Now}");

            for (int line = 0; line < lineLenght; line++)
            Console.Write("-");

            Console.WriteLine("\n");
            
        }
        else
        {
            for (int line = 0; line < lineLenght; line++)
            Console.Write("-");

            Console.WriteLine("\nMERCATO 9000");
            Console.WriteLine($"Orderingsnummer: {ticked1.Producten[0][4]}");
            Console.WriteLine($"Datum en tijd: {DateTime.Now}");

            for (int line = 0; line < lineLenght; line++)
            Console.Write("-");

            Console.WriteLine("\n");

            decimal totaal = 0;

            foreach (List<string> product in ticked1.Producten)
            {
                string naam = product[1];
                string prijs = product[2];
                string btw = product[3];
                string aantal = product[5];

                decimal productPrijs = decimal.Parse
                (
                    prijs,
                    CultureInfo.InvariantCulture
                );

                decimal btwPercentage = decimal.Parse
                (
                    btw,
                    CultureInfo.InvariantCulture
                );

                decimal aantaldec = decimal.Parse(aantal);

                decimal productPrijsInc = (productPrijs * aantaldec) + (productPrijs /  100) * btwPercentage;

                totaal += productPrijsInc;

                Console.WriteLine($"x{aantal} Naam: {naam}");
                Console.WriteLine($"Prijs: €{productPrijs:F2}      {btwPercentage:f2}%");
                for (int line = 0; line < lineLenght; line++)
                Console.Write("-");
                Console.WriteLine("\n");
            }

            Console.WriteLine($"TOTAAL INC: €{totaal:F2}");
        }
    }

    //checks if dubble than prints
    public static void IsDubbleAndAdd(string barcode,Ticked ticked1)
    {
        bool isdubble = false;
        foreach (List<string> product in ticked1.Producten)
        {
            string barcodeOld = product[0];
            if (barcode == barcodeOld)
            {
                string aantal = product[5];
                int aantalCount = int.Parse(aantal);
                aantalCount += 1;
                product[5] = aantalCount.ToString();

                isdubble = true;
                tickedScreen(ticked1);
                break;
            }

        }
        if (isdubble == false)
        {
            ticked1.getInfo(barcode);
            tickedScreen(ticked1);
        }
    }

    //add function
    public static void add(string input,Ticked ticked1)
    {
        int barcodelengt = input.Length;
        if(barcodelengt <= 3)
        {
            int aantal = int.Parse(input);
            int aantalCount = int.Parse(ticked1.Producten.Last()[5]);
            aantalCount += aantal;
            ticked1.Producten.Last()[5] = aantalCount.ToString();
            tickedScreen(ticked1);
        }
        else
        {
            tickedScreen(ticked1);
        }
    }

    //remove funtion
        public static void remove(Ticked ticked1)
    {
        int aantalCount = int.Parse(ticked1.Producten.Last()[5]);
        Console.WriteLine(aantalCount);
        Console.WriteLine(ticked1.Producten.Count);

        if(aantalCount <= 1)
        {
            Console.WriteLine("hello");
            ticked1.Producten.RemoveAt(ticked1.Producten.Count - 1);
            tickedScreen(ticked1);
        }
        else if(ticked1.Producten.Count > -1)
        {
            Console.WriteLine("hell2o");
            aantalCount -= 1;
            ticked1.Producten.Last()[5] = aantalCount.ToString();
            tickedScreen(ticked1);
        }
    }

    //makes tickeds
    public static Ticked tickedMaker(int id)
    {   
        string tickedId = id.ToString();
        Ticked ticked1 = new Ticked(tickedId);

        return ticked1;
    }

    //looks for null and wrong inputs
    public static void iswrong(string input,Ticked ticked1)
    {
        bool isBarcode = true;
        if(input == "")
        {
            Console.WriteLine("null input detected input");
        }
        else if(ticked1.Producten.Count == 0)
        {
            isBarcode  = false;
            string path = Path.Combine
            (
            AppContext.BaseDirectory,
            "..", "..", "..", "..",
            "data",
            "producten.csv"
            );
            string[] info = File.ReadAllLines(path);
            foreach (string line in info)
            {
                string[] values = line.Split(';');

                if (values[0] == input)
                {
                    isBarcode = true;
                    break;
                }
            }
        }
        else 
        {
            foreach(char c in input)
            {
                if (char.IsLetter(c))
                {
                    if(char.ToLower(c) == 'd')
                    {
                        remove(ticked1);
                    }
                    isBarcode = false;
                }
            }
        }
        if(isBarcode == true)
        {
            IsDubbleAndAdd(input,ticked1);
            add(input,ticked1);
        }
        else if(isBarcode == false)
        {
                
        }
    }

    //start main program
    public static void Main(string[] args)
    {   
        startupCVSCorecet();
        int id = 0;
        id += 1;

        Ticked ticked1 = tickedMaker(id);

        while (true)
        {
            Console.WriteLine("geef een barcode in: ");
            string input = Console.ReadLine();

            iswrong(input,ticked1);
            Console.WriteLine(ticked1.Producten.Count);
        }
    }
}
