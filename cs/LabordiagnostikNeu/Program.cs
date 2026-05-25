namespace LabordiagnostikNeu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
            
            Microplate platte  = new Microplate();
            platte.LoadFromFile("../../../microplatte.txt");
            
            platte.GetFiltered("abs");
            Console.WriteLine("\n");
            platte.GetFiltered("flu");
            Console.WriteLine("\n");
            platte.GetFiltered("all");
            // string _wellName = "H1";
            //
            // int rowIndex = _wellName[0] - 'A';
            // int colIndex = int.Parse(_wellName.Remove(0, 1)) - 1;
            //
            // int _rowIndex = rowIndex * 12;
            // int _columnIndex = colIndex;
            //
            // int _wellIndex = rowIndex * 12 + colIndex;
            //
            // Console.WriteLine(_rowIndex);
            // Console.WriteLine(_columnIndex);
            // Console.WriteLine(_wellIndex);
        }
    }
}