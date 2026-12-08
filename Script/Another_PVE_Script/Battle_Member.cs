using System.Collections.Generic;
using UnityEngine;
using static Character_Info;


public class Battle_Member: Character
{
    public static Battle_Member Instance;
    // 1.전투에 참여하는 인원이 누구인지 관리
    // 2.전투에 참여하는 인원의 메쉬를 띄운다.

    [Header("Pos")]
    public Transform FriendlyPos;
    public Transform FriendlyPos2;
    public Transform FriendlyPos3;
    public Transform EnemyPos;
    public Transform EnemyPos2;
    public Transform EnemyPos3;

    private bool m_bFriendly = false;
    private bool m_bFriendly2 = false;
    private bool m_bFriendly3 = false;

    //게임에 참여하는 캐릭터 목록
    List<NAME> BattleMemberList = new List<NAME>();
    Dictionary<NAME, GameObject> Memberdict= new Dictionary<NAME, GameObject>();
    Character_Info CharacterInfo;
    Character_Select CharacterSelect;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        CharacterSelect = System_CharacterSceneMgr.Instance.GetComponent<Character_Select>();
        CharacterInfo = System_CharacterSceneMgr.Instance.GetComponent<Character_Info>();
        Battle_Deck();
        Battle_Spawn();
    }

    private void Update()
    {
       
    }

    //게임 시작 시 select에서 덱 목록을 받아오는 함수
    public void Battle_Deck()
    {
        if (0 >= CharacterSelect.Get_Deck.Count || CharacterSelect.Get_Deck.Count >= 4)
            return;

        foreach (var entry in CharacterSelect.Get_Deck)
        {
            BattleMemberList.Add(entry);
        }
    }

    private void Battle_Spawn()
    {
        foreach (var member in BattleMemberList)
        {
            INFO Memberprefab = CharacterInfo.Character_Information(member);

            if (!m_bFriendly)
            {
                GameObject slotObj = Instantiate(Memberprefab.Prefab, FriendlyPos);

                if (!Memberdict.ContainsKey(member))
                    Memberdict.Add(Memberprefab.CharacterName, slotObj);
                m_bFriendly = true;
            }

            else if (!m_bFriendly2)
            {
                GameObject slotObj = Instantiate(Memberprefab.Prefab, FriendlyPos2);

                if (!Memberdict.ContainsKey(member))
                    Memberdict.Add(Memberprefab.CharacterName, slotObj);
                m_bFriendly2 = true;
            }

            else if (!m_bFriendly3)
            {
                GameObject slotObj = Instantiate(Memberprefab.Prefab, FriendlyPos3);

                if (!Memberdict.ContainsKey(member))
                    Memberdict.Add(Memberprefab.CharacterName, slotObj);
                m_bFriendly3 = true;
            }


        }
    }
}
