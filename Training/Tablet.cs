using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GorillaLocomotion;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Training;

[DefaultExecutionOrder(31980)]
public sealed class Tablet : MonoBehaviour
{

    public const float Width = 0.52f;

    private const float elapsedTime = 0.003f;

    private const float elapsedTime2 = -0.03f;

    private const float elapsedTime3 = -0.065f;

    private const float elapsedTime4 = 0.08f;

    private const float elapsedTime5 = 0.12f;

    private const float elapsedTime6 = 0.45f;

    private const float elapsedTime7 = 0.075f;

    private const float elapsedTime8 = 0.11f;

    private const float elapsedTime9 = 0.14f;

    private const float elapsedTime10 = 0.62f;

    private const float elapsedTime11 = 0.3f;

    private const float elapsedTime12 = 0.5f;

    private readonly bool[] boolArray = new bool[2];

    private readonly bool[] boolArray2 = new bool[2];

    private readonly bool[] boolArray3 = new bool[2];

    private readonly bool[] boolArray4 = new bool[2];

    private readonly Vector3[] vector3Array = new Vector3[2];

    private Canvas canvas;

    private Canvas canvas2;

    private CanvasGroup canvasGroup;

    private CanvasGroup canvasGroup2;

    private float elapsedTime13;

    private float elapsedTime14 = -10f;

    private float elapsedTime15 = -10f;

    private float elapsedTime16;

    private float elapsedTime17 = -10f;

    private float elapsedTime18;

    private bool isEnabled2;

    private bool isEnabled3;

    private bool isEnabled4;

    private bool isEnabled5;

    private Material material;

    private Image panelImage;

    private Image panelImage2;

    private RectTransform panelTransform;

    private RectTransform panelTransform2;

    private RectTransform panelTransform3;

    private int selectedIndex;

    private int selectedIndex2 = -1;

    private int selectedIndex3 = -1;

    private Quaternion targetRotation = Quaternion.identity;

    private Transform targetTransform2;

    private Transform targetTransform4;

    private Trainer trainer;

    private Vector3 worldPosition;

    private Vector3 worldPosition2;

    public static bool IsOut { get; private set; }

    public Vector3? DemoFinger { get; set; }

    public Transform DemoViewer { get; set; }

    public float? HoldAt { get; set; }

    internal PracticeMenu CurrentPracticeMenu { get; private set; }

    public Transform Root { get; private set; }

    public Transform Drone { get; private set; }

    private Vector3 GetNew => new(0f, 0f - (540f * elapsedTime13 + 0.075f), 0.01f);

    private void Update()
    {
        if (!AreEqual(trainer, null))
        {
            if (!PracticeLobbyPolicy.GetFalse && IsOut)
            {
                Hide();
            }

            ToggleState();
        }
    }

    private void LateUpdate()
    {
        if (AreDifferent(trainer, null))
        {
            trainer.MenuPage = IsOut ? CurrentPracticeMenu.SelectedIndex : -1;
        }

        GorillaTagger val = GetInstance();
        if (!isEnabled2)
        {
            if (IsOut && !AreEqual(val, null))
            {
                MoveTowardsState(val);
                LerpState5(val);
                Transform capturedTargetTransform;
                if (AreDifferent(DemoViewer, null))
                {
                    capturedTargetTransform = DemoViewer;
                }
                else
                {
                    capturedTargetTransform = AreDifferent(val.mainCamera, null) ? GetTransform(val.mainCamera) : null;
                }

                if (AreDifferent(capturedTargetTransform, null))
                {
                    UpdateTabletState(GetPosition(capturedTargetTransform));
                }

                LerpState();
                CurrentPracticeMenu.ShowState(GetUnscaledDeltaTime(), selectedIndex3);
            }
        }
        else
        {
            Transform capturedTargetTransform2;
            if (AreDifferent(DemoViewer, null))
            {
                capturedTargetTransform2 = DemoViewer;
            }
            else
            {
                capturedTargetTransform2 = !AreDifferent(val, null) || !AreDifferent(val.mainCamera, null) ? null : GetTransform(val.mainCamera);
            }

            if (AreDifferent(capturedTargetTransform2, null))
            {
                UpdateTabletState(GetPosition(capturedTargetTransform2));
            }

            LerpState2();
        }
    }

    private void OnDisable()
    {
        IsOut      = false;
        isEnabled2 = false;
        if (AreDifferent(Root, null))
        {
            SetActive(GetGameObject(Root), false);
        }
    }

    private void OnDestroy()
    {
        IsOut = false;
        CurrentPracticeMenu?.UpdatePracticeMenuState6();
        if (AreDifferent(Root, null))
        {
            Destroy(GetGameObject(Root));
        }
    }

    public void Init(Trainer owner)
    {
        trainer       = owner;
        selectedIndex = 0;
        UpdateTabletState4();
        SetActive(GetGameObject(Root), false);
    }

    public void Toggle()
    {
        if (IsOut)
        {
            Hide();
        }
        else
        {
            Show();
        }
    }

    public void Show()
    {
        if (!PracticeLobbyPolicy.GetFalse)
        {
            PracticeTheme.AddComponent(PracticeTheme.Sfx.Nope);
            UpdateTabletState3(true, 0.6f, 0.15f);
        }
        else if (CheckTabletState())
        {
            SetActive(GetGameObject(Root), true);
            IsOut         = true;
            isEnabled2    = false;
            isEnabled3    = false;
            elapsedTime14 = GetUnscaledTime();
            LerpState();
            trainer.Targets.HideBanner();
            trainer.Tag.HideBanner();
            PracticeTheme.AddComponent(PracticeTheme.Sfx.Open);
            UpdateTabletState3(trainer.S.Button.Value <= 1, 0.3f, 0.05f);
        }
    }

    public void Hide()
    {
        if (IsOut && GetActiveSelf(GetGameObject(Root)))
        {
            isEnabled2    = true;
            elapsedTime15 = GetUnscaledTime();
        }
        else
        {
            SetActive(GetGameObject(Root), false);
        }

        IsOut          = false;
        selectedIndex3 = -1;
        selectedIndex2 = -1;
        for (int i = 0; i < 2; i++)
        {
            bool[] field  = boolArray2;
            int    num    = i;
            bool[] field2 = boolArray3;
            int    num2   = i;
            boolArray4[i] = false;
            field2[num2]  = false;
            field[num]    = false;
        }

        CurrentPracticeMenu.UpdatePracticeMenuState3(null);
        PracticeTheme.AddComponent(PracticeTheme.Sfx.Close);
        UpdateTabletState3(trainer.S.Button.Value <= 1, 0.3f, 0.05f);
    }

    public void Recenter() => CheckTabletState();

    private bool CheckTabletState()
    {
        GorillaTagger val = GetInstance();
        if (!AreEqual(val, null) && !AreEqual(val.mainCamera, null))
        {
            Transform capturedTargetTransform = GetTransform(val.mainCamera);
            float     num                     = !AreDifferent(GetInstance2(), null) || GetScale(GetInstance2()) <= 0.01f ? 1f : GetScale(GetInstance2());
            Vector3   val2                    = GetForward(capturedTargetTransform);
            val2.y = 0f;
            if (val2.sqrMagnitude < 0.01f)
            {
                val2 = GetUp(capturedTargetTransform) * (GetForward(capturedTargetTransform).y < 0f ? 1f : -1f);
            }

            val2.y = 0f;
            val2   = val2.sqrMagnitude > 0.0001f ? val2.normalized : Vector3.forward;
            Vector3 val3 = GetPosition(capturedTargetTransform) + val2 * (0.48f * num) - Vector3.up * (0.1f * num);
            SetLocalScale(Root, Vector3.one * num);
            Transform field = Root;
            Vector3   val4  = GetPosition(capturedTargetTransform) - val3;
            SetPositionAndRotation(field, val3, Quaternion.LookRotation(val4.normalized, Vector3.up));
            selectedIndex2 = -1;

            return true;
        }

        return false;
    }

    private void LerpState()
    {
        float num                 = GetUnscaledTime();
        float num2                = HoldAt ?? num - elapsedTime14;
        Color field               = PracticeTheme.themeColor;
        float capturedElapsedTime = Clamp01(num2, 0f, 0.22f);
        SetLocalScale(Drone, worldPosition * Mathf.Max(0.001f, ComputeTabletValue3(capturedElapsedTime, 2.2f)));
        SetLocalPosition(Drone, GetNew + Vector3.up * (0.006f * Mathf.Sin(num * 2.2f) - 0.06f * (1f - ComputeTabletValue(capturedElapsedTime))));
        float capturedElapsedTime2 = Clamp01(num2, 0.05f, 0.4f);
        LerpState3(capturedElapsedTime2, field);
        float num3 = Clamp01(num2, 0.1f, 0.3f);
        SetLocalScale(targetTransform4, new Vector3(Mathf.Lerp(0.25f, 1f, ComputeTabletValue(num3)), Mathf.Max(0.001f, ComputeTabletValue(num3)), 1f));
        float num4 = Clamp01(num2, 0.18f, 0.3f);
        float num5 = Clamp01(num2, 0.28f, 0.48f);
        SetLocalScale(targetTransform2, new Vector3(Mathf.Max(0.001f, ComputeTabletValue(num4)), Mathf.Lerp(0.012f, 1f, ComputeTabletValue3(num5, 1.1f)), 1f));
        float num6;
        if (num2 >= 0.55f)
        {
            num6 = 1f;
        }
        else
        {
            num6 = num5 <= 0f ? num4 : Mathf.Lerp(0.45f, 1f, num5) * (0.6f + 0.4f * Mathf.Abs(Mathf.Sin(num2 * 47f)));
        }

        CanvasGroup field2 = canvasGroup;
        float       capturedElapsedTime3;
        SetAlpha(canvasGroup2, capturedElapsedTime3 = num6);
        SetAlpha(field2,       capturedElapsedTime3);
        float num7 = num2 > 0.28f && num2 < 0.52f ? 0.004f * (Mathf.Sin(num2 * 173f) * Mathf.Sin(num2 * 61f)) : 0f;
        SetLocalPosition(targetTransform2, new Vector3(num7, -540f                   * elapsedTime13, 0f));
        LerpState4(Clamp01(num2, 0.32f, 0.62f), field);
        SetColor(material, new Color(field.r, field.g, field.b, (0.75f + 0.25f * Mathf.Sin(num * 3f)) * Mathf.Max(num3 * 0.8f, num6) * ComputeTabletValue(num3)));
        CurrentPracticeMenu.UpdatePracticeMenuState(num + 1.5f * (1f - ComputeTabletValue(capturedElapsedTime)));
        if (!isEnabled3 && num2 >= 0.48f)
        {
            isEnabled3 = true;
            UpdateTabletState3(trainer.S.Button.Value <= 1, 0.2f, 0.03f);
        }
    }

    private void LerpState2()
    {
        float       num                 = GetUnscaledTime();
        float       num2                = HoldAt ?? num - elapsedTime15;
        Color       field               = PracticeTheme.themeColor;
        float       num3                = Clamp01(num2, 0f,    0.13f);
        float       num4                = Clamp01(num2, 0.1f,  0.2f);
        float       num5                = Clamp01(num2, 0.08f, 0.2f);
        float       capturedElapsedTime = Clamp01(num2, 0.16f, 0.3f);
        CanvasGroup field2              = canvasGroup;
        float       capturedElapsedTime2;
        SetAlpha(canvasGroup2, capturedElapsedTime2 = 1f - num3 * 0.6f - num4 * 0.4f);
        SetAlpha(field2,       capturedElapsedTime2);
        SetLocalScale(targetTransform2, new Vector3(Mathf.Max(0.001f, 1f - ComputeTabletValue2(num4)), Mathf.Lerp(1f, 0.012f, ComputeTabletValue2(num3)), 1f));
        SetLocalPosition(targetTransform2, new Vector3(0f,                                             -540f * elapsedTime13,                             0f));
        SetLocalScale(targetTransform4, new Vector3(1f,                                                Mathf.Max(0.001f, 1f - ComputeTabletValue2(num5)), 1f));
        SetColor(material, new Color(field.r, field.g, field.b, 0.8f * (1f - num5)));
        SetLocalScale(Drone, worldPosition * Mathf.Max(0.001f, 1f - ComputeTabletValue2(capturedElapsedTime)));
        SetLocalPosition(Drone, GetNew + Vector3.down * (0.05f * ComputeTabletValue2(capturedElapsedTime)));
        LerpState3(Clamp01(num2, 0.12f, 0.3f), field, 0.5f);
        LerpState4(0f, field);
        CurrentPracticeMenu.UpdatePracticeMenuState(num);
        if (num2 >= 0.3f && !HoldAt.HasValue)
        {
            isEnabled2 = false;
            SetActive(GetGameObject(Root), false);
        }
    }

    private void LerpState3(float inputValue, Color inputColor, float inputValue2 = 1f)
    {
        bool flag = inputValue > 0f && inputValue < 1f;
        if (GetActiveSelf(GetGameObject(panelTransform2)) != flag)
        {
            SetActive(GetGameObject(panelTransform2), flag);
        }

        if (flag)
        {
            SetLocalScale(panelTransform2, Vector3.one * Mathf.Lerp(0.35f, 2.8f, ComputeTabletValue(inputValue)));
            SetColor2(panelImage, new Color(Mathf.Lerp(inputColor.r, 1f, 0.3f), Mathf.Lerp(inputColor.g, 1f, 0.3f), Mathf.Lerp(inputColor.b, 1f, 0.3f), (1f - inputValue) * (1f - inputValue) * 0.95f * inputValue2));
        }
    }

    private void LerpState4(float inputValue, Color inputColor)
    {
        bool flag = inputValue > 0f && inputValue < 1f;
        if (GetActiveSelf(GetGameObject(panelTransform3)) != flag)
        {
            SetActive(GetGameObject(panelTransform3), flag);
        }

        if (flag)
        {
            float y = GetSizeDelta(panelTransform3).y;
            SetAnchoredPosition(panelTransform3, new Vector2(0f, Mathf.Lerp(-540f + y * 0.5f, 540f - y * 0.5f, ComputeTabletValue(inputValue))));
            SetColor2(panelImage2, new Color(Mathf.Lerp(inputColor.r,                         1f,              0.5f), Mathf.Lerp(inputColor.g, 1f, 0.5f), Mathf.Lerp(inputColor.b, 1f, 0.5f), 0.55f * Mathf.Sin(inputValue * MathF.PI)));
        }
    }

    private static float Clamp01(float inputValue, float inputValue2, float inputValue3) => Mathf.Clamp01((inputValue - inputValue2) / Mathf.Max(0.0001f, inputValue3 - inputValue2));

    private static float ComputeTabletValue(float inputValue) => 1f - (1f - inputValue) * (1f - inputValue) * (1f - inputValue);

    private static float ComputeTabletValue2(float inputValue) => inputValue * inputValue * inputValue;

    private static float ComputeTabletValue3(float inputValue, float inputValue2)
    {
        float num = inputValue - 1f;

        return 1f + (inputValue2 + 1f) * num * num * num + inputValue2 * num * num;
    }

    private void UpdateTabletState(Vector3 inputPosition)
    {
        bool flag = GetInverseTransformPoint(Root, inputPosition).z >= 0f;
        if (GetEnabled(canvas) != flag)
        {
            SetEnabled(canvas, flag);
        }

        if (GetEnabled(canvas2) == flag)
        {
            SetEnabled(canvas2, !flag);
        }

        Vector3 val = GetPosition(Drone) - inputPosition;
        if (val.sqrMagnitude > 0.0001f)
        {
            SetRotation(Drone, Quaternion.LookRotation(val, GetUp(Root)));
        }
    }

    private void ToggleState()
    {
        ControllerInputPoller instance = ControllerInputPoller.instance;
        bool                  field;
        if ((field = AreDifferent(instance, null) && GetLeftControllerPrimaryButton(instance, trainer.S.Button.Value)) && !isEnabled4)
        {
            float num = GetUnscaledTime();
            if (!trainer.S.DoublePress.Value)
            {
                Toggle();
            }
            else if (num - elapsedTime17 <= 0.45f)
            {
                elapsedTime17 = -10f;
                Toggle();
            }
            else
            {
                elapsedTime17 = num;
            }
        }

        isEnabled4 = field;
    }

    private static bool GetLeftControllerPrimaryButton(ControllerInputPoller inputControllerInputPoller, int inputIndex) =>
            inputIndex switch
            {
                    0     => inputControllerInputPoller.leftControllerPrimaryButton,
                    1     => inputControllerInputPoller.leftControllerSecondaryButton,
                    2     => inputControllerInputPoller.rightControllerPrimaryButton,
                    var _ => inputControllerInputPoller.rightControllerSecondaryButton,
            };

    private void MoveTowardsState(GorillaTagger inputGorillaTagger)
    {
        ControllerInputPoller instance = ControllerInputPoller.instance;
        float                 num      = 0.14f * GetLossyScale(Root).x;
        elapsedTime18 = 0f;
        for (int i = 0; i < 2; i++)
        {
            bool      flag                    = AreDifferent(instance, null) && (i == 0 ? instance.leftGrab : instance.rightGrab);
            Transform capturedTargetTransform = i == 0 ? inputGorillaTagger.leftHandTransform : inputGorillaTagger.rightHandTransform;
            int       num2;
            if (AreDifferent(capturedTargetTransform, null))
            {
                Vector3 val = GetPosition(capturedTargetTransform) - GetPosition(Drone);
                num2 = val.sqrMagnitude <= num * num ? 1 : 0;
            }
            else
            {
                num2 = 0;
            }

            bool flag2 = (byte)num2 != 0;
            if (num2 != 0 && selectedIndex2 < 0)
            {
                elapsedTime18 = Mathf.Max(elapsedTime18, 0.6f);
            }

            if ((flag && !boolArray[i] && selectedIndex2 < 0) & flag2)
            {
                selectedIndex2 = i;
                worldPosition2 = Quaternion.Inverse(GetRotation(capturedTargetTransform)) * (GetPosition(Root) - GetPosition(capturedTargetTransform));
                targetRotation = Quaternion.Inverse(GetRotation(capturedTargetTransform)) * GetRotation(Root);
                UpdateTabletState3(i == 0, 0.3f, 0.05f);
            }

            if (!flag && selectedIndex2 == i)
            {
                selectedIndex2 = -1;
            }

            boolArray[i] = flag;
        }

        if (selectedIndex2 >= 0)
        {
            elapsedTime18 = 1f;
        }

        CurrentPracticeMenu.floatArray[0] = Mathf.MoveTowards(CurrentPracticeMenu.floatArray[0], elapsedTime18, GetUnscaledDeltaTime() * 6f);
        if (selectedIndex2 >= 0)
        {
            Transform capturedTargetTransform2 = selectedIndex2 == 0 ? inputGorillaTagger.leftHandTransform : inputGorillaTagger.rightHandTransform;
            if (AreDifferent(capturedTargetTransform2, null))
            {
                SetPositionAndRotation(Root, GetPosition(capturedTargetTransform2) + GetRotation(capturedTargetTransform2) * worldPosition2, GetRotation(capturedTargetTransform2) * targetRotation);
            }
        }
    }

    private void LerpState5(GorillaTagger inputGorillaTagger)
    {
        int     num               = -1;
        bool    capturedIsEnabled = false;
        float   num2              = float.PositiveInfinity;
        Vector3 value             = Vector3.zero;
        Vector3 val               = GetTransformVector(panelTransform, Vector3.forward);
        float   magnitude         = val.magnitude;
        bool    flag              = GetUnscaledTime() - elapsedTime14 > 0.5f;
        VRRig   offlineVRRig      = inputGorillaTagger.offlineVRRig;
        for (int i = 0; i < 2; i++)
        {
            VRMapIndex val2;
            if (AreEqual(offlineVRRig, null))
            {
                val2 = null;
            }
            else
            {
                val2 = i == 0 ? offlineVRRig.leftIndex : offlineVRRig.rightIndex;
            }

            bool flag2 = i == 1 && DemoFinger.HasValue;
            if (i == 1 && flag2 != isEnabled5)
            {
                isEnabled5 = flag2;
                bool[] field  = boolArray4;
                int    num3   = i;
                bool[] field2 = boolArray3;
                int    num4   = i;
                boolArray2[i] = false;
                field2[num4]  = false;
                field[num3]   = false;
            }

            if ((flag2 || val2 != null && !AreEqual(val2.fingerBone2, null) && !AreEqual(val2.fingerBone3, null)) && i != selectedIndex2 && !(magnitude < 1E-06f) && flag)
            {
                Vector3 capturedWorldPosition = flag2 ? DemoFinger.Value : GetPosition(val2.fingerBone3) + (GetPosition(val2.fingerBone3) - GetPosition(val2.fingerBone2)) * 0.8f;
                Vector3 val3                  = GetInverseTransformPoint(panelTransform, capturedWorldPosition);
                float   num5                  = val3.z * magnitude;
                Vector3 val4                  = val3;
                bool    flag3;
                if (flag3 = boolArray4[i] && vector3Array[i].z * magnitude < 0.003f && num5 >= 0.003f)
                {
                    float num6 = 0.003f / magnitude;
                    val4 = Vector3.Lerp(vector3Array[i], val3, (num6 - vector3Array[i].z) / (val3.z - vector3Array[i].z));
                }

                vector3Array[i] = val3;
                boolArray4[i]   = true;
                bool    num7                   = num5 >= -0.065f && num5 <= 0.08f;
                Vector3 capturedWorldPosition2 = GetTransformPoint(panelTransform, new Vector3(val4.x, val4.y, 0f));
                int     num8                   = num7 | flag3 ? CurrentPracticeMenu.ComputePracticeMenuValue(capturedWorldPosition2) : -1;
                if (num5 < -0.03f)
                {
                    boolArray3[i] = false;
                    boolArray2[i] = true;
                }

                bool flag4 = false;
                if (boolArray2[i] && !boolArray3[i] && num8 >= 0 && num5 >= 0.003f)
                {
                    boolArray3[i] = true;
                    boolArray2[i] = false;
                    flag4         = true;
                }

                if (num8 >= 0)
                {
                    if (Mathf.Abs(num5) < num2)
                    {
                        num2              = Mathf.Abs(num5);
                        num               = num8;
                        capturedIsEnabled = i == 0;
                        value             = GetTransformPoint(panelTransform, new Vector3(val4.x, val4.y, -0.012f / magnitude));
                    }

                    if (flag4 && CurrentPracticeMenu.items2[num8].callback != null)
                    {
                        PracticeTheme.AddComponent(PracticeTheme.Sfx.Click);
                        UpdateTabletState3(i == 0, 0.5f, 0.04f);
                        CurrentPracticeMenu.UpdatePracticeMenuState2(num8);
                    }
                }
            }
            else
            {
                bool[] field3 = boolArray4;
                int    num9   = i;
                bool[] field4 = boolArray3;
                int    num10  = i;
                boolArray2[i] = false;
                field4[num10] = false;
                field3[num9]  = false;
            }
        }

        UpdateTabletState2(num, capturedIsEnabled);
        CurrentPracticeMenu.UpdatePracticeMenuState3(num >= 0 ? value : null);
    }

    private void UpdateTabletState2(int inputIndex, bool inputEnabled)
    {
        if (inputIndex == selectedIndex3)
        {
            elapsedTime16 = 0f;

            return;
        }

        if (inputIndex < 0 && selectedIndex3 >= 0)
        {
            elapsedTime16 += GetDeltaTime();
            if (elapsedTime16 < 0.12f)
            {
                return;
            }
        }

        elapsedTime16  = 0f;
        selectedIndex3 = inputIndex;
        if (selectedIndex3 >= 0)
        {
            PracticeTheme.AddComponent(PracticeTheme.Sfx.Hover);
            UpdateTabletState3(inputEnabled, 0.12f, 0.015f);
        }
    }

    private static void UpdateTabletState3(bool inputEnabled, float inputValue, float inputValue2)
    {
        try
        {
            if (AreDifferent(GetInstance(), null))
            {
                StartVibration(GetInstance(), inputEnabled, inputValue, inputValue2);
            }
        }
        catch (Exception) { }
    }

    private void UpdateTabletState4()
    {
        Root = GetTransform2(CreateGameObject("Training hologram"));
        SetLayer(GetGameObject(Root), selectedIndex);
        SetParent(Root, GetTransform3(this), false);
        elapsedTime13    = 0.00027083332f;
        targetTransform2 = GetTransform2(CreateGameObject("Panel"));
        SetParent(targetTransform2, Root, false);
        SetLocalPosition(targetTransform2, new Vector3(0f, -540f * elapsedTime13, 0f));
        panelTransform = GetComponentResult(targetTransform2, "Front", new Vector3(0f, 540f * elapsedTime13, 0f), GetLookRotation(Vector3.forward), new Vector2(1920f, 1080f), 11, out canvas, out canvasGroup);
        RectTransform capturedPanelTransform = GetComponentResult(targetTransform2, "Back", new Vector3(0f, 540f * elapsedTime13, -0.004f), GetLookRotation(Vector3.back), new Vector2(1920f, 1080f), 9, out canvas2, out canvasGroup2);
        float         num                    = 0.000275f;
        RectTransform val                    = GetComponentResult(Root, "Drone", GetNew, Quaternion.identity, new Vector2(400f, 400f), 12, out Canvas _, out CanvasGroup _);
        SetLocalScale(val, Vector3.one * num);
        Drone               = val;
        worldPosition       = GetLocalScale(val);
        CurrentPracticeMenu = new PracticeMenu(trainer, panelTransform, capturedPanelTransform, val, selectedIndex, Hide, Recenter);
        AddComponentState();
        panelTransform2 = AddComponentResult(val,            "Burst",      220f,  220f, PracticeUiResources.sprite5,  out panelImage);
        panelTransform3 = AddComponentResult(panelTransform, "Boot sweep", 1920f, 190f, PracticeUiResources.sprite12, out panelImage2);
    }

    private RectTransform AddComponentResult(RectTransform inputRectTransform, string inputText, float inputValue, float inputValue2, Sprite inputSprite, out Image inputImage)
    {
        GameObject val = CreateGameObject2(inputText, new Type[1] { GetTypeFromHandle(typeof(RectTransform).TypeHandle), });
        SetLayer(val, selectedIndex);
        SetParent(GetTransform(val), inputRectTransform, false);
        RectTransform val2 = (RectTransform)GetTransform(val);
        Vector2       val3 = new(0.5f, 0.5f);
        SetPivot(val2, val3);
        Vector2 capturedVector2;
        SetAnchorMax(val2, capturedVector2 = val3);
        SetAnchorMin(val2, capturedVector2);
        SetSizeDelta(val2, new Vector2(inputValue, inputValue2));
        inputImage = val.AddComponent<Image>();
        SetSprite(inputImage, inputSprite);
        SetRaycastTarget(inputImage, false);
        SetActive(val, false);

        return val2;
    }

    private void AddComponentState()
    {
        TabletData capturedTabletData = default;
        capturedTabletData.worldPosition = GetNew;
        capturedTabletData.elapsedTime   = -540f * elapsedTime13 - capturedTabletData.worldPosition.y;
        float num = 960f * elapsedTime13;
        capturedTabletData.items  = new List<Vector3>();
        capturedTabletData.items2 = new List<Color32>();
        capturedTabletData.items3 = new List<int>();
        Add((0f - num) * 0.62f, (0f - num) * 0.18f, ref capturedTabletData);
        Add(num        * 0.18f, num        * 0.62f, ref capturedTabletData);
        Mesh val = CreateMesh();
        SetName(val, "Training beams");
        Mesh val2 = val;
        SetVertices(val2, capturedTabletData.items);
        SetColors(val2, capturedTabletData.items2);
        SetTriangles(val2, capturedTabletData.items3, 0);
        SetRecalculateBounds(val2);
        GameObject val3 = CreateGameObject("Beams");
        SetLayer(val3, selectedIndex);
        SetParent(GetTransform(val3), Root, false);
        SetLocalPosition(GetTransform(val3), capturedTabletData.worldPosition);
        targetTransform4 = GetTransform(val3);
        SetSharedMesh(val3.AddComponent<MeshFilter>(), val2);
        MeshRenderer capturedMeshRenderer = val3.AddComponent<MeshRenderer>();
        material = PracticeUiResources.Add2(PracticeTheme.themeColor);
        SetSharedMaterial(capturedMeshRenderer, material);
        SetSortingOrder(capturedMeshRenderer, 5);
        SetShadowCastingMode(capturedMeshRenderer, 0);
    }

    private static Quaternion GetLookRotation(Vector3 inputPosition) => Quaternion.LookRotation(-inputPosition, Vector3.up);

    private RectTransform GetComponentResult(Transform inputTransform, string inputText, Vector3 inputPosition, Quaternion inputRotation, Vector2 inputPosition2, int inputIndex, out Canvas inputCanvas, out CanvasGroup inputCanvasGroup)
    {
        GameObject val = CreateGameObject2(inputText, new Type[4]
        {
                GetTypeFromHandle(typeof(RectTransform).TypeHandle),
                GetTypeFromHandle(typeof(Canvas).TypeHandle),
                GetTypeFromHandle(typeof(CanvasScaler).TypeHandle),
                GetTypeFromHandle(typeof(CanvasGroup).TypeHandle),
        });

        SetLayer(val, selectedIndex);
        SetParent(GetTransform(val), inputTransform, false);
        inputCanvas = val.GetComponent<Canvas>();
        SetRenderMode(inputCanvas, (RenderMode)2);
        SetSortingOrder2(inputCanvas, inputIndex);
        inputCanvasGroup = val.GetComponent<CanvasGroup>();
        SetDynamicPixelsPerUnit(val.GetComponent<CanvasScaler>(), 4f);
        RectTransform val2 = (RectTransform)GetTransform(val);
        SetPivot(val2, new Vector2(0.5f, 0.5f));
        SetSizeDelta(val2, inputPosition2);
        SetLocalPosition(val2, inputPosition);
        SetLocalRotation(val2, inputRotation);
        SetLocalScale(val2, Vector3.one * elapsedTime13);

        return val2;
    }

    private static void Add(float inputValue, float inputValue2, ref TabletData inputTabletData)
    {
        int count = inputTabletData.items.Count;
        inputTabletData.items.Add(new Vector3(-0.004f,     0f,                                   0f));
        inputTabletData.items.Add(new Vector3(0.004f,      0f,                                   0f));
        inputTabletData.items.Add(new Vector3(inputValue2, inputTabletData.elapsedTime + 0.004f, 0.005f - inputTabletData.worldPosition.z));
        inputTabletData.items.Add(new Vector3(inputValue,  inputTabletData.elapsedTime + 0.004f, 0.005f - inputTabletData.worldPosition.z));
        inputTabletData.items2.Add(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 90));
        inputTabletData.items2.Add(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 90));
        inputTabletData.items2.Add(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 8));
        inputTabletData.items2.Add(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 8));
        inputTabletData.items3.AddRange(new int[12]
        {
                count,
                count + 2,
                count + 1,
                count,
                count + 3,
                count + 2,
                count,
                count + 1,
                count + 2,
                count,
                count + 2,
                count + 3,
        });
    }

    private static GameObject GetGameObject(Component inputComponent) => inputComponent.gameObject;

    private static void SetActive(GameObject inputGameObject, bool inputEnabled) => inputGameObject.SetActive(inputEnabled);

    private static float GetUnscaledTime() => Time.unscaledTime;

    private static bool GetActiveSelf(GameObject inputGameObject) => inputGameObject.activeSelf;

    private static GorillaTagger GetInstance() => GorillaTagger.Instance;

    private static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static Transform GetTransform(GameObject inputGameObject) => inputGameObject.transform;

    private static GTPlayer GetInstance2() => GTPlayer.Instance;

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static float GetScale(GTPlayer inputGTPlayer) => inputGTPlayer.scale;

    private static Vector3 GetForward(Transform inputTransform) => inputTransform.forward;

    private static Vector3 GetUp(Transform inputTransform) => inputTransform.up;

    private static Vector3 GetPosition(Transform inputTransform) => inputTransform.position;

    private static void SetLocalScale(Transform inputTransform, Vector3 inputPosition) => inputTransform.localScale = inputPosition;

    private static void SetPositionAndRotation(Transform inputTransform, Vector3 inputPosition, Quaternion inputRotation) => inputTransform.SetPositionAndRotation(inputPosition, inputRotation);

    private static float GetUnscaledDeltaTime() => Time.unscaledDeltaTime;

    private static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);

    private static void SetLocalPosition(Transform inputTransform, Vector3 inputPosition) => inputTransform.localPosition = inputPosition;

    private static void SetAlpha(CanvasGroup inputCanvasGroup, float inputValue) => inputCanvasGroup.alpha = inputValue;

    private static void SetColor(Material inputMaterial, Color inputColor) => inputMaterial.color = inputColor;

    private static void SetColor2(Graphic inputGraphic, Color inputColor) => inputGraphic.color = inputColor;

    private static Vector2 GetSizeDelta(RectTransform inputRectTransform) => inputRectTransform.sizeDelta;

    private static void SetAnchoredPosition(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.anchoredPosition = inputPosition;

    private static Vector3 GetInverseTransformPoint(Transform inputTransform, Vector3 inputPosition) => inputTransform.InverseTransformPoint(inputPosition);

    private static bool GetEnabled(Behaviour inputBehaviour) => inputBehaviour.enabled;

    private static void SetEnabled(Behaviour inputBehaviour, bool inputEnabled) => inputBehaviour.enabled = inputEnabled;

    private static void SetRotation(Transform inputTransform, Quaternion inputRotation) => inputTransform.rotation = inputRotation;

    private static Vector3 GetLossyScale(Transform inputTransform) => inputTransform.lossyScale;

    private static Quaternion GetRotation(Transform inputTransform) => inputTransform.rotation;

    private static Vector3 GetTransformVector(Transform inputTransform, Vector3 inputPosition) => inputTransform.TransformVector(inputPosition);

    private static Vector3 GetTransformPoint(Transform inputTransform, Vector3 inputPosition) => inputTransform.TransformPoint(inputPosition);

    private static float GetDeltaTime() => Time.deltaTime;

    private static void StartVibration(GorillaTagger inputGorillaTagger, bool inputEnabled, float inputValue, float inputValue2) => inputGorillaTagger.StartVibration(inputEnabled, inputValue, inputValue2);

    private static GameObject CreateGameObject(string inputText) => new(inputText);

    private static Transform GetTransform2(GameObject inputGameObject) => inputGameObject.transform;

    private static void SetLayer(GameObject inputGameObject, int inputIndex) => inputGameObject.layer = inputIndex;

    private static Transform GetTransform3(Component inputComponent) => inputComponent.transform;

    private static void SetParent(Transform inputTransform, Transform inputTransform2, bool inputEnabled) => inputTransform.SetParent(inputTransform2, inputEnabled);

    private static Vector3 GetLocalScale(Transform inputTransform) => inputTransform.localScale;

    private static Type GetTypeFromHandle(RuntimeTypeHandle inputRuntimeTypeHandle) => Type.GetTypeFromHandle(inputRuntimeTypeHandle);

    private static GameObject CreateGameObject2(string inputText, Type[] inputTypeArray) => new(inputText, inputTypeArray);

    private static void SetPivot(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.pivot = inputPosition;

    private static void SetAnchorMax(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.anchorMax = inputPosition;

    private static void SetAnchorMin(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.anchorMin = inputPosition;

    private static void SetSizeDelta(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.sizeDelta = inputPosition;

    private static void SetSprite(Image inputImage, Sprite inputSprite) => inputImage.sprite = inputSprite;

    private static void SetRaycastTarget(Graphic inputGraphic, bool inputEnabled) => inputGraphic.raycastTarget = inputEnabled;

    private static Mesh CreateMesh() => new();

    private static void SetName(Object inputUnityObject, string inputText) => inputUnityObject.name = inputText;

    private static void SetVertices(Mesh inputMesh, List<Vector3> inputListVector3) => inputMesh.SetVertices(inputListVector3);

    private static void SetColors(Mesh inputMesh, List<Color32> inputListColor32) => inputMesh.SetColors(inputListColor32);

    private static void SetTriangles(Mesh inputMesh, List<int> inputListInt, int inputIndex) => inputMesh.SetTriangles(inputListInt, inputIndex);

    private static void SetRecalculateBounds(Mesh inputMesh) => inputMesh.RecalculateBounds();

    private static void SetSharedMesh(MeshFilter inputMeshFilter, Mesh inputMesh) => inputMeshFilter.sharedMesh = inputMesh;

    private static void SetSharedMaterial(Renderer inputRenderer, Material inputMaterial) => inputRenderer.sharedMaterial = inputMaterial;

    private static void SetSortingOrder(Renderer inputRenderer, int inputIndex) => inputRenderer.sortingOrder = inputIndex;

    private static void SetShadowCastingMode(Renderer inputRenderer, ShadowCastingMode inputShadowCastingMode) => inputRenderer.shadowCastingMode = inputShadowCastingMode;

    private static void SetRenderMode(Canvas inputCanvas, RenderMode inputRenderMode) => inputCanvas.renderMode = inputRenderMode;

    private static void SetSortingOrder2(Canvas inputCanvas, int inputIndex) => inputCanvas.sortingOrder = inputIndex;

    private static void SetDynamicPixelsPerUnit(CanvasScaler inputCanvasScaler, float inputValue) => inputCanvasScaler.dynamicPixelsPerUnit = inputValue;

    private static void SetLocalRotation(Transform inputTransform, Quaternion inputRotation) => inputTransform.localRotation = inputRotation;

    [StructLayout(LayoutKind.Auto)]
    private struct TabletData
    {
        public List<Vector3> items;

        public float elapsedTime;

        public Vector3 worldPosition;

        public List<Color32> items2;

        public List<int> items3;
    }
}