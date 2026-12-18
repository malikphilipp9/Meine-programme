int[] inventar = {25, 40, 15, 80, 10};
int index = 0;
int gesamtWert = 0;
int wertvolleGegenstaende = 0;

int gueltigerIndex = inventar.Length;

while(index < gueltigerIndex)
{
    if(inventar[index] >= 40)
    {
        wertvolleGegenstaende++;
    }
    System.Console.WriteLine(inventar[index]);
    gesamtWert += inventar[index];
    index++;
}

System.Console.WriteLine("Gesamtwert: " + gesamtWert);
System.Console.WriteLine("Wertvolle Gegenstände: " + wertvolleGegenstaende);
