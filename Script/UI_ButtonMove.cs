using UnityEngine;
using UnityEngine.EventSystems;
public class UI_ButtonMove:MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public Player_Move player;              
    public Player_Move.MOVE_SELECT dir;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (player) player.SetUiMove(dir, true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (player) player.SetUiMove(dir, false);
    }

    // 버튼 밖으로 드래그해서 나가도 멈추게
    public void OnPointerExit(PointerEventData eventData)
    {
        if (player) player.SetUiMove(dir, false);
    }
}
