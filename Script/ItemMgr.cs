using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms;

//Á¡¼ö °è»ê
public class ItemMgr : MonoBehaviour 
{
    public static ItemMgr Instance; //½Ì±ÛÅæ

    public int TargetItemNumber;
    private int currentItem;

    public int Get_CurrentItem {  get { return currentItem; } }
    public int Set_CurrentItem { get { return currentItem; } set { currentItem = value; } }
    public int Get_TatgetItemNumber { get { return TargetItemNumber; } }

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

    public void AddItem(int value)
    {

        currentItem += value;
        UI_Item.Instance.UpdateItem(currentItem, TargetItemNumber);
    }

    public void ResetItem()
    {

        currentItem = 0;
        UI_Item.Instance.UpdateItem(currentItem, TargetItemNumber);
    }


}


