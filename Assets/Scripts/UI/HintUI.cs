using UnityEngine;

public class HintUI : MonoBehaviour {

    [Header("UI References")]
    [SerializeField] GameObject okayButton;
    [SerializeField] GameObject message;
    [SerializeField] VoidEvent onHintAnimationEvent;
    [SerializeField] VoidEvent onOkayAnimationEvent;
    [SerializeField] VoidEvent onOkayAnimationCompletedEvent;
    
    void Start() {
        HideAll();
    }

    void OnEnable()
    {
        onOkayAnimationEvent.RegisterListener(HideAll);
        onOkayAnimationCompletedEvent.RegisterListener(HideAll);
    }

    void OnDisable() {
        onHintAnimationEvent.UnregisterListener(HideAll);
        onOkayAnimationEvent.UnregisterListener(HideAll);
        onOkayAnimationCompletedEvent.UnregisterListener(HideAll);
    }

    public void ShowOkayButton()  { if (okayButton != null) okayButton.SetActive(true);  }
    public void HideOkayButton()  { if (okayButton != null) okayButton.SetActive(false); }
    public void ShowMessage()     { if (message    != null) message.SetActive(true);     }
    public void HideMessage()     { if (message    != null) message.SetActive(false);    }
    public void HideAll()         { HideOkayButton(); HideMessage(); }

}