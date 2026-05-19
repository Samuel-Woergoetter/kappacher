namespace Rittertunier
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Console.WriteLine("Hello World!");
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Black;
            
            Teilnehmerliste teilnehmer = new Teilnehmerliste();
            try
            {
                Ritter ritter1 = new Ritter("Kilihan", "0660 56778941", "Kiliana");
                ritter1.AddKnappe(new Knappe(5, "Lukas", "0660 56778941"));
                ritter1.AddWaffe(new Schwert("Eisenlanze"));
                teilnehmer.AddTeilnehmer(ritter1);
            }catch (NameSchonVorhandenException ex)
            {
                Console.WriteLine(ex.Message);
            }
            
            try
            {
                Ritter ritter1 = new Ritter("Kilihan", "0660 56778941", "Kiliana");
                ritter1.AddKnappe(new Knappe(5, "Lukas", "0660 56778941"));
                ritter1.AddWaffe(new Schwert("Eisenlanze"));
                teilnehmer.AddTeilnehmer(ritter1);
            }catch (NameSchonVorhandenException ex)
            {
                Console.WriteLine(ex.Message);
            }
            
            try
            {
                Ritter ritter2 = new Ritter("Max", "0660 56778941", "Maximus");
                ritter2.AddKnappe(new Knappe(3, "Moritz", "0660 "));
                ritter2.AddWaffe(new Lanze("Stahllanze")); 
                teilnehmer.AddTeilnehmer(ritter2);
            }catch (NameSchonVorhandenException ex)
            {
                Console.WriteLine(ex.Message);
            }
            
            try
            {
                Ritter ritter1 = new Ritter("Kilian", "0660 56778941", "Kiliana");
                ritter1.AddKnappe(new Knappe(5, "Lukas", "0660 56778941"));
                ritter1.AddWaffe(new Schwert("Eisenlanze"));
                teilnehmer.AddTeilnehmer(ritter1);
            }catch (NameSchonVorhandenException ex)
            {
                Console.WriteLine(ex.Message);
            }
            
            try
            {
                Ritter ritter3 = new Ritter("Kilian", "0660 67778941", "DuDa");
                ritter3.AddKnappe(new Knappe(5, "Franz", "0660 5245941"));
                ritter3.AddWaffe(new Keule("Kurzschwungkeule"));
                teilnehmer.AddTeilnehmer(ritter3);
            }
            catch (NameSchonVorhandenException ex)
            {
                Console.WriteLine(ex.Message);
            }
            
            Console.WriteLine(teilnehmer.ListeAlleTeilnehmer());
            Console.ResetColor();
            
            Console.WriteLine(teilnehmer.AlleMitWaffenart("K"));
            Console.WriteLine(teilnehmer.AlleMitWaffenart("L"));
            Console.WriteLine(teilnehmer.AlleMitWaffenart("S"));
        }
    }
}