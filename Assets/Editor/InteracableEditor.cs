using UnityEditor;

[CustomEditor(typeof(Interacrable), true)]
public class InteracableEditor : Editor
{
    public override void OnInspectorGUI()
    {
        Interacrable interactable = (Interacrable)target;

        if (target.GetType() == typeof(EventOnlyInteracable))
        {
            interactable.promptMessage = EditorGUILayout.TextField("Prompt Message", interactable.promptMessage);
            EditorGUILayout.HelpBox("This Interactable uses only events. No custom interaction logic can be added.", MessageType.Info);

            if(interactable.GetComponent<InteractionEvent>() == null)
            {
                interactable.useEvents = true;
                interactable.gameObject.AddComponent<InteractionEvent>();
            }
        }
        else
        {

            if (interactable.useEvents)
            {
                if (interactable.GetComponent<InteractionEvent>() == null)
                {
                    interactable.gameObject.AddComponent<InteractionEvent>();
                }
            }
            else
            {
                if (interactable.GetComponent<InteractionEvent>() != null)
                {
                    DestroyImmediate(interactable.GetComponent<InteractionEvent>());
                }
            }
        }
    }
}
