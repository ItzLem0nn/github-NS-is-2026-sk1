using System.Transactions;

string again = "a";

// Řídící cyklus programu
while (again.ToLower() == "a")
{
    Console.Clear();

    // Hlavička programu
    Console.WriteLine("***********************************");
    Console.WriteLine("*********Minimum a maximum*********");
    Console.WriteLine("***********************************");
    Console.WriteLine("**********Nicol Schánělová*********");
    Console.WriteLine("***********************************");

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
    Console.WriteLine("Vygenerovaná čísla:");
    for (int i = 0; i < myRandNumbs.Length; i++)
    {
        myRandNumbs[i] = myRandNumb.Next(LowerBound, UpperBound + 1);
        Console.Write($"{myRandNumbs[i]}; ");
    }

    int max = myRandNumbs[0]; //inicializace maxima prvním prvkem pole

    for (int i = 0; i < n; i++)
        {
            if (myRandNumbs[i] > max)
            {
              max = myRandNumbs[i];
            }
        }
Console.WriteLine();
Console.WriteLine("===============================");

// Výpis maximálních hodnot
Console.WriteLine($"Maximální hodnota: {max}");
Console.WriteLine("===============================");

// Ošetření případu, kdy je maximální hodnota 0
if (max == 0)
    {
        Console.WriteLine("Maximální hodnota je 0, nelze vygenerovat posloupnost.");
    }
else if (max < 0)
    {
        Console.WriteLine("Maximální hodnota je záporná, nelze vygenerovat posloupnost.");
    }
else
    {
    int tempMax = max;
    long[] posloupnost = new long[tempMax + 1]; //deklarace pole pro Fibonacciho posloupnost
    posloupnost[0] = 0;

    if (tempMax >= 1)
    {
        posloupnost[1] = 1;
    }

    for (int i = 2; i < tempMax + 1; i++)
    {
        posloupnost[i] = posloupnost[i - 1] + posloupnost[i - 2];
    }

    //výstup Fibonacciho posloupnosti
    Console.WriteLine();
    Console.WriteLine("Fibonacciho posloupnost:");

    for (int i = 0; i <= max; i++)
    {
        Console.Write($"{posloupnost[i]}; ");
    }
    }

 // Dotaz k uživateli na opakování
Console.WriteLine();
Console.WriteLine();
Console.Write("Pro opakování programu stisknete klávesu A. Potvrďte klávesou Enter: ");
again = Console.ReadLine() ?? "";
}