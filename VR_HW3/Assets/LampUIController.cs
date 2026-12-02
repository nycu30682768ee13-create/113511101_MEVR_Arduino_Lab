using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class LampUIController : MonoBehaviour
{
    public enum LampTarget
    {
        None = 0,
        Red = 1,
        Green = 2,
        Blue = 3
    }

    [Header("UI 元件")]
    public TMP_Text statusText;

    [Header("右手 Primary Button (例如 Quest 3S 的 A 鍵)")]
    [Tooltip("可綁定 XR Controller (RightHand)/primaryButton 或 Starter Assets 的 Primary Button Action")]
    public InputActionProperty rightPrimaryButton;

    // 公開屬性讓燈光控制腳本隨時讀取目前選中的目標
    public LampTarget CurrentTarget { get; private set; } = LampTarget.None;

    private bool wasPressedLastFrame = false;

    void OnEnable()
    {
        if (rightPrimaryButton.action != null)
        {
            rightPrimaryButton.action.Enable();
        }
    }

    void OnDisable()
    {
        if (rightPrimaryButton.action != null)
        {
            rightPrimaryButton.action.Disable();
        }
        wasPressedLastFrame = false;
    }

    void Start()
    {
        UpdateStatusUI();
    }

    void Update()
    {
        bool isPressed = false;

        if (rightPrimaryButton.action != null)
        {
            isPressed = rightPrimaryButton.action.IsPressed();
        }

        // 偵測剛按下的那一刻（Rising Edge），避免每幀重複切換
        if (isPressed && !wasPressedLastFrame)
        {
            NextCycleTarget();
        }

        wasPressedLastFrame = isPressed;
    }

    /// <summary>
    /// 綁定到 UI Next 按鈕的 OnClick() 事件，也可由右手 Primary Button 觸發
    /// 依序切換 None -> R -> G -> B -> None
    /// </summary>
    public void NextCycleTarget()
    {
        int nextIndex = (((int)CurrentTarget) + 1) % 4;
        CurrentTarget = (LampTarget)nextIndex;
        UpdateStatusUI();
    }

    private void UpdateStatusUI()
    {
        if (statusText == null) return;

        switch (CurrentTarget)
        {
            case LampTarget.None:
                statusText.text = "Current: None";
                statusText.color = Color.white;
                break;
            case LampTarget.Red:
                statusText.text = "Current: R";
                statusText.color = Color.red;
                break;
            case LampTarget.Green:
                statusText.text = "Current: G";
                statusText.color = Color.green;
                break;
            case LampTarget.Blue:
                statusText.text = "Current: B";
                statusText.color = new Color(0.3f, 0.6f, 1f);
                break;
        }
    }
}