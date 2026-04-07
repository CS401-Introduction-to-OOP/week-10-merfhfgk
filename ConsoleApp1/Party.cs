using System.Collections;

namespace ConsoleApp1;

public class Party : IEnumerable<Character>
{
    private List<Character> _party;

    public Party()
    {
        _party = [];
    }

    public void AddMember(Character charac)
    {
        _party.Add(charac);
    }

    public IEnumerator<Character> GetEnumerator()
    {
        foreach (var charac in _party)
        {
            yield return charac;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public IEnumerable<Character> GetActiveCharacters()
    {
        foreach (var charac in _party)
        {
            if (charac.State == CharacterState.Active)
            {
                yield return charac;
            }
        }
    }

    public IEnumerable<Character> GetCharacterWishLowHp(int threshold)
    {
        foreach (var charac in _party)
        {
            if (charac.Health < threshold)
            {
                yield return charac;
            }
        }
    }
}