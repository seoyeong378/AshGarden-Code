using UnityEngine;
using static Zombie_Spawn;

public class Character_Info:Character
{
    //입력된 캐릭터의 정보를 저장/보관한다.
    private INFO m_Info;

    [System.Serializable]
    public class CSprite
    {
        public Sprite m_Sprite;
    }
    public CSprite[] SpriteTable;

    [System.Serializable]
    public class CPrefab
    {
        public GameObject m_Prefab;
    }
    public CPrefab[] PrefabTable;


    public INFO Character_Information(NAME _Name)
    {
        switch(_Name)
        {
      

            case NAME.PAPICO:
                INFO_PAPICO();
                break;

            case NAME.SODA:
                INFO_SODA();
                break;

            case NAME.ANGEL:
                INFO_ANGEL();
                break;

            case NAME.HAWAIIAN_PIZZA:
                INFO_HAWAIIAN_PIZZA();
                break;

            case NAME.DEATH_TOMATO:
                INFO_DEATH_TOMATO();
                break;

            case NAME.LALA:
                INFO_LALA();
                break;

            case NAME.EMBLEM:
                INFO_EMBLEM();
                break;

            case NAME.TORNADO:
                INFO_TORNADO();
                break;

            case NAME.FANTA:
                INFO_FANTA();
                break;

            case NAME.CROW:
                INFO_CROW();
                break;

            case NAME.DOG:
                INFO_DOG();
                break;

            case NAME.FLAME_CAT:
                INFO_FLAME_CAT();
                break;

            case NAME.BUMPER:
                INFO_BUMPER();
                break;

            case NAME.PLAYER:
                INFO_PLAYER();
                break;

        }

        return m_Info;
    }

 
    private void INFO_PAPICO()
    {
        m_Info.CharacterName = NAME.PAPICO;
        m_Info.Sprite = SpriteTable[(int)NAME.PAPICO].m_Sprite;
        m_Info.Prefab = PrefabTable[(int)NAME.PAPICO].m_Prefab;
        m_Info.iHP = 70;
        m_Info.iChance = 0;
        m_Info.iCost = 3;
        m_Info.iSpeed = 3;
        m_Info.eSkill = SKILL.SKILL10;
    }

    private void INFO_SODA()
    {
        m_Info.CharacterName = NAME.SODA;
        m_Info.Sprite = SpriteTable[(int)NAME.SODA].m_Sprite;
        m_Info.Prefab = PrefabTable[(int)NAME.SODA].m_Prefab;
        m_Info.iHP = 100;
        m_Info.iChance = 0;
        m_Info.iCost = 1;
        m_Info.iSpeed = 1;
        m_Info.eSkill = SKILL.SKILL4;
    }
    private void INFO_ANGEL()
    {
        m_Info.CharacterName = NAME.ANGEL;
        m_Info.Sprite = SpriteTable[(int)NAME.ANGEL].m_Sprite;
        m_Info.Prefab = PrefabTable[(int)NAME.ANGEL].m_Prefab;
        m_Info.iHP = 70;
        m_Info.iChance = 0;
        m_Info.iCost = 0;
        m_Info.iSpeed = 4;
        m_Info.eSkill = SKILL.SKILL0;
    }

    private void INFO_BUMPER()
    {
        m_Info.CharacterName = NAME.BUMPER;
        m_Info.Sprite = SpriteTable[(int)NAME.EMBLEM].m_Sprite;
        m_Info.Prefab = PrefabTable[(int)NAME.EMBLEM].m_Prefab;
        m_Info.iHP = 60;
        m_Info.iChance = 0;
        m_Info.iCost = 0;
        m_Info.iSpeed = 1;
        m_Info.eSkill = SKILL.SKILL1;
    }

    private void INFO_HAWAIIAN_PIZZA()
    {
        m_Info.CharacterName = NAME.HAWAIIAN_PIZZA;
        m_Info.Sprite = SpriteTable[(int)NAME.HAWAIIAN_PIZZA].m_Sprite;
        m_Info.Prefab = PrefabTable[(int)NAME.HAWAIIAN_PIZZA].m_Prefab;
        m_Info.iHP = 100;
        m_Info.iChance = 0;
        m_Info.iCost = 1;
        m_Info.iSpeed = 5;
        m_Info.eSkill = SKILL.SKILL8;
    }

    private void INFO_DEATH_TOMATO()
    {
        m_Info.CharacterName = NAME.DEATH_TOMATO;
        m_Info.Sprite = SpriteTable[(int)NAME.DEATH_TOMATO].m_Sprite;
        m_Info.Prefab = PrefabTable[(int)NAME.DEATH_TOMATO].m_Prefab;
        m_Info.iHP = 40;
        m_Info.iChance = 0;
        m_Info.iCost = 1;
        m_Info.iSpeed = 5;
        m_Info.eSkill = SKILL.SKILL3;
    }

    private void INFO_LALA()
    {
        m_Info.CharacterName = NAME.LALA;
        m_Info.Sprite = SpriteTable[(int)NAME.LALA].m_Sprite;
        m_Info.Prefab = PrefabTable[(int)NAME.LALA].m_Prefab;
        m_Info.iHP = 40;
        m_Info.iChance = 0;
        m_Info.iCost = 0;
        m_Info.iSpeed = 1;
        m_Info.eSkill = SKILL.SKILL9;
    }
    private void INFO_EMBLEM()
    {
        m_Info.CharacterName = NAME.EMBLEM;
        m_Info.Sprite = SpriteTable[(int)NAME.EMBLEM].m_Sprite;
        m_Info.Prefab = PrefabTable[(int)NAME.EMBLEM].m_Prefab;
        m_Info.iHP = 80;
        m_Info.iChance = 0;
        m_Info.iCost = 3;
        m_Info.iSpeed = 2;
        m_Info.eSkill = SKILL.SKILL5;
    }


    private void INFO_TORNADO()
    {
        m_Info.CharacterName = NAME.TORNADO;
        m_Info.Sprite = SpriteTable[(int)NAME.TORNADO].m_Sprite;
        m_Info.Prefab = PrefabTable[(int)NAME.TORNADO].m_Prefab;
        m_Info.iHP = 60;
        m_Info.iChance = 0;
        m_Info.iCost = 0;
        m_Info.iSpeed = 5;
        m_Info.eSkill = SKILL.SKILL2;
    }

    private void INFO_FANTA()
    {
        m_Info.CharacterName = NAME.FANTA;
        m_Info.Sprite = SpriteTable[(int)NAME.FANTA].m_Sprite;
        m_Info.Prefab = PrefabTable[(int)NAME.FANTA].m_Prefab;
        m_Info.iHP = 100;
        m_Info.iChance = 0;
        m_Info.iCost = 2;
        m_Info.iSpeed = 1;
        m_Info.eSkill = SKILL.SKILL6;
    }

    private void INFO_CROW()
    {
        m_Info.CharacterName = NAME.CROW;
        m_Info.Sprite = SpriteTable[(int)NAME.CROW].m_Sprite;
        m_Info.Prefab = PrefabTable[(int)NAME.CROW].m_Prefab;
        m_Info.iHP = 100;
        m_Info.iChance = 0;
        m_Info.iCost = 0;
        m_Info.iSpeed = 3;
        m_Info.eSkill = SKILL.SKILL2;
    }

    private void INFO_DOG()
    {
        m_Info.CharacterName = NAME.DOG;
        m_Info.Sprite = SpriteTable[(int)NAME.DOG].m_Sprite;
        m_Info.Prefab = PrefabTable[(int)NAME.DOG].m_Prefab;
        m_Info.iHP = 80;
        m_Info.iChance = 0;
        m_Info.iCost = 3;
        m_Info.iSpeed = 2;
        m_Info.eSkill = SKILL.SKILL4;
    }

    private void INFO_FLAME_CAT()
    {
        m_Info.CharacterName = NAME.FLAME_CAT;
        m_Info.Sprite = SpriteTable[(int)NAME.FLAME_CAT].m_Sprite;
        m_Info.Prefab = PrefabTable[(int)NAME.FLAME_CAT].m_Prefab;
        m_Info.iHP = 60;
        m_Info.iChance = 0;
        m_Info.iCost = 1;
        m_Info.iSpeed = 5;
        m_Info.eSkill = SKILL.SKILL7;
    }

    private void INFO_PLAYER()
    {
        m_Info.CharacterName = NAME.PLAYER;
        m_Info.Sprite = SpriteTable[(int)NAME.PLAYER].m_Sprite;
        m_Info.Prefab = PrefabTable[(int)NAME.PLAYER].m_Prefab;
        m_Info.iHP = 100;
        m_Info.iChance = 0;
        m_Info.iCost = 0;
        m_Info.iSpeed = 5;
        m_Info.eSkill = SKILL.SKILL1;
    }
}
