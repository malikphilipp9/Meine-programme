int[,] schätze =
{
    {10, 20, 30},
    {40, 50, 60},
    {70, 80, 90}
};

int zeile = 1;
int spalte = 2;

int ErmittleSchatz(int[,] werte, int zeile, int spalte)
{
    return werte[zeile, spalte];
}

void ZeigeSchatzStatus(int gold)
{
    if (gold >= 50)
    {
        System.Console.WriteLine("Wertvoller Schatz!");
    }
    else
    {
        System.Console.WriteLine("Gewöhnlicher Schatz!");
    }
}


int schatz = ErmittleSchatz(schätze, zeile, spalte);
System.Console.WriteLine("Gefundener Schatz: " + schatz);
ZeigeSchatzStatus(schatz);


int maxZeilenIndex = schätze.GetLength(0) - 1;