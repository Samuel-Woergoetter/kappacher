namespace ESportApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            People people = new People();
            // List<Teilnehmer> people = new List<Teilnehmer>();

            string? auswahl = "";
            
            Console.WriteLine("ESport Tunier!");
            
            Player player1 = new Player("James", 56, 8, "Top Gear");
            Player player2 = new Player("Richard",65, 5, "Top gear");
            Player player3 = new Player("Jeremy",48, 5, "Top Gear");
            Player player4 = new Player("Stig", 17, 5, "Production Crew");

            people.Add(player1);
            people.Add(player2);
            people.Add(player3);
            people.Add(player4);
            
            Moderatoren moderator1 = new Moderatoren("Wilman", 68, 15, "Production");
            Moderatoren moderator2 = new Moderatoren("Alex", 35, 8, "Filming");
            Moderatoren moderator3 = new Moderatoren("Nick", 44 , 12, "Personal");
            
            people.Add(moderator1);
            people.Add(moderator2);
            people.Add(moderator3);

            Coaches coach1 = new Coaches("Ben", 36, "Driving", "Top Gear");
            Coaches coach2 = new Coaches("Rick", 29, "Acting", "Top Gear");
            Coaches coach3 = new Coaches("Maya", 34, "Acting", "Top Gear");
            
            people.Add(coach1);
            people.Add(coach2);
            people.Add(coach3);
            
            people.DisplayAllPersons();
            
            Console.WriteLine("1. Nach Person Suchen");
            Console.WriteLine("2. Person Löschen");
            Console.WriteLine("3. Nach Team Filtern");
            auswahl = Console.ReadLine();

            switch (auswahl)
            {
                case "1":
                    Console.Write("Name der Person zum suchen eingeben: ");
                    string? persearch = Console.ReadLine();
                    persearch = persearch.ToLower();

                    people.SearchforName(persearch);
                    
                    break;
                
                case "2":
                    Console.Write("Name der Person zum entfernen eingeben: ");
                    string? persdelete = Console.ReadLine();
                    persdelete = persdelete.ToLower();
                    people.removePerson(persdelete);
                    break;
                
                case "3":
                    Console.Write("Teamname zum filtern eingeben: ");
                    string? filterbyteam = Console.ReadLine();
                    filterbyteam = filterbyteam.ToLower();
                    
                    people.FilterbyTeam(filterbyteam);
                    break;
                
                default:
                    Console.WriteLine("Ungültige Eingabe");
                    break;
            }
        }
    }
}

// teilnehmer Klasse erstellen für angaben die überall gebraucht werden: name, alter
