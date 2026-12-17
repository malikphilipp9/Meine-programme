int[,] missionsBelohnungen =
{
    {10, 25, 50},
    {20, 50, 100},
    {40, 100, 200}
};

int[] rangBonus = {0, 25, 50, 100};
int mission = 2;
int schwierigkeit = 1;
int rang = 2;
int spielerGold = 100;

bool IstMissionGueltig(int[,] wert, int schwierigkeitsIndex, int missionsIndex)
{
    int missionGueltig = wert.GetLength(0);
    int schwierigkeitGueltig = wert.GetLength(1);
    if(schwierigkeitsIndex >= 0 && schwierigkeitsIndex < missionGueltig && missionsIndex >= 0 && missionsIndex < schwierigkeitGueltig)
    {
        return true;
    }
    else
    {
        return false;
    }
}

bool IstRangGueltig(int[] wert, int rangIndex)
{
    int rangGueltig = wert.Length;
    if(rangIndex >= 0 && rangIndex < rangGueltig)
    {
        return true;
    }
    else
    {
        return false;
    }
}

int ErmittleMissionsBelohnung(int[,] wert, int schwierigkeitIndex, int missionIndex)
{
    return wert[schwierigkeitIndex, missionIndex];
}

int ErmittleRangBonus(int[] wert, int rangIndex)
{
    return wert[rangIndex];
}

string ErmittleMissionsNamen(int missionsIndex)
{
    switch (missionsIndex)
    {
        case 0:
        return "Training";

        case 1:
        return "Dungeon";

        case 2:
        return "Bosskampf";
        
        default:
        return "Ungültige Auswahl!";
    }
}

bool missionGueltig = IstMissionGueltig(missionsBelohnungen, schwierigkeit, mission);
bool rangGueltig = IstRangGueltig(rangBonus, rang);

if ((missionGueltig) && (rangGueltig))
{
    string missionsName = ErmittleMissionsNamen(mission);
    int missionsGold = ErmittleMissionsBelohnung(missionsBelohnungen, schwierigkeit, mission);
    int rangBonusgold = ErmittleRangBonus(rangBonus, rang);
    int gesamtGoldBelohnung = missionsGold + rangBonusgold;
    int gesamtGold = gesamtGoldBelohnung + spielerGold;
    System.Console.WriteLine("Mission: " + missionsName);
    System.Console.WriteLine("Missionsbelohnung: " + missionsGold);
    System.Console.WriteLine("Rangbonus: " + rangBonusgold);
    System.Console.WriteLine("Gesamtbelohnung: " + gesamtGoldBelohnung);
    System.Console.WriteLine("Spielergold: " + gesamtGold);
    if(gesamtGoldBelohnung >= 150)
    {
        System.Console.WriteLine("Wertvolle Mission!");
    }
}
else
{
    System.Console.WriteLine("Ungültige Auswahl");
}