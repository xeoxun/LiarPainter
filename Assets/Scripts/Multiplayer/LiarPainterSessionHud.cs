using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>Displays the room name and join code in the existing GameTitleText.</summary>
public sealed class LiarPainterSessionHud : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    private string originalTitle;
    private Coroutine refreshRoutine;

    private void Awake()
    {
        if (titleText != null) originalTitle = titleText.text;
    }

    private void OnEnable() => refreshRoutine = StartCoroutine(RefreshUntilReady());

    private void OnDisable()
    {
        if (refreshRoutine != null) StopCoroutine(refreshRoutine);
        refreshRoutine = null;
        if (titleText != null) titleText.text = originalTitle;
    }

    private IEnumerator RefreshUntilReady()
    {
        while (isActiveAndEnabled)
        {
            LiarPainterSessionManager manager = LiarPainterSessionManager.Instance;
            string roomName = manager?.CurrentSession?.Name;
            string code = manager?.JoinCode;
            if (titleText != null)
            {
                string title = string.IsNullOrWhiteSpace(roomName) ? originalTitle : roomName;
                titleText.text = string.IsNullOrWhiteSpace(code) ? title : $"{title}  |  참가 코드 {code}";
            }

            yield return new WaitForSecondsRealtime(0.5f);
        }
    }
}
