using System.Data.Common;
using System.Transactions;

string again = "a";

// Řídící cyklus programu
// ToLower() - převede vstup na malá písmena, aby bylo možné zadat "A" nebo "a"
// Jakýkoliv jiný vstup program ukončí
while (again.ToLower() == "a")
{  
    Console.Clear();

    //Úvodní obrazovka
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("**********************************************************");
    Console.WriteLine("***********************HLEDÁNÍ MIN************************");
    Console.WriteLine("*********************NICOL SCHÁNĚLOVÁ*********************");
    Console.WriteLine("**********************************************************");
    Console.ResetColor();

    Console.WriteLine();
    Console.WriteLine("Vítejte ve hře hledáni min!");
    Console.WriteLine("===============================");
    Console.WriteLine("1 - Snadná");
    Console.WriteLine("2 - Střední");
    Console.WriteLine("3 - Těžká");
    Console.WriteLine();
    Console.WriteLine("Zvolte obtížnost (1-3):");

    int difficulty;

    //Kontrola vstupu uživatele, zda není zadán neplatný vstup
    while (!int.TryParse(Console.ReadLine(), out difficulty) || difficulty < 1 || difficulty > 3)
    {   
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Neplatný vstup. Zadejte číslo 1, 2 nebo 3.");
        Console.ResetColor();
    }

    //Nastavení velikosti herního pole a počtu min
    int size = 0;
    int mines = 0;

    if (difficulty == 1)
    {
        size = 9;
        mines = 10;
    }
    else if (difficulty == 2)
    {
        size = 12;
        mines = 25;
    }
    else if (difficulty == 3)
    {
        size = 16;
        mines = 40;
    }

    Console.Clear(); // Vymazání obrazovky před zobrazením nastavení hry
    //Výpis nastavení hry
    Console.WriteLine();
    Console.WriteLine("================================");
    Console.WriteLine($"Velikost pole: {size}x{size}");
    Console.WriteLine($"Počet min: {mines}");
    Console.WriteLine("================================");
    Console.WriteLine();
    Console.WriteLine("Stiskněte libovolnou klávesu pro spuštění hry...");

    Console.ReadKey(); // Čekání na stisk klávesy
    Console.Clear(); // Vymazání obrazovky, aby se zobrazilo pouze herní pole
    
    //Tvorba herního pole
    int[,] pole = new int[size, size]; // Jelikož je tam čárka = dvourozměrné pole
    
    //Pole pro evidenci odkrytých políček
    bool[,] odkryto = new bool[size, size]; //Bool může obsahovat pouze hodnoty true a false, nové pole má automaticky všechno jako false  
    
    //Pole pro evicenci políček čekajících na zpracování
    bool[,] keZpracovani = new bool[size, size];

    //Pole pro evidenci vlaječek, kde mohou být miny
    bool[,] vlajka = new bool[size, size];


    //Počáteční pozice kurzoru na poli
    int kurzorRadek = 0;
    int kurzorSloupec = 0;

    //Kontrola, jestli hráč provedl první odkrytí
    bool prvniTah = true;

    //Počítadlo tahů hráče
    int pocetTahu = 0;

    //Genrátor náhodných čísel
    Random randomMine = new Random();
    
    //Počet min
    int placedMines = 0;

    //Náhodné rozmisťování
    while (placedMines < mines)
    {
        //Vylosování náhodného řádku a sloupce
        int radek = randomMine.Next(0, size);
        int sloupec = randomMine.Next(0, size);

        //Kontrola, že na políčku ještě není mina
        if (pole[radek, sloupec] == 0)
        {
            pole[radek, sloupec] = -1; // Umístění miny
            placedMines++;
        }
    }

    //Výpočet počtu okolních min
    for (int i = 0; i < size; i++)
    {
        for (int j = 0; j < size; j++)
        {
            if (pole[i, j] != -1)
            {
                int count = 0;

                //Procházení okolí políčka
                for (int radek = i - 1; radek <= i + 1; radek++)
                {
                    for (int sloupec = j - 1; sloupec <= j + 1; sloupec++)
                    {
                        //kontrola hranic herního pole
                        if (radek >= 0 && radek < size && sloupec >= 0 && sloupec < size)
                        {
                            //Kontrola, jestli je v okolí mina
                            if (pole[radek, sloupec] == -1)
                            {
                                count++;
                            }
                        }
                    }
                }

                //Uložení počtu min do políčka
                pole[i, j] = count;
            }
        }
    }


    //Pohyb kurzoru šipkami
    bool hraBezi = true;
    while (hraBezi)
    {   
        Console.Clear(); //Pročištění, aby se pole mohlo vykreslit aktualizované
        for (int i = 0; i < size; i++)
            {
            //Vnitřní cyklus - procházení sloupců
            for (int j = 0; j < size; j++)
            {   
                if (i == kurzorRadek && j == kurzorSloupec)
                {
                Console.BackgroundColor = ConsoleColor.DarkCyan; //Zvýrazňuje, kde se nachází kurzor

                if (odkryto[i, j] == true) //Když se na políčko najede kurzorem, tak aby se pořád zobrazoval jeho obsah, jestliže je odkryté
                {
                    if(pole[i, j] == -1)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("[X]");
                    }

                    else
                    {
                        Console.Write($"[{pole[i, j]}]");
                    }
                }

                else
                {
                    if(vlajka[i, j] == true)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("[F]");
                    }
                    else
                    {
                        Console.Write("[ ]");
                    }
                }
            }

                //Kontrola, jestli je políčko odkryté
                else if (odkryto[i, j] == true)
                    {  
                        if (pole[i, j] == -1)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write("[X]"); // Zobrazení miny
                            Console.ResetColor(); 
                        }

                        else
                        {
                            //Barevné zobrazení čísel podle počtu min
                            if(pole[i, j] == 1)
                            {Console.ForegroundColor = ConsoleColor.Blue;}

                            else if (pole[i, j] == 2)
                            {Console.ForegroundColor = ConsoleColor.Green;}

                            else if (pole[i, j] == 3)
                            {Console.ForegroundColor = ConsoleColor.Red;}

                            else if (pole[i, j] == 4)
                            {Console.ForegroundColor = ConsoleColor.DarkBlue;}

                            else if (pole[i, j] == 5)
                            {Console.ForegroundColor = ConsoleColor.DarkRed;}

                            else if (pole[i, j] == 6)
                            {Console.ForegroundColor = ConsoleColor.Cyan;}

                            else if (pole[i, j] == 7)
                            {Console.ForegroundColor = ConsoleColor.Magenta;}

                            else if (pole[i, j] == 8)
                            {Console.ForegroundColor = ConsoleColor.Gray;}

                            Console.Write($"[{pole[i, j]}]");
                            Console.ResetColor();
                        }
                    }

                    else
                    {
                        if (vlajka[i, j] == true)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.Write("[F]");
                            Console.ResetColor();
                        }

                        else
                        {
                            //Zakryté políčko
                            Console.Write("[■]");
                        }
                    }
                Console.ResetColor();
            }
            Console.WriteLine(); // Přechod na další řádek po dokončení jednoho řádku políček
        }
        
        //nápověda k ovládání hry
        Console.WriteLine();
        Console.WriteLine("=========== OVLÁDÁNÍ ===========");
        Console.WriteLine("Šipky - pohyb kurzoru");
        Console.WriteLine("Enter - odkrytí políčka");
        Console.WriteLine("F - umístění/odebrání vlaječky");
        Console.WriteLine("Esc - ukončení hry");
        Console.WriteLine("================================");
        Console.WriteLine($"Počet tahů: {pocetTahu}");

        ConsoleKeyInfo klavesa = Console.ReadKey(true); //Program tady vyčkává na to, co uživatel zmáčkne za klávesu

        //Zvýšení počtu tahů po stisknutí klávesy
        if (klavesa.Key == ConsoleKey.UpArrow || 
            klavesa.Key == ConsoleKey.DownArrow ||
            klavesa.Key == ConsoleKey.RightArrow ||
            klavesa.Key == ConsoleKey.LeftArrow ||
            klavesa.Key == ConsoleKey.F ||
            klavesa.Key == ConsoleKey.Enter
        )
        {
            pocetTahu++;
        }

        //Nastavení toho, co jednotlivé klávesy dělají
        if (klavesa.Key == ConsoleKey.UpArrow)
        {
            if (kurzorRadek > 0)
            {
                kurzorRadek--;
            }
        }

        else if (klavesa.Key == ConsoleKey.DownArrow)
        {
            if (kurzorRadek < size - 1)
            {
                kurzorRadek++;
            }
        }

        else if (klavesa.Key == ConsoleKey.RightArrow)
        {
            if (kurzorSloupec < size - 1)
            {
                kurzorSloupec++;
            }
        }

        else if (klavesa.Key == ConsoleKey.LeftArrow)
        {
            if (kurzorSloupec > 0)
            {
                kurzorSloupec--;
            }
        }

        else if (klavesa.Key == ConsoleKey.F)
        {
            //vlaječku můžeme dát pouze na zakryté políčko
            if (odkryto[kurzorRadek, kurzorSloupec] == false)
            {
                //Přepnutí stavu vlaječky
                if (vlajka[kurzorRadek, kurzorSloupec] == false)
                {
                    vlajka[kurzorRadek, kurzorSloupec] = true;
                }
                else
                {
                    vlajka[kurzorRadek, kurzorSloupec] = false;
                }
            }
        }

        else if (klavesa.Key == ConsoleKey.Escape)
        {
            hraBezi = false;
        }

        else if (klavesa.Key == ConsoleKey.Enter)
        {
            if (odkryto[kurzorRadek, kurzorSloupec] == false && vlajka[kurzorRadek, kurzorSloupec] == false)
            {   
       
        // Zajištění bezpečného prvního tahu
        if (prvniTah == true)
        {
            int presunMin = 0;

            // Procházení okolí vybraného políčka
            for (int radek = kurzorRadek - 1; radek <= kurzorRadek + 1; radek++)
            {
                for (int sloupec = kurzorSloupec - 1; sloupec <= kurzorSloupec + 1; sloupec++)
                {
                    if (radek >= 0 && radek < size && sloupec >= 0 && sloupec < size)
                    {
                        if (pole[radek, sloupec] == -1) //Jestliže je tam mina, odstraní se a čeká na přesunutí 
                        {
                            pole[radek, sloupec] = 0;
                            presunMin++;
                        }
                    }
                }
            }   

            // Přesunutí odstraněných min na jiná místa
            while (presunMin > 0)
            {
                int novyRadek = randomMine.Next(0, size);
                int novySloupec = randomMine.Next(0, size);

                if ((novyRadek < kurzorRadek - 1 || novyRadek > kurzorRadek + 1 ||
                    novySloupec < kurzorSloupec - 1 || novySloupec > kurzorSloupec + 1)
                    && pole[novyRadek, novySloupec] != -1) //Zajišťuje, aby se mina nechtěně nevrátila do původních míst
                {
                    pole[novyRadek, novySloupec] = -1;
                    presunMin--;
                }
            }

            // Vynulování všech bezpečných políček
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    if (pole[i, j] != -1)
                    {
                        pole[i, j] = 0;
                    }       
                }
            }

            // Opětovný výpočet počtu okolních min
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    if (pole[i, j] != -1)
                    {
                        int count = 0;

                        for (int radek = i - 1; radek <= i + 1; radek++)
                        {
                            for (int sloupec = j - 1; sloupec <= j + 1; sloupec++)
                            {
                                if (radek >= 0 && radek < size && sloupec >= 0 && sloupec < size)
                                {
                                    if (pole[radek, sloupec] == -1)
                                    {
                                        count++;
                                    }
                                }
                            }
                        }

                        pole[i, j] = count;
                    }
                }
            }

            // První tah byl dokončen
            prvniTah = false;
        }

            

        // Kontrola, jestli hráč šlápl na minu
        if (pole[kurzorRadek, kurzorSloupec] == -1)
        {
            // Odkrytí všech políček
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    odkryto[i, j] = true;
                }
            }

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("BOHUŽEL! ŠLÁPL JSI NA MINU!");
            Console.ResetColor();
            Console.WriteLine();

            // Zobrazení celého herního pole
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    if (pole[i, j] == -1)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("[X]");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.Write($"[{pole[i, j]}]");
                    }
                }
                Console.WriteLine();
            }

            hraBezi = false;
        }

        else
        {
            // Pokud je políčko prázdné (má hodnotu 0), přidáme ho ke zpracování
            if (pole[kurzorRadek, kurzorSloupec] == 0)
            {
                keZpracovani[kurzorRadek, kurzorSloupec] = true;
            }

            // Cyklus pro postupné zpracování políček
            while (true)
            {
                bool nasloSe = false;

                // Procházení celého herního pole
                for (int i = 0; i < size; i++)
                {
                    for (int j = 0; j < size; j++)
                    {
                        if (keZpracovani[i, j] == true)
                        {
                            nasloSe = true;
                            keZpracovani[i, j] = false;

                            // Procházení okolních políček
                            for (int radek = i - 1; radek <= i + 1; radek++)
                            {
                                for (int sloupec = j - 1; sloupec <= j + 1; sloupec++)
                                {
                                    if (radek >= 0 && radek < size && sloupec >= 0 && sloupec < size)
                                    {
                                        if (odkryto[radek, sloupec] == false && pole[radek, sloupec] != -1)
                                        {
                                            odkryto[radek, sloupec] = true;

                                            if (pole[radek, sloupec] == 0)
                                            {
                                                keZpracovani[radek, sloupec] = true;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                if (nasloSe == false)
                {
                    break;
                }
            }

            // Odkrytí vybraného políčka
            odkryto[kurzorRadek, kurzorSloupec] = true;
        }
    }
}

       //Kontrola výhry
       int odkrytaBezpPolicka = 0;

       //procházení celého herního pole
       for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                //Počítáme pouze odkrytá políčka, na kterých není mina
                if (odkryto[i, j] == true && pole[i, j] != -1)
                {
                    odkrytaBezpPolicka++;
                }
            }
        } 

        //Kontrola, jestli hráč odkryl všechna bezpečná políčka
        if(odkrytaBezpPolicka == size * size - mines && hraBezi == true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("GRATULUJI! VYHRÁL JSI!");
            Console.ResetColor();

            hraBezi = false;
        }
    }


    // Dotaz k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.Write("Pokud chcete hrát znovu, stisněte klávesu A. Následně potvďte klávesou Enter:");
    again = Console.ReadLine() ?? "";
}