using UnityEngine;
using UnityEngine.UI;

public class Battle_UIHealth : MonoBehaviour
{
    public Battle_CharacterHealth Target;
    public Image fillImage;

    void Update()
    {
        if (Target)
        {
            fillImage.fillAmount = (float)Target.CurrentHP / Target.MaxHP;
        }

    }
}