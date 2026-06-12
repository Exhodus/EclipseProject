using UnityEngine;

public interface IInteract 
{
    public abstract bool Interact();
    public abstract void Place(RaycastHit hit);
}
