using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum SkillState
{
    Locked,
    Available,
    Unlocked
}

public class SkillTreeUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Image skillIconImage;
    [SerializeField] private TextMeshProUGUI skillNameText;
    [SerializeField] private TextMeshProUGUI skillStatusAndReqText;
    [SerializeField] private TextMeshProUGUI skillDescriptionText;
    [SerializeField] private TextMeshProUGUI currencyText;

    [Header("Appearance")]
    [SerializeField] private Color unlockedColor = new(0.95f, 0.7f, 0.2f);
    [SerializeField] private Color availableColor = new(0.2f, 0.55f, 0.75f);
    [SerializeField] private Color lockedColor = new(0.14f, 0.15f, 0.18f);
    [SerializeField] private Color unlockedLineColor = new(0.95f, 0.7f, 0.2f);
    [SerializeField] private Color availableLineColor = new(0.45f, 0.75f, 0.95f, 0.9f);
    [SerializeField] private Color lockedLineColor = new(0.4f, 0.4f, 0.45f, 0.25f);

    [Header("Detail Text Colors")]
    [SerializeField] private Color unlockedTextColor = new(0.95f, 0.7f, 0.2f);
    [SerializeField] private Color availableTextColor = new(0.45f, 0.75f, 0.95f);
    [SerializeField] private Color lockedTextColor = new(0.53f, 0.53f, 0.53f);
    [SerializeField] private Color missingRequirementColor = new(0.88f, 0.35f, 0.35f);

    [Header("Controls")]
    [SerializeField] private bool startOpen;
    [SerializeField] private InputAction toggleAction = new(binding: "<Keyboard>/tab");

    private const string DefaultDetail = "Hover over a skill to see its description";

    private readonly HashSet<SkillData> unlocked = new();
    private readonly List<SkillNodeUI> nodes = new();
    private readonly List<SkillLineUI> lines = new();
    
    public static event System.Action<StatEffect> EffectApplied;

    // Permite que otros scripts (GameManager) emitan un efecto: un evento estático no se puede invocar desde fuera.
    public static void ApplyEffect(StatEffect e) => EffectApplied?.Invoke(e);

    private void Start()
    {
        if (panel == null)
        {
            Debug.LogWarning("SkillTreeUI: panel is not assigned", this);
            return;
        }

        foreach (var node in panel.GetComponentsInChildren<SkillNodeUI>(true))
        {
            if (node.Skill == null)
            {
                Debug.LogWarning($"SkillTreeUI: node '{node.name}' has no SkillData", node);
                continue;
            }
            nodes.Add(node);
            node.Init(this);

            var gm = GameManager.Instance;
            if (gm != null)
            {
                if (node.Skill.unlockedAtStart) gm.GrantSkill(node.Skill);
                if (gm.Owns(node.Skill)) unlocked.Add(node.Skill);   // solo estado visual, no emite efectos
            }
            else if (node.Skill.unlockedAtStart)
            {
                unlocked.Add(node.Skill);   // probando la escena del árbol sin GameManager
            }
        }

        foreach (var line in panel.GetComponentsInChildren<SkillLineUI>(true))
        {
            if (line.From != null && line.To != null) lines.Add(line);
            else Debug.LogWarning($"SkillTreeUI: line '{line.name}' is missing From or To", line);
        }

        UpdateCurrencyText(GameManager.Instance != null ? GameManager.Instance.Currency : 0);
        Refresh();
        ShowDetails(null);
        panel.SetActive(startOpen);
        ApplyPause();
    }

    private void OnEnable()
    {
        toggleAction.performed += OnTogglePerformed;
        toggleAction.Enable();
        if (GameManager.Instance != null) GameManager.Instance.CurrencyChanged += UpdateCurrencyText;
    }

    private void OnDisable()
    {
        toggleAction.performed -= OnTogglePerformed;
        toggleAction.Disable();
        if (GameManager.Instance != null) GameManager.Instance.CurrencyChanged -= UpdateCurrencyText;
    }

    private void UpdateCurrencyText(int value)
    {
        if (currencyText != null) currencyText.text = value.ToString();
    }

    private void ApplyPause()
    {
        Time.timeScale = panel.activeSelf ? 0f : 1f;
    }
    
    private void OnTogglePerformed(InputAction.CallbackContext _) => Toggle();

    public void Toggle()
    {
        if (panel == null) return;
        panel.SetActive(!panel.activeSelf);
        ApplyPause();
    }

    public SkillState GetState(SkillData skill)
    {
        if (unlocked.Contains(skill)) return SkillState.Unlocked;

        foreach (var prerequisite in skill.prerequisites)
        {
            if (prerequisite != null && !unlocked.Contains(prerequisite)) return SkillState.Locked;
        }
        return SkillState.Available;
    }

    public void TryUnlock(SkillData skill)
    {
        var gm = GameManager.Instance;
        if (GetState(skill) != SkillState.Available || gm == null || !gm.TrySpend(skill.cost))
        {
            ShowDetails(skill);   // aquí se puede poner un sonido de "no puedes"
            return;
        }

        unlocked.Add(skill);
        gm.GrantSkill(skill);
        SoundManager.Instance?.PlaySFX("click");
        Refresh();
        ShowDetails(skill);
    }

    public void ShowDetails(SkillData skill)
    {
        if (skill == null)
        {
            if (skillNameText != null) skillNameText.text = string.Empty;
            if (skillStatusAndReqText != null) skillStatusAndReqText.text = string.Empty;
            if (skillDescriptionText != null) skillDescriptionText.text = DefaultDetail;
            if (skillIconImage != null) skillIconImage.enabled = false;
            return;
        }

        if (skillNameText != null)
        {
            skillNameText.text = skill.displayName;
        }

        if (skillIconImage != null)
        {
            bool hasIcon = skill.icon != null;
            skillIconImage.sprite = skill.icon;
            skillIconImage.enabled = hasIcon;
        }

        if (skillStatusAndReqText != null)
        {
            string status = GetState(skill) switch
            {
                SkillState.Unlocked => Colored("Desbloqueada", unlockedTextColor),
                SkillState.Available => Colored("Disponible", availableTextColor),
                _ => Colored("Bloqueada", lockedTextColor)
            };

            bool canPay = GameManager.Instance != null && GameManager.Instance.Currency >= skill.cost;
            string cost = Colored($"Coste: {skill.cost}", canPay ? availableTextColor : missingRequirementColor);
            string line = GetState(skill) == SkillState.Unlocked ? status : $"{status}  -  {cost}";

            string reqText = RequirementsText(skill);
            skillStatusAndReqText.text = string.IsNullOrEmpty(reqText)
                ? line
                : $"{line}  -  {reqText}";
        }

        if (skillDescriptionText != null)
        {
            skillDescriptionText.text = skill.description;
        }
    }

    private string RequirementsText(SkillData skill)
    {
        var parts = new List<string>();
        foreach (var prerequisite in skill.prerequisites)
        {
            if (prerequisite == null) continue;
            Color color = unlocked.Contains(prerequisite) ? unlockedTextColor : missingRequirementColor;
            parts.Add(Colored(prerequisite.displayName, color));
        }
        return parts.Count == 0 ? "" : $"\n<size=80%>Requires: {string.Join(", ", parts)}</size>";
    }

    private static string Colored(string text, Color color) =>
        $"<color=#{ColorUtility.ToHtmlStringRGB(color)}>{text}</color>";

    private void Refresh()
    {
        foreach (var node in nodes)
        {
            SkillState state = GetState(node.Skill);
            node.SetState(state, StateColor(state, unlockedColor, availableColor, lockedColor));
        }

        foreach (var line in lines)
        {
            line.SetColor(StateColor(LineState(line), unlockedLineColor, availableLineColor, lockedLineColor));
        }
    }

    private SkillState LineState(SkillLineUI line)
    {
        if (!unlocked.Contains(line.From)) return SkillState.Locked;
        return unlocked.Contains(line.To) ? SkillState.Unlocked : SkillState.Available;
    }

    private static Color StateColor(SkillState state, Color unlockedC, Color availableC, Color lockedC) => state switch
    {
        SkillState.Unlocked => unlockedC,
        SkillState.Available => availableC,
        _ => lockedC
    };
    
    public void Close()
    {
        Time.timeScale = 1f;
        SceneManager.UnloadSceneAsync(gameObject.scene);
    }
    
    private void OnDestroy() => Time.timeScale = 1f;
}