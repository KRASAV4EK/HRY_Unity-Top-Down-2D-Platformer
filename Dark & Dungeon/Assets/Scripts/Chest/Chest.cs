using UnityEngine;
using UnityEngine.Events;

public class Chest : MonoBehaviour
{
    public bool nearObject;
    public KeyCode Interaction;
    public UnityEvent ActionTrigger;

    // If near the chest and keycode is inputed, then call function in event 
    void Update()
    {
        if (nearObject) {
            if(Input.GetKeyDown(Interaction)) {
                ActionTrigger.Invoke();
            }
        }
    }

    // Controls collission with player collider for interaction with chest
    void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.CompareTag("Player")) {
            nearObject = true;
        }
    }

    void OnTriggerExit2D(Collider2D collision) {
        if (collision.gameObject.CompareTag("Player")) {
            nearObject = false;
        }
    }
}
