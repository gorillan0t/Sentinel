using System;
using System.Collections.Generic;
using GorillaLocomotion;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Sentinel;

[DefaultExecutionOrder(31990)]
public sealed class CamDevice : MonoBehaviour
{

    public const float Width = 0.46f;

    private const float elapsedTime = -0.004f;

    private const float elapsedTime2 = -0.025f;

    private const float elapsedTime3 = -0.065f;

    private const float elapsedTime4 = 0.08f;

    private const float elapsedTime5 = 0.12f;

    private const float elapsedTime6 = 0.45f;

    private const float elapsedTime7 = 120f;

    private const float elapsedTime8 = 600f;

    private const float elapsedTime9 = 110f;

    private readonly bool[] boolArray = new bool[2];

    private readonly bool[] boolArray2 = new bool[2];

    private readonly bool[] boolArray3 = new bool[2];

    private readonly bool[] boolArray4 = new bool[2];

    private readonly float[] floatArray = new float[2];

    private readonly List<CamDeviceHelper> items = new();

    private readonly Vector3[] vector3Array = new Vector3[2];

    private readonly Vector3[] vector3Array2 = new Vector3[2];

    private CamRig camRig;

    private float elapsedTime10;

    private float elapsedTime11;

    private float elapsedTime12 = -10f;

    private bool isEnabled2;

    private bool isEnabled3;

    private bool? optionalFlag;

    private RectTransform panelTransform;

    private RectTransform panelTransform2;

    private PracticeStrokeGraphic[] practiceStrokeGraphicArray = new PracticeStrokeGraphic[0];

    private int selectedIndex;

    private int selectedIndex2 = -1;

    private int selectedIndex3 = -1;

    private int selectedIndex4 = -1;

    private Quaternion targetRotation = Quaternion.identity;

    private Vector3 worldPosition;

    public static bool IsOut { get; private set; }

    public int DemoHover { get; set; } = -1;

    public int DemoGrip { get; set; } = -1;

    public Vector3? DemoFinger { get; set; }

    public Transform DemoViewer { get; set; }

    internal CameraMenu CurrentCameraMenu { get; private set; }

    public Transform Root { get; private set; }

    private void Update()
    {
        if (AreEqual(camRig, null))
        {
            return;
        }

        CameraPalette.SetMain();
        if (!CamHost.Allowed())
        {
            if (IsOut)
            {
                Hide();
            }

            camRig.Active = false;
        }
        else
        {
            ToggleState();
        }
    }

    private void LateUpdate()
    {
        if (!IsOut)
        {
            return;
        }

        GorillaTagger val = GetInstance();
        if (!AreEqual(val, null))
        {
            MoveTowardsState(val);
            LerpState(val);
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
                UpdateCamDeviceState(GetPosition(capturedTargetTransform));
            }

            GetComponentsInChildrenState2(camRig.Settings.ShowInShots.Value);
            if (DemoHover >= 0 && DemoHover < CurrentCameraMenu.items2.Count)
            {
                selectedIndex4 = DemoHover;
                CurrentCameraMenu.UpdateCameraMenuState3(CurrentCameraMenu.ComputeCameraMenuValue3(DemoHover));
            }

            CurrentCameraMenu.Clamp01State(GetUnscaledDeltaTime(), selectedIndex4);
        }
    }

    private void OnDisable()
    {
        IsOut = false;
        if (AreDifferent(camRig, null))
        {
            camRig.Active = false;
        }

        CurrentCameraMenu?.UpdateCameraMenuState5();
        if (AreDifferent(Root, null))
        {
            SetActive(GetGameObject(Root), false);
        }
    }

    private void OnDestroy()
    {
        IsOut = false;
        if (AreDifferent(camRig, null))
        {
            camRig.Active = false;
        }

        CurrentCameraMenu?.UpdateCameraMenuState6();
        if (AreDifferent(Root, null))
        {
            Destroy(GetGameObject(Root));
        }

        CameraUiResources.Clear();
    }

    private void UpdateCamDeviceState(Vector3 inputPosition)
    {
        Vector3 val               = GetInverseTransformPoint(Root, inputPosition);
        bool    capturedIsEnabled = val.z >= 0f;
        foreach (CamDeviceHelper item in items)
        {
            int num = GetFrontFace(item.enum2, capturedIsEnabled, Vector3.Dot(val - item.worldPosition, item.worldPosition2) > 0f);
            if (GetSortingOrder(item.canvas) != num)
            {
                SetSortingOrder(item.canvas, num);
            }
        }

        PracticeStrokeGraphic[] field = practiceStrokeGraphicArray;
        for (int i = 0; i < field.Length; i++)
        {
            field[i].UpdatePracticeStrokeGraphicState2(inputPosition);
        }
    }

    private static int GetFrontFace(CamDeviceElementKind inputCamDeviceElementKind, bool inputEnabled, bool inputEnabled2)
    {
        switch (inputCamDeviceElementKind)
        {
            case CamDeviceElementKind.FrontFace:
                if (inputEnabled)
                {
                    return 20;
                }

                return 8;

            case CamDeviceElementKind.Feed:
                if (inputEnabled)
                {
                    return 21;
                }

                return 7;

            case CamDeviceElementKind.Frame:
                if (inputEnabled)
                {
                    return 22;
                }

                return 6;

            default:
                if (!inputEnabled)
                {
                    return 20;
                }

                return 10;

            case CamDeviceElementKind.Side:
                if (inputEnabled2)
                {
                    return 23;
                }

                return 12;

            case CamDeviceElementKind.Grip:
                if (!inputEnabled2)
                {
                    return 11;
                }

                return 24;
        }
    }

    public void Init(CamRig owner)
    {
        camRig        = owner;
        selectedIndex = LayerMask.NameToLayer("LCKHide");
        if (selectedIndex < 0)
        {
            int num = 31;
            while (num >= 8)
            {
                if (!GetIsNullOrEmpty(LayerMask.LayerToName(num)))
                {
                    num--;

                    continue;
                }

                selectedIndex = num;

                break;
            }

            if (selectedIndex < 0)
            {
                throw CreateInvalidOperationException("No free layer is available for the camera preview");
            }
        }

        GetComponentsInChildrenState();
        camRig.FrontLens   = Find(Root, "Front lens");
        camRig.BackLens    = Find(Root, "Back lens");
        camRig.HiddenLayer = selectedIndex;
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
        if (CamHost.Allowed() && CheckCamDeviceState())
        {
            SetActive(GetGameObject(Root), true);
            IsOut         = true;
            camRig.Active = true;
            camRig.JumpToTarget();
            CameraPalette.OpenSound();
            UpdateCamDeviceState3(camRig.Settings.Button.Value <= 1, 0.3f, 0.05f);
        }
    }

    public void Hide()
    {
        SetActive(GetGameObject(Root), false);
        IsOut          = false;
        camRig.Active  = CamHost.Allowed() && camRig.Settings.KeepView.Value;
        selectedIndex4 = -1;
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

        CurrentCameraMenu.UpdateCameraMenuState5();
        CurrentCameraMenu.UpdateCameraMenuState3(null);
        CameraPalette.CloseSound();
        UpdateCamDeviceState3(camRig.Settings.Button.Value <= 1, 0.3f, 0.05f);
    }

    public void Recenter()
    {
        if (CheckCamDeviceState())
        {
            camRig.JumpToTarget();
        }
    }

    private bool CheckCamDeviceState()
    {
        GorillaTagger val = GetInstance();
        if (!AreEqual(val, null) && !AreEqual(val.mainCamera, null))
        {
            Transform capturedTargetTransform = GetTransform(val.mainCamera);
            float     num                     = AreDifferent(GetInstance2(), null) && GetScale(GetInstance2()) > 0.01f ? GetScale(GetInstance2()) : 1f;
            Vector3   val2                    = GetForward(capturedTargetTransform);
            val2.y = 0f;
            if (val2.sqrMagnitude < 0.01f)
            {
                val2 = GetUp(capturedTargetTransform) * (GetForward(capturedTargetTransform).y < 0f ? 1f : -1f);
            }

            val2.y = 0f;
            val2   = val2.sqrMagnitude > 0.0001f ? val2.normalized : Vector3.forward;
            Vector3 val3 = GetPosition(capturedTargetTransform) + val2 * (0.42f * num) - Vector3.up * (0.08f * num);
            SetLocalScale(Root, Vector3.one * num);
            Transform field = Root;
            Vector3   val4  = GetPosition(capturedTargetTransform) - val3;
            SetPositionAndRotation(field, val3, Quaternion.LookRotation(val4.normalized, Vector3.up));
            selectedIndex3 = -1;
            selectedIndex2 = -1;

            return true;
        }

        return false;
    }

    private void ToggleState()
    {
        ControllerInputPoller instance = ControllerInputPoller.instance;
        bool                  field;
        if ((field = AreDifferent(instance, null) && GetLeftControllerPrimaryButton(instance, camRig.Settings.Button.Value)) && !isEnabled2)
        {
            float num = GetUnscaledTime();
            if (camRig.Settings.DoublePress.Value)
            {
                if (num - elapsedTime12 > 0.45f)
                {
                    elapsedTime12 = num;
                }
                else
                {
                    elapsedTime12 = -10f;
                    Toggle();
                }
            }
            else
            {
                Toggle();
            }
        }

        isEnabled2 = field;
    }

    private static bool GetLeftControllerPrimaryButton(ControllerInputPoller inputControllerInputPoller, int inputIndex) =>
            inputIndex switch
            {
                    0     => inputControllerInputPoller.leftControllerPrimaryButton,
                    2     => inputControllerInputPoller.rightControllerPrimaryButton,
                    1     => inputControllerInputPoller.leftControllerSecondaryButton,
                    var _ => inputControllerInputPoller.rightControllerSecondaryButton,
            };

    private void MoveTowardsState(GorillaTagger inputGorillaTagger)
    {
        ControllerInputPoller instance = ControllerInputPoller.instance;
        float[]               field    = floatArray;
        float[]               field2   = floatArray;
        float                 num      = 0f;
        field2[1] = 0f;
        field[0]  = num;
        for (int i = 0; i < 2; i++)
        {
            bool      flag                    = AreDifferent(instance, null) && (i == 0 ? instance.leftGrab : instance.rightGrab);
            Transform capturedTargetTransform = i == 0 ? inputGorillaTagger.leftHandTransform : inputGorillaTagger.rightHandTransform;
            int       num2                    = AreDifferent(capturedTargetTransform, null) ? ComputeCamDeviceValue(GetPosition(capturedTargetTransform)) : -1;
            if (num2 >= 0 && selectedIndex2 < 0)
            {
                floatArray[num2] = Mathf.Max(floatArray[num2], 0.6f);
            }

            if (flag && !boolArray[i] && selectedIndex2 < 0 && num2 >= 0)
            {
                selectedIndex2 = i;
                selectedIndex3 = num2;
                worldPosition  = Quaternion.Inverse(GetRotation(capturedTargetTransform)) * (GetPosition(Root) - GetPosition(capturedTargetTransform));
                targetRotation = Quaternion.Inverse(GetRotation(capturedTargetTransform)) * GetRotation(Root);
                UpdateCamDeviceState3(i == 0, 0.3f, 0.05f);
            }

            if (!flag && selectedIndex2 == i)
            {
                selectedIndex3 = -1;
                selectedIndex2 = -1;
            }

            boolArray[i] = flag;
        }

        if (selectedIndex3 >= 0)
        {
            floatArray[selectedIndex3] = 1f;
        }

        if (DemoGrip == 0 || DemoGrip == 1)
        {
            floatArray[DemoGrip] = 0.6f;
        }

        float num3 = GetUnscaledDeltaTime() * 6f;
        for (int j = 0; j < 2; j++)
        {
            CurrentCameraMenu.floatArray[j] = Mathf.MoveTowards(CurrentCameraMenu.floatArray[j], floatArray[j], num3);
        }

        if (selectedIndex2 >= 0)
        {
            Transform capturedTargetTransform2 = selectedIndex2 == 0 ? inputGorillaTagger.leftHandTransform : inputGorillaTagger.rightHandTransform;
            if (AreDifferent(capturedTargetTransform2, null))
            {
                SetPositionAndRotation(Root, GetPosition(capturedTargetTransform2) + GetRotation(capturedTargetTransform2) * worldPosition, GetRotation(capturedTargetTransform2) * targetRotation);
            }
        }
    }

    private int ComputeCamDeviceValue(Vector3 inputPosition)
    {
        Vector3 val    = GetInverseTransformPoint(Root, inputPosition);
        float   num    = 120f * elapsedTime10 * 0.5f + 0.06f;
        float   num2   = 600f * elapsedTime10 * 0.5f + 0.05f;
        float   num3   = 110f * elapsedTime10 * 0.5f + 0.07f;
        int     result = -1;
        float   num4   = float.PositiveInfinity;
        for (int i = 0; i < 2; i++)
        {
            Vector3 val2 = val - vector3Array2[i];
            if (!(Mathf.Abs(val2.x) > num) && !(Mathf.Abs(val2.y) > num2) && !(Mathf.Abs(val2.z) > num3) && val2.sqrMagnitude < num4)
            {
                num4   = val2.sqrMagnitude;
                result = i;
            }
        }

        return result;
    }

    private void LerpState(GorillaTagger inputGorillaTagger)
    {
        int     num               = -1;
        bool    capturedIsEnabled = false;
        float   num2              = float.PositiveInfinity;
        Vector3 value             = Vector3.zero;
        Vector3 val               = GetTransformVector(panelTransform, Vector3.forward);
        float   magnitude         = val.magnitude;
        float   num3              = Mathf.Max(0.01f, GetLossyScale(Root).x);
        float   num4              = -0.004f * num3;
        float   num5              = -0.025f * num3;
        float   num6              = -0.065f * num3;
        float   num7              = 0.08f   * num3;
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

            bool flag = i == 1 && DemoFinger.HasValue;
            if (i == 1 && flag != isEnabled3)
            {
                isEnabled3 = flag;
                bool[] field  = boolArray4;
                int    num8   = i;
                bool[] field2 = boolArray3;
                int    num9   = i;
                boolArray2[i] = false;
                field2[num9]  = false;
                field[num8]   = false;
            }

            if ((flag || val2 != null && !AreEqual(val2.fingerBone2, null) && !AreEqual(val2.fingerBone3, null)) && i != selectedIndex2 && magnitude >= 1E-06f)
            {
                Vector3 capturedWorldPosition = flag ? DemoFinger.Value : GetPosition(val2.fingerBone3) + (GetPosition(val2.fingerBone3) - GetPosition(val2.fingerBone2)) * 0.8f;
                Vector3 val3                  = GetInverseTransformPoint(panelTransform, capturedWorldPosition);
                float   num10                 = val3.z * magnitude;
                Vector3 val4                  = val3;
                bool    flag2;
                if (flag2 = boolArray4[i] && vector3Array[i].z * magnitude < num4 && num10 >= num4)
                {
                    float num11 = num4 / magnitude;
                    val4 = Vector3.Lerp(vector3Array[i], val3, (num11 - vector3Array[i].z) / (val3.z - vector3Array[i].z));
                }

                vector3Array[i] = val3;
                boolArray4[i]   = true;
                bool    num12                  = num10 >= num6 && num10 <= num7;
                Vector3 capturedWorldPosition2 = GetTransformPoint(panelTransform, new Vector3(val4.x, val4.y, 0f));
                int     num13                  = num12 | flag2 ? CurrentCameraMenu.ComputeCameraMenuValue2(capturedWorldPosition2) : -1;
                if (num10 < num5)
                {
                    boolArray3[i] = false;
                    boolArray2[i] = true;
                }

                bool flag3 = false;
                if (boolArray2[i] && !boolArray3[i] && num13 >= 0 && num10 >= num4)
                {
                    boolArray3[i] = true;
                    boolArray2[i] = false;
                    flag3         = true;
                }

                if (num13 >= 0)
                {
                    if (Mathf.Abs(num10) < num2)
                    {
                        num2              = Mathf.Abs(num10);
                        num               = num13;
                        capturedIsEnabled = i == 0;
                        value             = GetTransformPoint(panelTransform, new Vector3(val4.x, val4.y, -0.012f / magnitude));
                    }

                    if (flag3 && CurrentCameraMenu.items2[num13].callback != null)
                    {
                        CameraPalette.SetClickSound();
                        UpdateCamDeviceState3(i == 0, 0.5f, 0.04f);
                        CurrentCameraMenu.UpdateCameraMenuState2(num13);
                    }
                }
            }
            else
            {
                bool[] field3 = boolArray4;
                int    num14  = i;
                bool[] field4 = boolArray3;
                int    num15  = i;
                boolArray2[i] = false;
                field4[num15] = false;
                field3[num14] = false;
            }
        }

        UpdateCamDeviceState2(num, capturedIsEnabled);
        CurrentCameraMenu.UpdateCameraMenuState3(num >= 0 ? value : null);
    }

    private void UpdateCamDeviceState2(int inputIndex, bool inputEnabled)
    {
        if (inputIndex == selectedIndex4)
        {
            elapsedTime11 = 0f;

            return;
        }

        if (inputIndex < 0 && selectedIndex4 >= 0)
        {
            elapsedTime11 += GetDeltaTime();
            if (!(elapsedTime11 >= 0.12f))
            {
                return;
            }
        }

        elapsedTime11  = 0f;
        selectedIndex4 = inputIndex;
        if (selectedIndex4 >= 0)
        {
            CameraPalette.SetHoverSound();
            UpdateCamDeviceState3(inputEnabled, 0.12f, 0.015f);
        }
    }

    private static void UpdateCamDeviceState3(bool inputEnabled, float inputValue, float inputValue2)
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

    private void GetComponentsInChildrenState()
    {
        Root = GetTransform2(CreateGameObject("Sentinel camera tablet"));
        SetLayer(GetGameObject(Root), selectedIndex);
        SetParent(Root, GetTransform3(this), false);
        elapsedTime10 = 0.00023f;
        float num  = 56f  * elapsedTime10;
        float num2 = 560f * elapsedTime10;
        panelTransform = GetComponentResult("Front", new Vector3(0f, 0f, num - 20f * elapsedTime10), GetLookRotation(Vector3.forward, Vector3.up), new Vector2(2000f, 1160f), CamDeviceElementKind.FrontFace);
        RectTransform capturedPanelTransform = GetComponentResult("Back", new Vector3(0f, 0f, 0f - num), GetLookRotation(Vector3.back, Vector3.up), new Vector2(2000f, 1160f), CamDeviceElementKind.BackFace);
        panelTransform2 = GetComponentResult("Live picture", Vector3.zero, GetLocalRotation(panelTransform), new Vector2(1096f, 616f), CamDeviceElementKind.Feed);
        float num3 = -182f;
        float num4 = 80f;
        SetLocalPosition(panelTransform2, GetLocalPosition(panelTransform) + GetLocalRotation(panelTransform) * (new Vector3(num3, num4, -2.6f) * elapsedTime10));
        CurrentCameraMenu = new CameraMenu(camRig, panelTransform, capturedPanelTransform, panelTransform2, selectedIndex, Hide, Recenter);
        UpdateCamDeviceState4();
        UpdateCamDeviceState5(0);
        UpdateCamDeviceState5(1);
        practiceStrokeGraphicArray = Root.GetComponentsInChildren<PracticeStrokeGraphic>(true);
        Transform capturedTargetTransform = GetTransform2(CreateGameObject("Front lens"));
        SetParent(capturedTargetTransform, Root, false);
        SetLocalPosition(capturedTargetTransform, new Vector3(0f, num2, num + 0.003f));
        SetLocalRotation(capturedTargetTransform, Quaternion.identity);
        Transform capturedTargetTransform2 = GetTransform2(CreateGameObject("Back lens"));
        SetParent(capturedTargetTransform2, Root, false);
        SetLocalPosition(capturedTargetTransform2, new Vector3(0f, num2, 0f - (num + 0.003f)));
        SetLocalRotation(capturedTargetTransform2, Quaternion.Euler(0f, 180f, 0f));
    }

    private void GetComponentsInChildrenState2(bool inputEnabled)
    {
        if (optionalFlag != inputEnabled)
        {
            optionalFlag = inputEnabled;
            int         num                  = !inputEnabled ? selectedIndex : 0;
            Transform[] componentsInChildren = Root.GetComponentsInChildren<Transform>(true);
            foreach (Transform capturedTargetTransform in componentsInChildren)
            {
                SetLayer(GetGameObject(capturedTargetTransform), GetIsChildOf(capturedTargetTransform, panelTransform2) ? selectedIndex : num);
            }
        }
    }

    private static Quaternion GetLookRotation(Vector3 inputPosition, Vector3 inputPosition2) => Quaternion.LookRotation(-inputPosition, inputPosition2);

    private void UpdateCamDeviceState4()
    {
        Vector2 capturedVector2 = new(2000f, 1160f);
        PracticeGeometry.Add2(CurrentCameraMenu.ComputeCameraMenuValue(GetComponentResult("Frame", Vector3.zero, Quaternion.identity, capturedVector2, CamDeviceElementKind.Frame), "Frame"));
        (float, Vector3)[] array = new (float, Vector3)[4]
        {
                (0f, Vector3.right),
                (90f, Vector3.up),
                (180f, Vector3.left),
                (270f, Vector3.down),
        };

        for (int i = 0; i < array.Length; i++)
        {
            (float, Vector3) tuple                 = array[i];
            float            item                  = tuple.Item1;
            Vector3          item2                 = tuple.Item2;
            Vector3          capturedWorldPosition = new Vector3(item2.x * 2000f * 0.5f, item2.y * 1160f * 0.5f, 0f) * elapsedTime10;
            PracticeGeometry.Add(CurrentCameraMenu.ComputeCameraMenuValue(GetComponentResult("Side", Vector3.zero, Quaternion.identity, capturedVector2, CamDeviceElementKind.Side, capturedWorldPosition, item2), "Side"), item);
        }
    }

    private void UpdateCamDeviceState5(int inputIndex)
    {
        float num = inputIndex == 0 ? -1f : 1f;
        vector3Array2[inputIndex] = new Vector3(num * 1132f, -40f, 0f) * elapsedTime10;
        RectTransform capturedPanelTransform = GetComponentResult("Handle", Vector3.zero, Quaternion.identity, new Vector2(2000f, 1160f), CamDeviceElementKind.Grip, new Vector3(num * 2000f * 0.5f * elapsedTime10, 0f, 0f), new Vector3(num, 0f, 0f));
        CurrentCameraMenu.LerpState(inputIndex, capturedPanelTransform, num);
    }

    private RectTransform GetComponentResult(string inputText, Vector3 inputPosition, Quaternion inputRotation, Vector2 inputPosition2, CamDeviceElementKind inputCamDeviceElementKind, Vector3 inputPosition3 = default, Vector3 inputPosition4 = default)
    {
        GameObject val = CreateGameObject2(inputText, new Type[3]
        {
                GetTypeFromHandle(typeof(RectTransform).TypeHandle),
                GetTypeFromHandle(typeof(Canvas).TypeHandle),
                GetTypeFromHandle(typeof(CanvasScaler).TypeHandle),
        });

        SetLayer(val, selectedIndex);
        SetParent(GetTransform(val), Root, false);
        Canvas component = val.GetComponent<Canvas>();
        SetRenderMode(component, (RenderMode)2);
        SetSortingOrder(component, GetFrontFace(inputCamDeviceElementKind, true, false));
        items.Add(new CamDeviceHelper
        {
                canvas         = component,
                enum2          = inputCamDeviceElementKind,
                worldPosition  = inputPosition3,
                worldPosition2 = inputPosition4,
        });

        SetDynamicPixelsPerUnit(val.GetComponent<CanvasScaler>(), 4f);
        RectTransform val2 = (RectTransform)GetTransform(val);
        SetPivot(val2, new Vector2(0.5f, 0.5f));
        SetSizeDelta(val2, inputPosition2);
        SetLocalPosition(val2, inputPosition);
        SetLocalRotation(val2, inputRotation);
        SetLocalScale(val2, Vector3.one * elapsedTime10);

        return val2;
    }

    private static Vector3 GetInverseTransformPoint(Transform inputTransform, Vector3 inputPosition) => inputTransform.InverseTransformPoint(inputPosition);

    private static int GetSortingOrder(Canvas inputCanvas) => inputCanvas.sortingOrder;

    private static void SetSortingOrder(Canvas inputCanvas, int inputIndex) => inputCanvas.sortingOrder = inputIndex;

    private static bool GetIsNullOrEmpty(string inputText) => string.IsNullOrEmpty(inputText);

    private static InvalidOperationException CreateInvalidOperationException(string inputText) => new(inputText);

    private static Transform Find(Transform inputTransform, string inputText) => inputTransform.Find(inputText);

    private static GameObject GetGameObject(Component inputComponent) => inputComponent.gameObject;

    private static void SetActive(GameObject inputGameObject, bool inputEnabled) => inputGameObject.SetActive(inputEnabled);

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

    private static float GetUnscaledTime() => Time.unscaledTime;

    private static Quaternion GetRotation(Transform inputTransform) => inputTransform.rotation;

    private static Vector3 GetTransformVector(Transform inputTransform, Vector3 inputPosition) => inputTransform.TransformVector(inputPosition);

    private static Vector3 GetLossyScale(Transform inputTransform) => inputTransform.lossyScale;

    private static Vector3 GetTransformPoint(Transform inputTransform, Vector3 inputPosition) => inputTransform.TransformPoint(inputPosition);

    private static float GetDeltaTime() => Time.deltaTime;

    private static void StartVibration(GorillaTagger inputGorillaTagger, bool inputEnabled, float inputValue, float inputValue2) => inputGorillaTagger.StartVibration(inputEnabled, inputValue, inputValue2);

    private static GameObject CreateGameObject(string inputText) => new(inputText);

    private static Transform GetTransform2(GameObject inputGameObject) => inputGameObject.transform;

    private static void SetLayer(GameObject inputGameObject, int inputIndex) => inputGameObject.layer = inputIndex;

    private static Transform GetTransform3(Component inputComponent) => inputComponent.transform;

    private static void SetParent(Transform inputTransform, Transform inputTransform2, bool inputEnabled) => inputTransform.SetParent(inputTransform2, inputEnabled);

    private static Quaternion GetLocalRotation(Transform inputTransform) => inputTransform.localRotation;

    private static Vector3 GetLocalPosition(Transform inputTransform) => inputTransform.localPosition;

    private static void SetLocalPosition(Transform inputTransform, Vector3 inputPosition) => inputTransform.localPosition = inputPosition;

    private static void SetLocalRotation(Transform inputTransform, Quaternion inputRotation) => inputTransform.localRotation = inputRotation;

    private static bool GetIsChildOf(Transform inputTransform, Transform inputTransform2) => inputTransform.IsChildOf(inputTransform2);

    private static Type GetTypeFromHandle(RuntimeTypeHandle inputRuntimeTypeHandle) => Type.GetTypeFromHandle(inputRuntimeTypeHandle);

    private static GameObject CreateGameObject2(string inputText, Type[] inputTypeArray) => new(inputText, inputTypeArray);

    private static void SetRenderMode(Canvas inputCanvas, RenderMode inputRenderMode) => inputCanvas.renderMode = inputRenderMode;

    private static void SetDynamicPixelsPerUnit(CanvasScaler inputCanvasScaler, float inputValue) => inputCanvasScaler.dynamicPixelsPerUnit = inputValue;

    private static void SetPivot(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.pivot = inputPosition;

    private static void SetSizeDelta(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.sizeDelta = inputPosition;

    private enum CamDeviceElementKind
    {
        FrontFace,
        Feed,
        Frame,
        BackFace,
        Side,
        Grip,
    }

    private sealed class CamDeviceHelper
    {
        public Canvas canvas;

        public CamDeviceElementKind enum2;

        public Vector3 worldPosition;

        public Vector3 worldPosition2;
    }
}