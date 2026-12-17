int[,] ausruestung =
{
    {25, 50, 75, 100},
    {15, 30, 45, 60}
};

int zeile = 5;
int spalte = 3;

bool IstPositionGueltig(int[,] wert, int zeile, int spalte)
{
    int zeileGueltig = wert.GetLength(0);
    int spalteGueltig = wert.GetLength(1);
    if(zeile >= 0 && zeile < zeileGueltig && spalte >= 0 && spalte < spalteGueltig)
    {
        return true;
    }
    else
    {
        return false;
    }
}

int ErmittleGoldwert(int[,] gold, int zeile, int spalte)
{
    return gold[zeile, spalte];
}

bool positionGueltig = IstPositionGueltig(ausruestung, zeile, spalte);


if (positionGueltig == true)
{
    int goldMenge = ErmittleGoldwert(ausruestung, zeile, spalte);
    System.Console.WriteLine("Ausrüstungswert: " + goldMenge);
}
else
{
    System.Console.WriteLine("Ungültige lagerposition!");
}