using System.Linq;
using TMPro;
using UnityEngine;

public sealed class NicknamePopupController : MonoBehaviour
{
    public const string PlayerNameKey = "LiarPainter.PlayerName";
    public const int MaximumNicknameLength = 10;
    public static bool IsValidNickname(string value) => !string.IsNullOrEmpty(value) &&
        value.Length >= 2 && value.Length <= MaximumNicknameLength &&
        !value.Any(character => char.IsWhiteSpace(character) || char.IsControl(character));
    public static string CurrentNickname { get; private set; } = string.Empty;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetNickname() => CurrentNickname = string.Empty;

    [SerializeField] private GameObject popup;
    [SerializeField] private TMP_InputField nicknameInput;
    [SerializeField] private TMP_Text errorText;

    private void Awake()
    {
        if (nicknameInput != null)
        {
            nicknameInput.characterLimit = MaximumNicknameLength;
            nicknameInput.onValidateInput += ValidateNicknameCharacter;
            nicknameInput.onSubmit.AddListener(HandleSubmit);
        }

        if (string.IsNullOrWhiteSpace(CurrentNickname)) OpenNicknamePopup();
        else if (popup != null) popup.SetActive(false);
    }

    public void OpenNicknamePopup()
    {
        if (popup == null) return;
        if (errorText != null) errorText.text = string.Empty;
        popup.transform.SetAsLastSibling();
        popup.SetActive(true);
        if (nicknameInput != null)
        {
            nicknameInput.SetTextWithoutNotify(CurrentNickname);
            nicknameInput.ActivateInputField();
        }
    }

    private void OnDestroy()
    {
        if (nicknameInput != null)
        {
            nicknameInput.onSubmit.RemoveListener(HandleSubmit);
            nicknameInput.onValidateInput -= ValidateNicknameCharacter;
        }
    }

    private char ValidateNicknameCharacter(string text, int index, char character) =>
        char.IsWhiteSpace(character) || char.IsControl(character) ? '\0' : character;

    private void HandleSubmit(string _)
    {
        ConfirmNickname();
    }

    public void ConfirmNickname()
    {
        string nickname = nicknameInput != null ? nicknameInput.text : string.Empty;
        if (!IsValidNickname(nickname))
        {
            ShowError("닉네임은 공백 없이 2~10글자로 입력해 주세요.");
            return;
        }

        CurrentNickname = nickname;
        PlayerPrefs.SetString(PlayerNameKey, nickname);
        PlayerPrefs.Save();
        var playerObject = Unity.Netcode.NetworkManager.Singleton?.LocalClient?.PlayerObject;
        if (playerObject != null && playerObject.TryGetComponent(out LiarPainterNetworkPlayer player) && player.IsSpawned)
            player.UpdateLocalNickname(nickname);
        if (popup != null) popup.SetActive(false);
    }

    private void ShowError(string message)
    {
        if (errorText != null) errorText.text = message;
        nicknameInput?.ActivateInputField();
    }

}
