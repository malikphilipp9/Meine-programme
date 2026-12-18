int spielerXp = 20;
int benoetigteXp = 100;
int trainingsXp = 15;
int trainingsAnzahl = 0;

while(spielerXp < benoetigteXp)
{
    spielerXp += trainingsXp;
    trainingsAnzahl++;
    System.Console.WriteLine("Trainingsanzahl: " + trainingsAnzahl);
    System.Console.WriteLine("Aktuelle XP: " + spielerXp);

}

System.Console.WriteLine("Level-Up erreicht!");
System.Console.WriteLine("Gesamte Trainingsanzahl: " + trainingsAnzahl);
System.Console.WriteLine("Deine Aktuellen Spieler XP: " + spielerXp);
