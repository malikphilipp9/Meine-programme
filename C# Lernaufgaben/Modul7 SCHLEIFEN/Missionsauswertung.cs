string[] missionen = {"Training", "Goblinjagd", "Dungeon", "Drachenkampf"};
int[] mindestLevel = {1, 3, 5 , 10};
int[] goldBelohnungen = {20, 35, 80, 200};
int spielerLevel = 4;
int spielerGold = 100;

void ErmittleVerfuegbareMissonen(string[] namen, int[] level, int levelSpieler)
{
    for(int i = 0; i < namen.Length; i++)
    {
        if(levelSpieler >= level[i])
        {
            System.Console.WriteLine(namen[i] + ": Verfügbar");
        }
        else
        {
            System.Console.WriteLine(namen[i] + ": Gesperrt");
        }
    }
}

int BerechneGoldBelohnungen(int[] wert, int[] level, int levelSpieler)
{
    int gesamterGoldwert = 0;
    for(int i = 0; i < wert.Length; i++)
    {
        if(levelSpieler >= level[i])
        {
            gesamterGoldwert += wert[i];
        }
    }
    return gesamterGoldwert;
}

void ZaehleMissionen(string[] namen, int[] level, int levelSpieler)
{
    int verfuegbareMissionen = 0;
    int gesperrteMissionen = 0;
    for(int i = 0; i < namen.Length; i++)
    {
        if(levelSpieler >= level[i])
        {
            verfuegbareMissionen++;
        }
        else
        {
            gesperrteMissionen++;
        }
    }
    System.Console.WriteLine("Verfügbare Missionen: " + verfuegbareMissionen);
    System.Console.WriteLine("Gesperrte Missionen: " + gesperrteMissionen);
}

int missionGueltig = missionen.Length;
int mindestLevelGueltig = mindestLevel.Length;
int goldBelohnungenGueltig = goldBelohnungen.Length;
if(missionGueltig == mindestLevelGueltig && missionGueltig == goldBelohnungenGueltig)
{
    spielerGold += BerechneGoldBelohnungen(goldBelohnungen, mindestLevel, spielerLevel);
    ErmittleVerfuegbareMissonen(missionen, mindestLevel, spielerLevel);
    ZaehleMissionen(missionen, mindestLevel, spielerLevel);
    System.Console.WriteLine("Goldbelohnungen: " + BerechneGoldBelohnungen(goldBelohnungen, mindestLevel, spielerLevel));
    System.Console.WriteLine("SpielerGold: " + spielerGold);
}
else
{
    System.Console.WriteLine("Nicht alle Arrays sind gleich Groß!");
}