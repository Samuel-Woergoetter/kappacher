using System.Linq.Expressions;

namespace LabordiagnostikNeu;

// A1:1234 A2:0,75 A3:45000 A12:65535
// B1:1,34
// H1:3,54 H12:4,01

public class Microplate
{
    private List<Messwertobjekt> _dataList = new List<Messwertobjekt>();  
    public void LoadFromFile(string filePath)
    {
        string[] lines = File.ReadAllLines(filePath);
        SaveSeparatedFiles(lines);
    }

    private void SaveSeparatedFiles(string[] lines)
    {
        string absPath = "../../../AbsData.txt";
        string fluPath = "../../../FluData.txt";
        
        string absOutput = "";
        string fluOutput = "";
        
        foreach (var line in lines)
        {
            string[] parts = line.Split(' ');
            foreach (string part in parts)
            {
                Messwertobjekt wert = new Messwertobjekt(part);
                _dataList.Add(wert);
                if (wert.GetType() == "abs")
                {
                    // Console.WriteLine("abs");
                    absOutput += wert.ToString();
                }
                else if (wert.GetType() == "flu")
                {
                    // Console.WriteLine("flu");
                    fluOutput += wert.ToString();
                }
            }
        }
        File.WriteAllText(absPath, absOutput);
        File.WriteAllText(fluPath, fluOutput);
    }

    public void GetFiltered(string type)
    {
        List<string> absDaten = new List<string>();
        List<string> fluDaten = new List<string>();
        
        string[] absData = {};
        string[] fluData = {};
        
        int datencounter = 0;
        int werteCounter = 0;
        
        string header = "";
        int pad = 8;
        
        string[] alphabet = { "A", "B", "C", "D", "E", "F", "G", "H" };
        
        for (int horizontal = 0; horizontal <= 12; horizontal++)
        {
            header += horizontal.ToString().PadRight(pad);
        }
        Console.WriteLine(header);
        
        switch (type)
        {
            case "abs":
                absData = File.ReadAllLines("../../../AbsData.txt");
                foreach (var data in absData)
                {
                    string[] parts = data.Split(':');
                    absDaten.Add(parts[1]);// wellIndex
                    absDaten.Add(parts[4]);// Datenwert
                }
                
                for (int vertikal = 0; vertikal < 8; vertikal++)
                {
                    string horizontalOutput = alphabet[vertikal].PadRight(pad);
        
                    for (int horizontal = 1; horizontal <= 12; horizontal++)
                    {
                        if (datencounter < absDaten.Count)
                        {
                            if (werteCounter == int.Parse(absDaten[datencounter]))
                            {
                                horizontalOutput += absDaten[datencounter + 1].PadRight(pad);
                                datencounter += 2;
                            }
                            else
                            {
                                horizontalOutput += "-".PadRight(pad);
                            } 
                        }
                        else
                        {
                            horizontalOutput += "-".PadRight(pad);
                        }
                        werteCounter++;
                    }
                    Console.WriteLine(horizontalOutput);
                }
                break;
            case "flu":
                fluData = File.ReadAllLines("../../../FluData.txt");
                foreach (var data in fluData)
                {
                    string[] parts = data.Split(':');
                    fluDaten.Add(parts[1]);// wellIndex
                    fluDaten.Add(parts[4]);// Datenwert
                }
                
                for (int vertikal = 0; vertikal < 8; vertikal++)
                {
                    string horizontalOutput = alphabet[vertikal].PadRight(pad);
        
                    for (int horizontal = 1; horizontal <= 12; horizontal++)
                    {
                        if (datencounter < fluDaten.Count)
                        {
                            if (werteCounter == int.Parse(fluDaten[datencounter]))
                            {
                                horizontalOutput += fluDaten[datencounter + 1].PadRight(pad);
                                datencounter += 2;
                            }
                            else
                            {
                                horizontalOutput += "-".PadRight(pad);
                            } 
                        }
                        else
                        {
                            horizontalOutput += "-".PadRight(pad);
                        }
                        werteCounter++;
                    }
                    Console.WriteLine(horizontalOutput);
                }
                break;
            default:
                pad = 8;
                absData = File.ReadAllLines("../../../AbsData.txt");
                fluData = File.ReadAllLines("../../../FluData.txt");

                int absDatencounter = 0;
                int fluDatencounter = 0;
                
                foreach (var data in absData)
                {
                    string[] parts = data.Split(':');
                    absDaten.Add(parts[1]);// wellIndex
                    absDaten.Add(parts[4]);// Datenwert
                }
                
                foreach (var data in fluData)
                {
                    string[] parts = data.Split(':');
                    fluDaten.Add(parts[1]);// wellIndex
                    fluDaten.Add(parts[4]);// Datenwert
                }
                
                for (int vertikal = 0; vertikal < 8; vertikal++)
                {
                    string horizontalOutput = alphabet[vertikal].PadRight(pad);
        
                    for (int horizontal = 1; horizontal <= 12; horizontal++)
                    {
                        if (absDatencounter < absDaten.Count && werteCounter == int.Parse(absDaten[absDatencounter]))
                        {
                            horizontalOutput += absDaten[absDatencounter + 1].PadRight(pad);
                            absDatencounter += 2;
                        }
                        else if (fluDatencounter < fluDaten.Count && werteCounter == int.Parse(fluDaten[fluDatencounter]))
                        {
                            horizontalOutput += fluDaten[fluDatencounter + 1].PadRight(pad);
                            fluDatencounter += 2;
                        }
                        else
                        {
                            horizontalOutput += "-".PadRight(pad);
                        } 
                        werteCounter++;
                    }
                    Console.WriteLine(horizontalOutput);
                }
                break;
        }
    }
}