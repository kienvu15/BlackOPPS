using UnityEngine;

public class KeyPad : Interacrable
{

    [SerializeField] private GameObject door;
    private bool doorOpen;
    protected override void Interact()
    {
        doorOpen = !doorOpen;
        door.GetComponent<Animator>().SetBool("isOpen", doorOpen);
    }

}
