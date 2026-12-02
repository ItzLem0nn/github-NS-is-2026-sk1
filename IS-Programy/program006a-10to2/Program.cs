using System.Transactions;

string again = "a";

// Řídící cyklus programu
while (again.ToLower() == "a")
{
    Console.Clear();

    // Hlavička programu
    Console.WriteLine("**************************************************");
    Console.WriteLine("**Převod maxima z desítkové soustavy do dvojkové**");
    Console.WriteLine("**************************************************");
    Console.WriteLine("****************Nicol Schánělová******************");
    Console.WriteLine("**************************************************");

    // Počet generovaných čísel větší než 0
    Console.Write("Zadejte počet generovaných čísel (přirozené číslo): ");
    int n;
    while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
    {
        Console.Write("Nezadali jste přirozené číslo. Zadejte počet čísel znovu: ");
    }

    // Načtení dolní meze
    Console.Write("Zadejte dolní mez (celé číslo): ");
    int LowerBound;
    while (!int.TryParse(Console.ReadLine(), out LowerBound))
    {
        Console.Write("Nezadali jste celé číslo. Zadejte dolní mez znovu: ");
    }

    // Načtení horní meze
    Console.Write("Zadejte horní mez (celé číslo, větší nebo rovno dolní meze): ");
    int UpperBound;
    while (!int.TryParse(Console.ReadLine(), out UpperBound) || UpperBound < LowerBound)
    {
        Console.Write("Horní mez musí být celé číslo a nesmí být menší než dolní mez. Zadejte znovu: ");
    }

    //rekapitulace zadaných hodnot
    Console.WriteLine();
    Console.WriteLine ("===============================");
    Console.WriteLine($"Počet generovaných čísel: {n}; Dolní mez: {LowerBound}; Horní mez: {UpperBound}");
    Console.WriteLine("===============================");
    Console.WriteLine();


    // Deklarace a alokace pole pro generovaná čísla
    int[] myRandNumbs = new int[n];

    // Inicializace generátoru náhočných čísel
    Random myRandNumb = new Random();
    //Random myRandNumb = new Random(50); - při opakovaném spuštění programu se vygenerují stejná čísla, protože je generátor inicializován stejným semínkem (seedem)

    // Generování náhodných čísel a jejich uložení do pole
    Console.WriteLine();
    Console.WriteLine("================================");
    Console.WriteLine("Vygenerovaná pseudonáhodná čísla:");
    for (int i = 0; i < myRandNumbs.Length; i++)
    {
        myRandNumbs[i] = myRandNumb.Next(LowerBound, UpperBound + 1);
        Console.Write($"{myRandNumbs[i]}; ");
    }

    int max = myRandNumbs[0];
    
    for (int i = 0; i < n; i++)
        {
            if (myRandNumbs[i] > max)
            {
              max = myRandNumbs[i];
            }
        }

    // ošetření případu, kdy je maximální hodnota 0
    if (max == 0)
    {
        Console.WriteLine();
        Console.WriteLine("Maximální hodnota je 0, převod do dvojkové soustavy není možný.");
    }
    else if (max < 0)
    {
        Console.WriteLine();
        Console.WriteLine("Maximální hodnota je záporné číslo, převod do dvojkové soustavy nebudeme řešit.");
    }
    else
    {
        int newMax = max; //pracovní proměnná - abychom nepřepsali hodnotu max
        
        //pole pro uložení jednotlivých zbytků (datový typ má max 32 bitů, tedy velikost 32 vždy postačí)
        int[] reminders = new int[32];

        //počétadlo, kolik bitů jsme získali
        int bitCount = 0;
        
        //převod do dvojkové soustavy
        while (newMax > 0)
        {
            reminders[bitCount] = newMax % 2; //uložení zbytku po dělení 2
            
            //celočíselné dělení 2
            newMax = newMax / 2;

            //zvýšení počítadla bitů
            bitCount++;
        }

     
        Console.WriteLine("");
        Console.WriteLine("===============================");
        Console.WriteLine($"Maximální hodnota v desítkové soustavě: {max}");
        Console.Write($"Binární zápis čísla je: ");
        for (int c = bitCount - 1; c >= 0; c--)
        {
            Console.Write(reminders[c]);
        }
        Console.WriteLine("");
        Console.WriteLine("===============================");
    }

    // Dotaz k uživateli na opakování
    Console.WriteLine();
    Console.Write("Pro opakování programu stiskněte klávesu A. Potvrďte klávesou Enter: ");
    again = Console.ReadLine() ?? "";
}