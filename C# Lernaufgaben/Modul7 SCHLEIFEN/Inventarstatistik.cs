int[] inventarWert = {15, 80, 120, 35, 50};

int BerechneInventarWert(int[] wert)
{
    int gesamtWert = 0;
    for(int i = 0; i < wert.Length; i++)
    {
        gesamtWert += wert[i];
    }
    return gesamtWert;
}

int ZaehleWertvolleGegenstände(int[] wert, int mindestWert)
{
    int wertvolleGegenstände = 0;
    for(int i = 0; i < wert.Length; i++)
    {
        if(wert[i] >= mindestWert)
        {
            wertvolleGegenstände++;
        }
    }
    return wertvolleGegenstände;
}

void ZeigeInventarStatus(int gesamtWert)
{
    if(gesamtWert >= 250)
    {
        System.Console.WriteLine("Wertvolles Inventart!");
    }
    else
    {
        System.Console.WriteLine("Normales Inventart!");
    }
}

System.Console.WriteLine("Inventartwert: " + BerechneInventarWert(inventarWert));
System.Console.WriteLine("Wertvolle Gegenstände: " + ZaehleWertvolleGegenstände(inventarWert, 50));
ZeigeInventarStatus(BerechneInventarWert(inventarWert));