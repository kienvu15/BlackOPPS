using UnityEngine;
using UnityEngine.Video;

public abstract class Interacrable : MonoBehaviour
{
    public bool useEvents;

    [SerializeField] public string promptMessage;
    
    public virtual string OnLook()
    {
        return promptMessage;
    }

    public void BaseInteract()
    {
        if(useEvents)
            GetComponent<InteractionEvent>().OnInteract.Invoke();
        Interact();
    }

    protected virtual void Interact() { }
}
