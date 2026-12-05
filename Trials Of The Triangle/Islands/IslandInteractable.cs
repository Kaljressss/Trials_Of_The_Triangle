using NUnit.Framework;
using Unity.Multiplayer.Center.Common.Analytics;
using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]

public class IslandInteractable : MonoBehaviour
{
    [SerializeField] private bool destroyWhenInteract;
   // [SerializeField] private int InteractionID;
    [SerializeField] string interactionText;

    //public int getID()
    //{
    //    return InteractionID;
    //}

    [SerializeField] private List<InteractEffect> interactEffects = new List<InteractEffect>();

    public void Interact()
    {
        foreach (var effect in interactEffects)
        {
            if (!effect.Interact())
                return;
        }
        AttemptDestroy();
    }
    public string GetText()
    {
        return interactionText;
    }
    public void AttemptDestroy()
    {
        if (destroyWhenInteract)
        {
            Destroy(this.gameObject);
        }
    }
}
