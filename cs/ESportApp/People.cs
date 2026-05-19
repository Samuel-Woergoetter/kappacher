namespace ESportApp;

public class People
{
    List<Teilnehmer> _peoplelist = new List<Teilnehmer>();
    
    public void Add(Teilnehmer person)
    {
        _peoplelist.Add(person);
    }

    public void DisplayAllPersons()
    {
        foreach (var peoples in _peoplelist)
        {
            Console.WriteLine(peoples);
        }
    }

    public void SearchforName(string persearch)
    {
        for (int i = 0; i < _peoplelist.Count; i++)
        {
            if (_peoplelist[i].GetName().ToLower() == persearch)
            {
                Console.WriteLine($"Gefundene Person: {_peoplelist[i]}");
            }
        }
    }

    public void removePerson(string persdelete)
    {
        for (int i = 0; i <= _peoplelist.Count; i++)
        {
            if (_peoplelist[i].GetName().ToLower() == persdelete)
            {
                Console.WriteLine($"Person: {_peoplelist[i]} wurde entfernt,");
                _peoplelist.RemoveAt(i);
                DisplayAllPersons();
                break;
            }
        }
    }

    public void FilterbyTeam(string filterbyteam)
    {
        for (int i = 0; i < _peoplelist.Count; i++)
        {
            if (_peoplelist[i] is Coaches coachteam && coachteam.GetTeamname().ToLower() == filterbyteam)
            {
                Console.WriteLine($"Coach: {_peoplelist[i]} gefunden");
            }
            else if (_peoplelist[i] is Player playerteam && playerteam.GetTeamname().ToLower() == filterbyteam)
            {
                Console.WriteLine($"Player: {_peoplelist[i]} gefunden");
            }
        }
    }
}