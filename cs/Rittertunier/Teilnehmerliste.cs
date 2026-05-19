namespace Rittertunier;

public class Teilnehmerliste
{
    private Person? _head;
    public void AddTeilnehmer(Ritter ritter)
    {
        
        
        if (_head == null)
        {
            _head = ritter;
        }
        else
        {
            Person temp = _head;
            while (temp?.Next != null)
            {
                if (temp.getName() == ritter.getName())
                {
                    throw new NameSchonVorhandenException($"Name schon vorhanden: {ritter.getName()}");
                }
                temp = temp.Next;
            }
            if (temp.getName() == ritter.getName())
            {
                throw new NameSchonVorhandenException($"Name schon vorhanden: {ritter.getName()}");
            }
            temp?.Next = ritter;
        }
    }

    public string ListeAlleTeilnehmer()
    {
        string output = "";
            
        if (_head != null)
        {
            Person? temp = _head;
            while (temp != null)
            {
                output += temp.ToString();
                temp = temp.Next;
            }
        }
        return output;
    }

    public string AlleMitWaffenart(string waffenart)
    {
        string output = "";
            
        if (_head != null)
        {
            Person? temp = _head;
            while (temp != null)
            {
                if (temp is Ritter)
                {
                    if (((Ritter)temp).GetWaffenArt() == waffenart.ToUpper())
                    {
                        output += ((Ritter)temp).ToString();
                    }
                }
                temp = temp.Next;
            }
        }
        return output;
    }
}