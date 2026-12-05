using UnityEngine;

[CreateAssetMenu(fileName = "InteractEffect", menuName = "Scriptable Objects/Island/InteractEffect")]
public abstract class InteractEffect : ScriptableObject
{
    public abstract bool Interact();
    
}
