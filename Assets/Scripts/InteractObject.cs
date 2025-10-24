using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class InteractObject : MonoBehaviour
{
    public string interactionText = "Press E to Interact";
    public UnityEvent onInteract;

    public bool needItem = false;
    public GameObject key;

    private PlayerInteract interact;


    public string getInteractionText()
    { 
        return interactionText; 
    }

    public void Interact(GameObject player)
    {
        if (interact == null) { 
            interact = player.GetComponent<PlayerInteract>();
        }

        var inventory = player.GetComponent<Inventory>();

        if (needItem)
        {
            
            if (inventory.hasItem(key)) 
            {
                onInteract.Invoke();
            }
            else
            {
                if(interact != null && interact.interactionText != null)
                {
                    var textMesh = interact.interactionText.GetComponent<TextMeshProUGUI>();
                    if (textMesh != null)
                    {
                        textMesh.text = "You need a " + key.name;

                        interact.interactionText.SetActive(true);
                    }
                }
            }
        }
        else
        {
            onInteract.Invoke();
        }
    }
}
