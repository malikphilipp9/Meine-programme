int gegnerLeben = 120;
int normalerSchaden = 20;
int kritischerSchaden = 35;
int angriffe = 0;
int kritischeTreffer = 0;

while(gegnerLeben > 0)
{
    if(gegnerLeben <= 50)
    {
        gegnerLeben -= kritischerSchaden;
        kritischeTreffer++;
    }
    else
    {
        gegnerLeben -= normalerSchaden;
    }

    if(gegnerLeben < 0)
    {
        gegnerLeben = 0;
    }
    
    angriffe++;
    System.Console.WriteLine("Verbleibende Leben: " + gegnerLeben);
    System.Console.WriteLine("Angriffsanzahl: " + angriffe);
    System.Console.WriteLine("Kritischetreffer anzahl: " + kritischeTreffer);

}

System.Console.WriteLine("Gegner Besiegt!");
System.Console.WriteLine("Gesamte Angriffsanzahl: " + angriffe);
System.Console.WriteLine("Anzahl der kritischen Treffer: " + kritischeTreffer);
