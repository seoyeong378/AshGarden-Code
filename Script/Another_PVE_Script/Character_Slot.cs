using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using Unity.VisualScripting;
using UnityEngine.Windows;

public class Character_Slot: Character
{
    [System.Serializable]
    public class CSlotPrefabEntry
    {
        public NAME key;
        public GameObject SlotPrefab;
    }
    public List<CSlotPrefabEntry> SlotPrefabList;
    Dictionary<NAME, GameObject> SlotPrefabDict = new Dictionary<NAME, GameObject>();

    [SerializeField] 
    Transform SlotParent;

    //보유한 캐릭터
    private static List<NAME> m_SlotList = new List<NAME>();
    //생성된 슬롯 저장
    private Dictionary<NAME,GameObject> m_SlotDict = new Dictionary<NAME, GameObject>();
    //슬롯 위치
    public Vector3 vSlotOffset;
    public Vector3 vSlotScale;
    private Vector3 SlotPos;

    private Character_Select m_Select;

    //판넬 이동
    public GameObject m_Panel;
    RectTransform PanelPos;
    public float moveAmount = 500f;
    Vector2 targetPos;
    bool isMoving = false;
    public float speed = 1000f;

    //토글
    [Header("Toggle")]
    public List<Toggle> active = new List<Toggle>();
    public int m_iMaxSelect = 3;


    void Awake()
    {
        foreach (var entry in SlotPrefabList)
        {
            if (!SlotPrefabDict.ContainsKey(entry.key))
                SlotPrefabDict.Add(entry.key, entry.SlotPrefab);
        }


    }
    private void Start()
    {
        m_Select = GetComponent<Character_Select>();
        PanelPos = m_Panel.GetComponent<RectTransform>();
        Character_Slot_Generate(NAME.PLAYER);
        Character_Slot_Generate(NAME.FLAME_CAT);
        Character_Slot_Generate(NAME.FANTA);
        Character_Slot_Generate(NAME.ANGEL);
        Character_Slot_Generate(NAME.LALA);
    }

    void Update()
    {
        if (isMoving)
        {
            PanelPos.anchoredPosition = Vector2.MoveTowards(
                PanelPos.anchoredPosition,
                targetPos,
                speed * Time.deltaTime
            );

            if (Vector2.Distance(PanelPos.anchoredPosition, targetPos) < 0.1f)
            {
                isMoving = false;
            }
        }
    }

    public void Character_Slot_Generate(NAME _Name)
    {
        if (m_SlotDict.ContainsKey(_Name))
            return;

        if (!SlotPrefabDict.TryGetValue(_Name, out GameObject prefab))
        {
            Debug.LogError("프리팹 못 찾음: " + _Name);
            return;
        }

        if (SlotParent == null)
        {
            Debug.LogError("SlotParent가 비어있음");
            return;
        }
        int index = m_SlotDict.Count;
        SlotPos = new Vector3(-245 + (index * (vSlotScale.x + vSlotOffset.x)), vSlotOffset.y, 0f);

        GameObject slotObj = Instantiate(prefab, SlotParent);

        RectTransform rt = slotObj.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchoredPosition = SlotPos;
            rt.localScale = Vector3.one;
        }

        m_SlotDict.Add(_Name, slotObj);
        Add_Slot(_Name);

        Toggle toggle = slotObj.GetComponentInChildren<Toggle>();
        if (toggle == null)
        {
            Debug.LogError("Toggle 없음: " + _Name);
            return;
        }

        NAME slotName = _Name;
        if (m_Select != null)
        {
            if (toggle.isOn)
            {
                if (active.Count < m_iMaxSelect)
                {
                    if (!active.Contains(toggle))
                        active.Add(toggle);

                    if (m_Select != null)
                        m_Select.Toggle_ON(slotName);
                }
                else
                {
                    toggle.isOn = false;
                }
            }
            
        }
        
        //변경감지
        toggle.onValueChanged.AddListener((isOn) =>
        {
            if (m_Select == null)
                return;

            if (isOn)
            {

                if (active.Contains(toggle))
                 return;
                

                if (active.Count >= m_iMaxSelect)
                {
                    toggle.isOn = false;
                    return;
                }

                active.Add(toggle);
                m_Select.Toggle_ON(slotName);
            }
            
            else
            {
                if (active.Contains(toggle))
                    active.Remove(toggle);

                m_Select.Toggle_OFF(slotName);
            }
        });
    }


    public void Add_Slot(NAME _Name)
    {
        if (!m_SlotList.Contains(_Name))
            m_SlotList.Add(_Name);
    }

    public void Next_Slot()
    {
        //판넬을 오른쪽으로 이동한다.

        targetPos = PanelPos.anchoredPosition + Vector2.left * moveAmount;
        isMoving = true;

    }

    public void Prav_Slot()
    {
        //판넬을 왼쪽으로 이동한다.

        targetPos = PanelPos.anchoredPosition + Vector2.right * moveAmount;
        isMoving = true;

    }
}
