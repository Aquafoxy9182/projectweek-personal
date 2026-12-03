using System.Globalization;
using WinkelDomein;
using BetaalSysteemMock;
using System.Runtime.CompilerServices;
using System.ComponentModel;
using System.Security.Cryptography;
using System.Threading.Channels;

namespace KassaApp;

//exual ticket
public class Ticked(string tickedId,string id)
{
    string aantal = "1";
    public List<List<string>> Producten = new List<List<string>>();

    public string id = id;

    public string tickedId = tickedId;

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
            Console.WriteLine($"Orderingsnummer: {ticked1.tickedId}");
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
            Console.WriteLine($"Orderingsnummer: {ticked1.tickedId}");
            Console.WriteLine($"Datum en tijd: {ticked1.id}");

            for (int line = 0; line < lineLenght; line++)
            Console.Write("-");

            Console.WriteLine("\n");

            decimal totaal = 0;

            foreach (List<string> product in ticked1.Producten)
            {
                string naam = product[1];
                string prijs = product[2];
                string btw = product[3];
                string aantal = product[4];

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
                string aantal = product[4];
                int aantalCount = int.Parse(aantal);
                aantalCount += 1;
                product[4] = aantalCount.ToString();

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
    public static void add(Ticked ticked1,string input)
    {
        int aantal = int.Parse(input);
        int aantalCount = int.Parse(ticked1.Producten.Last()[4]);
        aantalCount += Math.Abs(aantal * 1);
        ticked1.Producten.Last()[4] = aantalCount.ToString();
        tickedScreen(ticked1);
    }

    //remove funtion
        public static void remove(Ticked ticked1,string aantal)
    {
        int aantalInt = int.Parse(aantal);
        int aantalCount = int.Parse(ticked1.Producten.Last()[4]);
        Console.WriteLine(aantalCount);
        Console.WriteLine(ticked1.Producten.Count);

        if(ticked1.Producten.Count > -1)
        {
            aantalCount -= aantalInt;
            ticked1.Producten.Last()[4] = aantalCount.ToString();
            if(aantalCount <= 0)
            {
                ticked1.Producten.RemoveAt(ticked1.Producten.Count - 1);
                tickedScreen(ticked1);
            }
            tickedScreen(ticked1);
        }
    }

    //undo function
    public static void undo(bool dellOrAdd, string aantal,Ticked ticked1)
    {
        if(aantal == "0")
        {
            
        }
        else if (dellOrAdd == true)
        {
            add(ticked1,aantal);
        }
        else
        {
            remove(ticked1,aantal);
        }
    }

    //abort
    public static void abort(Ticked ticked1)
    {
        ticked1.Producten.Clear();
    }

    //parked
    public static void park(Ticked ticked1)
    {
        tickedMaker();
        tickedScreen(ticked1);
    }

    //makes tickeds
    static int idNumber = -1;
    static List<Ticked> tickeds = new List<Ticked>();

    public static void tickedMaker()
    {
        string id = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        idNumber++;

        string tickedId = idNumber.ToString();
        Ticked ticked = new Ticked(tickedId,id);

        tickeds.Add(ticked);
    }


    static bool dellOrAdd = false;
    static string memAantal = "0";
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
            //character menu check
            string inputTrim = input.Trim().ToLower().Replace(" ", "");
            foreach(char c in inputTrim)
            {
                if (char.IsLetter(c))
                {
                    //dell check
                    if(inputTrim[0] == 'r')
                    {
                        if(inputTrim.Length == 1)
                        {
                            remove(ticked1,"1");
                        }
                        else if(inputTrim.Length <= 4)
                        {
                            bool isValid = true;
                            for(int index = 1; index < inputTrim.Length; index++)
                            {
                                if (char.IsLetter(inputTrim[index]))
                                {
                                    Console.WriteLine("this is a invaled input");
                                    isValid = false;
                                }
                            }
                            if(isValid == true)
                            {
                                memAantal = input.Remove(0,1);
                                dellOrAdd = false;
                                remove(ticked1,input.Remove(0,1));
                            }
                        }
                    }
                    // add check
                    if(inputTrim[0] == 'a')
                    {
                        if(inputTrim.Length == 1)
                        {
                            add(ticked1,"1");
                        }
                        else if(inputTrim.Length <= 4)
                        {
                            bool isValid = true;
                            for(int index = 1; index < inputTrim.Length; index++)
                            {
                                if (char.IsLetter(inputTrim[index]))
                                {
                                    Console.WriteLine("this is a invaled input");
                                    isValid = false;
                                }
                            }
                            if(isValid == true)
                            {
                                memAantal = inputTrim.Remove(0,1);
                                Console.WriteLine(memAantal);
                                dellOrAdd = true;
                                add(ticked1,inputTrim.Remove(0,1));
                                Console.WriteLine(memAantal);
                            }
                        }
                    }
                    if(inputTrim[0] == 'u')
                    {
                        undo(dellOrAdd,memAantal,ticked1);
                    }
                    if(inputTrim[0] == 'c')
                    {
                        abort(ticked1);
                    }
                    //parking
                    if(inputTrim[0] == 'p')
                    {
                        if(inputTrim.Length > 1)
                        {
                            foreach (Ticked ticked in tickeds)
                            {
                                if (ticked.tickedId == inputTrim.Remove(0, 1))
                                {
                                    idNumber = int.Parse(inputTrim.Remove(0, 1));
                                    tickedScreen(ticked);
                                    break;
                                }
                            }
                        }
                        else
                        {
                            park(ticked1);
                            tickedScreen(tickeds[idNumber]);
                        }
                        
                    }
                    isBarcode = false;
                }
            }
        }
        if(isBarcode == true)
        {
            IsDubbleAndAdd(input,ticked1);
        }
        else if(isBarcode == false)
        {
                
        }
    }

    //start main program
    public static void Main(string[] args)
    {   
        startupCVSCorecet();
        
        tickedMaker();

        while (true)
        {
            Console.WriteLine("geef een barcode in: ");
            string input = Console.ReadLine();

            iswrong(input,tickeds[idNumber]);
        }
    }
}
