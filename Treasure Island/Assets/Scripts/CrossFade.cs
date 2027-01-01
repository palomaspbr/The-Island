using System.Collections;
using UnityEngine;
using DG.Tweening;

/// <summary>Fades the screen to black (in) and back to the game (out).</summary>
public class CrossFade : SceneTransition
{
    private const float Seconds = 1f;

    public CanvasGroup crossFade;

    public override IEnumerator AnimateTransitionIn()
    {
        // The black image covers the whole screen: it may only catch clicks while it can be seen.
        crossFade.blocksRaycasts = true;
        yield return FadeTo(1f);
    }

    public override IEnumerator AnimateTransitionOut()
    {
        crossFade.alpha = 1f;
        yield return FadeTo(0f);
        crossFade.blocksRaycasts = false;
    }

    private YieldInstruction FadeTo(float alpha)
    {
        // Linked, so the animation stops when its scene is unloaded.
        return crossFade.DOFade(alpha, Seconds).SetLink(crossFade.gameObject).WaitForCompletion();
    }
}
