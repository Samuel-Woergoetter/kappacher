namespace LabordiagnostikNeu;

// A1:1234 A2:0,75 A3:45000 A12:65535
// B1:1,34
// H1:3,54 H12:4,01
    
public class Messwertobjekt
{
    // WellName (z. B. "A1")
    // WellIndex (0–95)
    // RowIndex (0–7)
    // ColumnIndex (0–11)
    // Value (float oder int)
    // Type (OD oder RFU)
    
    private string _wellName;
    private int _wellIndex;
    private int _rowIndex;
    private int _columnIndex;
    private double _value;
    private string _type;

    public Messwertobjekt(string part)
    {
        string[] parts =  part.Split(':');
        _wellName = parts[0];

        _wellIndex = WellName2Index(_wellName);
        
        string converted = parts[1];
        if (float.Parse(converted) > 0 && float.Parse(converted) < 5)
        {
            _type = "abs";
            _value = float.Parse(converted);
        }
        else if (float.Parse(converted) > 500 && float.Parse(converted) < 80000)
        {
            _type = "flu";
            _value = float.Parse(converted);
        }
        else
        {
            _type = null!;
        }
    }
    
    public override string ToString()
    {
        return $"{_wellName}:{_wellIndex}:{_rowIndex}:{_columnIndex}:{_value.ToString("F2")}:{_type}{Environment.NewLine}";
    }
    
    public new string GetType()
    {
        return _type;
    }
    
    int WellName2Index(string wellName)
    {
        int wellIndex = 0;
        int rowIndex = wellName[0] - 'A';
        int colIndex = int.Parse(wellName.Remove(0, 1)) - 1;
        
        _rowIndex = rowIndex * 12;
        _columnIndex = colIndex;
          
        return wellIndex = rowIndex * 12 + colIndex;
    }
    
    string WellIndex2Name(string wellIndex)
    {
        return wellIndex;
    }
}