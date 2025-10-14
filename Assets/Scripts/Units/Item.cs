
using UnityEngine;
using UnityEngine.Events;

public class Item : MonoBehaviour, IPoolable
{
    public bool IsCollected {  get; private set; }
    public bool IsReserve {  get; private set; }

    public event UnityAction<IPoolable> DeactivationRequested;

    public void Reset()
    {
        IsCollected = false;
        IsReserve = false;
        DeactivationRequested?.Invoke(this);
    }

    public void SetCollected()
    {
        IsCollected = true;
    }

    public void SetReserve()
    {
        IsReserve = true;
    }
}
