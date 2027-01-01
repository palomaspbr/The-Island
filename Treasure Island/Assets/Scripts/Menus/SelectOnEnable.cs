using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Selects its button when the menu opens, so the arrows and Enter work without the mouse.</summary>
public class SelectOnEnable : MonoBehaviour
{
    private void OnEnable()
    {
        StartCoroutine(Select());
    }

    private IEnumerator Select()
    {
        // The EventSystem of a new scene may not be ready in this frame.
        yield return null;
        EventSystem.current.SetSelectedGameObject(gameObject);
    }
}
