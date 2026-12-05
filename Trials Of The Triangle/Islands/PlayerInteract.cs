using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerInteract : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] LayerMask interactableLayer;
    [SerializeField] float range;
    void Start()
    {
        
    }

    public List<IslandInteractable> GetAllInteractablesInRange(float range, Vector2 center, LayerMask layer) { 
        List<IslandInteractable> interactables = new List<IslandInteractable>();
        Collider2D[] colliders = new Collider2D[50];
        //ContactFilter2D filter = new ContactFilter2D();
        //filter.layerMask = layer;
        int count = Physics2D.OverlapCircle(center, range,ContactFilter2D.noFilter, colliders);

        for (int i = 0; i < count; i++)
        {
            if (colliders[i].TryGetComponent<IslandInteractable>(out IslandInteractable component))
            {
                if (!interactables.Contains(component))
                {
                    interactables.Add(component);
                }
            }
        }
        return interactables;
    }

    // Update is called once per frame
    void Update()
    {
        if (InputSystem.actions["Interact"].WasPressedThisFrame())
        {
            List<IslandInteractable> interactablesInRange = GetAllInteractablesInRange(range, this.transform.position, interactableLayer);
            float distance = 0f;
            IslandInteractable targetInteractable = null;
            foreach (IslandInteractable interactable in interactablesInRange)
            {
                if (targetInteractable == null || distance > (interactable.transform.position - this.transform.position).magnitude)
                {
                    targetInteractable = interactable;
                    distance = (interactable.transform.position - this.transform.position).magnitude;
                }
            }
            if (targetInteractable != null)
                targetInteractable.Interact();
        }
    }
}
