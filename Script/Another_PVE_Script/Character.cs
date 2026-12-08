using System.Diagnostics;
using UnityEngine;

public class Character: MonoBehaviour
{
    public struct INFO 
    {
        public NAME CharacterName;
        public Sprite Sprite;
        public GameObject Prefab;
        public int iHP; //0~100
        public int iChance; // 0~ 10 기술 사용을 위해 필요함, 플레이하며 모을 수 있음.
        public int iCost; // 0~5 기술 사용 시 소모되는 찬스
        public int iSpeed; // 1~5 공방 순서
        public SKILL eSkill;

    }

    public enum NAME
    {
        PAPICO, //HP:70  COST:3  SPEED:3 
        SODA, //HP:100  COST:1  SPEED:1
        ANGEL, //HP:70  COST:0  SPEED:4 
        BUMPER, //HP:60  COST:0  SPEED:1
        HAWAIIAN_PIZZA, //HP:100  COST:1  SPEED:5
        DEATH_TOMATO, //HP:40  COST:1  SPEED:5
        LALA, //HP:40  COST:0  SPEED:1
        EMBLEM, //HP:80  COST:3  SPEED:2
        TORNADO, //HP:60  COST:0  SPEED:5
        FANTA, //HP:100  COST:2  SPEED:1
        CROW, //HP:100  COST:0  SPEED:3
        DOG, //HP:80  COST:3  SPEED:2
        FLAME_CAT, //HP:60  COST:1  SPEED:5
        PLAYER, //HP:100  COST:0  SPEED:5
        NAME_END
    }

    //스킬 사용 시 MP는 5점씩 감소
    public enum SKILL { SKILL0, SKILL1, SKILL2, SKILL3, SKILL4, SKILL5, SKILL6, SKILL7, SKILL8, SKILL9, SKILL10, SKILL_END }
    // SKILL0: <지략>으로 승리했을 때 4d5점의 추가 대미지 부여 <소유> ANGEL
    // SKILL1: <힘>으로 승리했을 때 10점의 추가 대미지 부여 <소유> BUMPER, PLAYER
    // SKILL2: <의지>로 승리했을 때 2d10점의 추가 대미지 부여 <소유> CROW, TORNADO

    // SKILL3: <지략>으로 승리했을 때 대미지 2배 부여 <소유> DEATH_TOMATO
    // SKILL4: <힘>으로 승리했을 때 상대의 다음 턴 대미지를 10점 감소 <소유> DOG, SODA
    // SKILL5: <의지>로 승리했을 때 자신의 체력을 5d10점 회복 <소유> EMBLEM

    // SKILL6: 무승부일 때 모든 적에게 10점의 대미지 부여 <소유> FANTA
    // SKILL7: 패배시 받은 대미지를 1d10점 감소 <소유> FLAME_CAT
    // SKILL8: 승리했을 때 상대는 다음 턴에 같은 속성을 연속 사용 불가 <소유> HAWAIIAN_PIZZA

    // SKILL9: <의지>를 사용했을 때 상대의 스킬 효과를 무효화 <소유> LALA
    // SKILL10: <의지>를 사용했을 때 모든 아군의 체력을 10점 회복 <소유> PAPICO
    // SKILL_END: 표시할 수 없습니다.

    public void SKILL_INFO(SKILL _Skill)
  {
        switch(_Skill)
        {
            case SKILL.SKILL0:
                break;

            case SKILL.SKILL1: 
                break;

            case SKILL.SKILL2:
                break;

            case SKILL.SKILL3:
                break;

            case SKILL.SKILL4:
                break;

            case SKILL.SKILL5:
                break;

            case SKILL.SKILL6:
                break;

            case SKILL.SKILL7:
                break;

            case SKILL.SKILL8:
                break;

            case SKILL.SKILL9:
                break;

            case SKILL.SKILL10:
                break;

            case SKILL.SKILL_END:
                break;
        }
  }







}
