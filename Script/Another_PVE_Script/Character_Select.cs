using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.UIElements;
using Unity.VisualScripting;

public class Character_Select:  Character
{
    //캐릭터 정보 저장
    private List<NAME> Deck = new List<NAME>();

    public List<NAME> Get_Deck { get { return Deck; } }

    public void Toggle_ON(NAME _Name)
    {
        if (Deck.Count < 4 && !Deck.Contains(_Name))
        {
            Deck.Add(_Name);
        }
    }

    public void Toggle_OFF(NAME _Name)
    {
        if (Deck.Contains(_Name))
            Deck.Remove(_Name);
    }

}
