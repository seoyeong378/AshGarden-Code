using TMPro;
using UnityEngine;
using System.Collections;

// UI를 보여준다.
public class UI_Item:MonoBehaviour
{
    public static UI_Item Instance;
    public TMP_Text ItemText;
    

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else 
            Destroy(gameObject);
    }

    public void UpdateItem(int _targetItem, int _ItemNumber)
    {
   
        ItemText.text = $"{_targetItem} / {_ItemNumber}";
    }

   
}
