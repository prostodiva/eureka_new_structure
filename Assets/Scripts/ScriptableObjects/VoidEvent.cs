using System;
using UnityEngine;

[CreateAssetMenu(fileName = "VoidEvent", menuName = "Events/VoidEvent")]
public class VoidEvent : ScriptableObject
{
    private event Action listeners;

    public void Raise()
    {
        listeners?.Invoke();
    }

    public void RegisterListener(Action listener)
    {
        listeners += listener;
    }

    public void UnregisterListener(Action listener)
    {
        listeners -= listener;
    }
}