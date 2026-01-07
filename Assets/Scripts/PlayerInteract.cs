using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    private Camera cam;
    [SerializeField]
    private float distance = 3f;
    [SerializeField]
    private LayerMask interactableLayer;
    private PlayerUI playerUI;
    private InputManager inputManager;
    void Start()
    {
        cam = GetComponent<PlayerLook>().cam;
        playerUI = GetComponent<PlayerUI>();
        inputManager = GetComponent<InputManager>();
    }

    // Update is called once per frame
    void Update()
    {
        playerUI.UpdateText(string.Empty);

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        Debug.DrawRay(ray.origin, ray.direction * distance, Color.red);
        RaycastHit hitInfo;
        if(Physics.Raycast(ray, out hitInfo, distance, interactableLayer))
        {
            if(hitInfo.collider.GetComponent<Interacrable>() != null)
            {
                Interacrable interacrable = hitInfo.collider.GetComponent<Interacrable>();
                playerUI.UpdateText(interacrable.promptMessage);
                if(inputManager.onFoot.Interact.triggered)
                {
                    interacrable.BaseInteract();
                }
            }
        }
    }
}
