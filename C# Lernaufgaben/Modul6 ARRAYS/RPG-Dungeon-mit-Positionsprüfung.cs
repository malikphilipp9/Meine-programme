int[,] dungeon =
{
    {0, 1, 2},
    {2, 0, 3},
    {1, 3, 0}
};

int zeile = 1;
int spalte = 2;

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

string ErmittleRaum(int[,] zahl, int zeile, int spalte)
{
    switch(zahl[zeile, spalte])
    {
        case 0:
        return "Leerer Raum";

        case 1:
        return "Skelett";

        case 2:
        return "Schatztruhe";

        case 3:
        return "Drache";

        default:
        return "ungültig";
    }
}

bool position = IstPositionGueltig(dungeon, zeile, spalte);

if(position == true)
{
    string welcherRaum = ErmittleRaum(dungeon, zeile, spalte);
    System.Console.WriteLine(welcherRaum);
}
else
{
    System.Console.WriteLine("ungültige Dungeon-Position!");
}
