using UnityEngine;
using ViewModel;

public abstract class ButtonActionV : MonoBehaviour
{
    public abstract void Perform();

    public virtual bool CanPerform() => true;
}