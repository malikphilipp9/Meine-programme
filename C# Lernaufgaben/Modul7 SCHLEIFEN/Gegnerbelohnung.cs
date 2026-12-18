int[] goldBelohnungen = {15, 50, 25, 100, 40};
int gesamtGold = 0;
int starkeGegner = 0;

int indexGueltig = goldBelohnungen.Length;

for(int i = 0; i < goldBelohnungen.Length; i++)
{
    if(goldBelohnungen[i] >= 50)
    {
        starkeGegner++;
    }
    gesamtGold += goldBelohnungen[i];
}

System.Console.WriteLine("Gesamt Gold: " + gesamtGold);
System.Console.WriteLine("Besiegte starke Gegner: " + starkeGegner);