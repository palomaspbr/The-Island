using UnityEngine;

/// <summary>A wall of level 2: tells the tap code when Shu bumps into it.</summary>
public class ActivateTapCode : MonoBehaviour
{
    public int wall;
    public TapCodeGame tap;

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player")) tap.Bump(wall);
    }
}
