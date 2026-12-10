using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창에서 7칸의 상태와 보상 글, 메시지, 수령 버튼 활성 여부, 닫기를 그리는 UI 클래스.
public class UI_AttendancePopup : MonoBehaviour
{
    private const string ClaimableMessage = "오늘 출석 보상을 받으세요.";
    private const string ClaimedMessage = "오늘 보상을 받았어요. 내일 또 오세요!";
    private const string NoRewardTableMessage = "보상 정보를 아직 받지 못했어요.";

    // 이번에 넣지 않는 수령 연출의 오브젝트 이름. 프리팹에 켜진 채로 있어 시작할 때 끈다.
    private static readonly string[] EffectNames = { "Confetti", "Sparkle", "FxGlow", "FxRays", "FxSparkle" };

    // Slot1부터 Slot7까지 순서대로 넣는다.
    [SerializeField] private Transform[] _slots;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _claimButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;

    private readonly ClaimAttendanceUseCase _claimUseCase = new ClaimAttendanceUseCase();

    private void Awake()
    {
        // 프리팹에 켜진 채로 있는 수령 연출 오브젝트를 모두 끈다.
        foreach (Transform child in GetComponentsInChildren<Transform>(true))
        {
            if (Array.IndexOf(EffectNames, child.name) >= 0)
            {
                child.gameObject.SetActive(false);
            }
        }
    }

    private void OnEnable()
    {
        // 창이 열릴 때마다 현재 값으로 다시 맞춘다. 매니저가 아직 없으면 Start에서 맞춘다.
        if (AttendanceManager.Instance != null)
        {
            Refresh();
        }
    }

    private void Start()
    {
        // 출석 변경 이벤트를 구독한다.
        AttendanceManager.Instance.OnAttendanceChanged += OnAttendanceChanged;

        // 수령 버튼과 닫기 버튼 클릭을 받을 함수를 연결한다.
        _claimButton.onClick.AddListener(OnClaimButtonClicked);
        _closeButton.onClick.AddListener(Close);

        // 현재 상태로 한 번 그린다.
        Refresh();
    }

    private void OnDestroy()
    {
        // 인스턴스가 이미 사라졌으면 해제할 것이 없다.
        if (AttendanceManager.Instance == null)
        {
            return;
        }

        // 출석 변경 이벤트 구독을 해제한다.
        AttendanceManager.Instance.OnAttendanceChanged -= OnAttendanceChanged;
    }

    public void Open()
    {
        // 창을 연다. 다시 그리기는 OnEnable이 맡는다.
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // 창을 닫는다.
        gameObject.SetActive(false);
    }

    private void OnClaimButtonClicked()
    {
        // 누름을 유스케이스로 넘기기만 한다. 결과는 변경 이벤트로 받아 다시 그린다.
        _claimUseCase.Execute();
    }

    private void OnAttendanceChanged(IReadOnlyAttendance attendance)
    {
        // 출석 상태가 바뀌면 현재 값으로 다시 그린다.
        Refresh();
    }

    private void Refresh()
    {
        // 한 번 그릴 때 필요한 값을 한꺼번에 읽는다.
        AttendanceManager manager = AttendanceManager.Instance;
        int checkedCount = manager.CheckedCount;
        int? claimableDay = manager.ClaimableDay;
        bool hasRewardTable = manager.HasRewardTable;
        bool canClaim = _claimUseCase.CanExecute();

        // 7칸을 차례로 그린다.
        for (int i = 0; i < _slots.Length; i++)
        {
            int day = i + 1;
            RefreshSlot(_slots[i], day, day <= checkedCount, claimableDay == day, hasRewardTable);
        }

        // 보상 표가 있는지와 받을 수 있는지에 따라 메시지와 수령 버튼을 맞춘다.
        _messageText.text = !hasRewardTable ? NoRewardTableMessage : canClaim ? ClaimableMessage : ClaimedMessage;
        _claimButton.interactable = canClaim;
    }

    private void RefreshSlot(Transform slot, int day, bool isChecked, bool isReady, bool hasRewardTable)
    {
        TextMeshProUGUI dayText = slot.Find("Day").GetComponent<TextMeshProUGUI>();
        Image coin = slot.Find("Coin").GetComponent<Image>();

        if (hasRewardTable)
        {
            // 보상 표의 보상을 읽는다.
            Currency reward = AttendanceManager.Instance.GetReward(day);

            // 일차와 보상 글을 Day에 한 번에 적는다. Day는 Amount와 이어진 글(Linked)이라 둘째 줄은 Amount 칸에 이어서 그려진다.
            dayText.text = $"{day}일차\n+{reward.ToFormattedString()} {GetUnitName(reward.Type)}";

            // 보상 종류에 맞는 재화 그림으로 바꾼다.
            Sprite icon = reward.Type == CurrencyType.Gold ? _goldIcon : _gemIcon;
            if (icon != null)
            {
                coin.sprite = icon;
            }
        }
        else
        {
            // 보상 표를 받기 전이면 일차만 적는다.
            dayText.text = $"{day}일차";
        }

        // 동전을 또렷하게 맞춘다. 프리팹의 Slot1 동전만 알파가 0.52로 저장돼 있어 칸마다 어긋난다.
        Color coinColor = coin.color;
        coinColor.a = 1f;
        coin.color = coinColor;

        // 오늘 받을 칸이면 Highlight와 받을 수 있는 배경을 켜고, 아니면 Highlight를 끈다.
        Transform highlight = slot.Find("Highlight");
        highlight.gameObject.SetActive(isReady);
        if (isReady)
        {
            // 1~6일차 칸의 배경은 ReadyBg이고, 가로로 넓은 7일차 칸의 배경은 ReadyGlow라서 이름이 다르다.
            Transform readyBg = highlight.Find("ReadyBg");
            if (readyBg == null)
            {
                readyBg = highlight.Find("ReadyGlow");
            }

            readyBg.gameObject.SetActive(true);
        }

        // 받은 칸이면 Check와 DoneCover를 켜고, 아니면 Check를 끈다.
        Transform check = slot.Find("Check");
        check.gameObject.SetActive(isChecked);
        if (isChecked)
        {
            check.Find("DoneCover").gameObject.SetActive(true);
        }
    }

    private static string GetUnitName(CurrencyType type)
    {
        // 재화 종류의 이름을 돌려준다.
        return type == CurrencyType.Gold ? "골드" : "젬";
    }
}
