using System.Diagnostics;

string again = "a";

// Řídící cyklus programu
while (again.ToLower() == "a")
{
    Console.Clear();

    // Hlavička programu
    Console.WriteLine("************************************");
    Console.WriteLine("******Generátor + řazení čísel******");
    Console.WriteLine("************************************");
    Console.WriteLine("*********Nicol Schánělová***********");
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
    Console.WriteLine("Vygenerovaná pseudonáhodná čísla:");
    for (int i = 0; i < myRandNumbs.Length; i++)
    {
        myRandNumbs[i] = myRandNumb.Next(LowerBound, UpperBound + 1);
        Console.Write($"{myRandNumbs[i]}; ");
    }

    // Řazení čísel v poli pomocí bublinkového řazení

    //proměnné pro analýzu tohoto algoritmju
    long numberCompare = 0; //počet porovnání dvou prvků
    long numberChange = 0; //počet změn

    //stopky pro změření reálného času běhu algoritmu
    // muší se použít System.Diagnostics
    Stopwatch  myStopwatch = new Stopwatch();
    myStopwatch.Start();

    Console.WriteLine();
    Console.WriteLine("Provádím řažení polee pomocí Bubble Sort algoritmu:");
    Console.WriteLine();

    // vnější cyklus: určuje počet průchodů polem (pro n prvků stačí  n-1 průchodů)
    for(int i = 0; i < n - 1; i++)
    {
        // vnitřní cyklus: porovnává sousední prvky a "největšé/nejmenší" probublává na konec
        //Neprocházíme již seřazené prvky (" - i")
        for(int j = 0; j < n - 1 - i; j ++)
        {   
            numberCompare++; //zvýšení počtu porovnání
            //pokud je levý prvek větší/menší než pravý, prohodíme je
            if(myRandNumbs[j] > myRandNumbs[j + 1])
            {
                //prohození hodnot pomocí pomocné proměné (tzv. trojújelníková výměna)
                int temp = myRandNumbs[j+1];
                myRandNumbs[j+1] = myRandNumbs[j];
                myRandNumbs[j] = temp;
                numberChange++; //zvýšení počtu změn
            }
        }
    }

    myStopwatch.Stop();
    
    //výpis seřazeného pole
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("===================================");
    Console.WriteLine("Seřazená čísla pomocí Bubble Sort:");
    for (int i = 0; i < myRandNumbs.Length; i++)
    {
        Console.Write($"{myRandNumbs[i]}; ");
    }
    Console.WriteLine();
    Console.WriteLine($"Počet porovnání: {numberCompare}");
    Console.WriteLine($"Počet změn: {numberChange}");
    Console.WriteLine($"Čas potřebný na seřazení: {myStopwatch}");
    Console.WriteLine("===================================");


    // Dotaz k uživateli na opakování
    Console.WriteLine();
    Console.Write("Pro opakování programu stisknete klávesu A. Potvrďte klávesou Enter: ");
    again = Console.ReadLine() ?? "";
}