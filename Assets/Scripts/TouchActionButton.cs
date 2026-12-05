using UnityEngine;
using UnityEngine.EventSystems;

public class TouchActionButton : MonoBehaviour, IPointerDownHandler
{
    public enum ActionType { Jump, Attack, Taunt }
    public ActionType actionType;

    public void OnPointerDown(PointerEventData eventData)
    {
        switch (actionType)
        {
            case ActionType.Jump: GameInput.TriggerJump(); break;
            case ActionType.Attack: GameInput.TriggerAttack(); break;
            case ActionType.Taunt: GameInput.TriggerTaunt(); break;
        }
    }
}
