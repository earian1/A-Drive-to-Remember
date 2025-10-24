using UnityEngine;
using TMPro;
public class PlayerInteract : MonoBehaviour
{
    public Camera PlayerCamera;
    public float InteractionDistance = 10f;
    public GameObject interactionText;
    private InteractObject currentInteractable;
    public

    void Update()
    {
        Ray r = PlayerCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit hit;


        if (Physics.Raycast(r, out hit, InteractionDistance))
        {
            InteractObject interactableObject = hit.collider.GetComponent<InteractObject>();
            if (interactableObject != null && interactableObject != currentInteractable)
            {
                Debug.Log("Hit: " + hit.collider.name);
                currentInteractable = interactableObject;
                interactionText.SetActive(true);

                TextMeshProUGUI textComponent = interactionText.GetComponent<TextMeshProUGUI>();

                if (textComponent != null)
                {
                    textComponent.text = currentInteractable.getInteractionText();
                }
                else
                {
                    ClearCurrent();
                }
            }
        }
        else
        {
            ClearCurrent();

        }

        if (Input.GetKeyDown(KeyCode.E) && currentInteractable != null)
        {
            currentInteractable.Interact(gameObject);
        }
    }
    void ClearCurrent()
    {
        currentInteractable = null;
        if (interactionText) interactionText.SetActive(false);
    }
}
