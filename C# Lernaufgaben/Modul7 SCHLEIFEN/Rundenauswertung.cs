int startXP = 0;
int bonusRunden = 0;

for(int runde = 1; runde <= 10; runde++)
{
    if(runde % 2 == 0)
    {
        bonusRunden++;
        startXP += 25;
    }
    else
    {
        startXP += 10;
    }

    System.Console.WriteLine("Runde " + runde + ": " + startXP);
    
}

System.Console.WriteLine("Gesamte XP: " + startXP);
System.Console.WriteLine("Absolvierte Bonusrunden: " + bonusRunden);