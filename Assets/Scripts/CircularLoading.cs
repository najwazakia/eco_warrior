
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CircularLoading : MonoBehaviour
{
    public Image loadingRing;
    public float duration = 2f;

    private Coroutine loadingCoroutine;

    public void StartLoading()
    {
        if (loadingCoroutine != null)
            StopCoroutine(loadingCoroutine);

        gameObject.SetActive(true);

        loadingRing.fillAmount = 0f;

        loadingCoroutine = StartCoroutine(LoadRoutine());
    }

    private IEnumerator LoadRoutine()
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            loadingRing.fillAmount =
                Mathf.Clamp01(elapsed / duration);

            yield return null;
        }

        loadingRing.fillAmount = 1f;

        yield return new WaitForSeconds(0.1f);

        gameObject.SetActive(false);
        loadingCoroutine = null;
    }

    public void CancelLoading()
    {
        if (loadingCoroutine != null)
        {
            StopCoroutine(loadingCoroutine);
            loadingCoroutine = null;
        }

        loadingRing.fillAmount = 0f;
        gameObject.SetActive(false);
    }
}
