using UnityEngine;
using UnityEngine.Events;

public class CharacterAnimationEvents : MonoBehaviour
{
    [Header("Animation Events")]
    public UnityEvent onHintAnimationFinished;
    public UnityEvent onOkayAnimationFinished;
    public UnityEvent onShowMessage; 
    
    public void OnHintAnimationFinished()
    {
        onHintAnimationFinished?.Invoke();
    }
    
    public void OnOkayAnimationFinished()
    {
        onOkayAnimationFinished?.Invoke();
    }

    public void ShowMessage()
    {
        onShowMessage?.Invoke();
    }
}