using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Training;

public sealed class WallTrainer
{
    public const int Vertical = 0;

    public const int Lucio = 1;

    public const int SlipSlap = 2;

    private const float elapsedTime = 13f;

    private const float elapsedTime2 = 4f;

    private const float elapsedTime3 = 0.4f;

    private const float elapsedTime4 = 0.62f;

    private const float elapsedTime5 = 0.95f;

    private const float elapsedTime6 = 3f;

    private const float elapsedTime7 = 1f;

    private const float elapsedTime8 = 0.6f;

    public static readonly string[] Kinds;

    public static readonly float[][] MedalAt;

    private readonly bool[] boolArray = new bool[2];

    private readonly string displayText;

    private readonly float[] floatArray = new float[2] { -10f, -10f, };

    private readonly WallTrainerHelper instance = new();

    private readonly Banner instance2 = new();

    private readonly int[] intArray = new int[2];

    private readonly int[] intArray2 = new int[2];

    private readonly List<Collider> items = new();

    private readonly List<Material> items2 = new();

    private readonly Trainer trainer;

    private Collider collider;

    private float elapsedTime10 = 1f;

    private float elapsedTime11;

    private float elapsedTime12;

    private float elapsedTime13;

    private float elapsedTime14;

    private float elapsedTime15;

    private float elapsedTime16;

    private float elapsedTime17;

    private float elapsedTime9;

    private GameObject hostObject;

    private TMP_Text labelText;

    private int selectedIndex = -1;

    private int selectedIndex2;

    private Transform targetTransform;

    private Transform targetTransform2;

    private Vector3 worldPosition;

    private Vector3 worldPosition2;

    static WallTrainer()
    {
        string[] array = new string[3];
        array[0] = "Vertical";
        array[1] = "Lucio";
        array[2] = "Slip slap";
        Kinds    = array;
        float[][] array2 = new float[3][];
        float[]   array3 = new float[3];
        array3    = new[] { 3f, 6f, 10f, };
        array2[0] = array3;
        float[] array4 = new float[3];
        array4    = new[] { 3f, 6f, 10f, };
        array2[1] = array4;
        float[] array5 = new float[3];
        array5    = new[] { 2f, 4f, 7f, };
        array2[2] = array5;
        MedalAt   = array2;
    }

    public WallTrainer(Trainer inputTrainer, string inputText)
    {
        trainer     = inputTrainer;
        displayText = Combine(inputText, "walls.json");
        try
        {
            if (GetExists(displayText))
            {
                SetFromJsonOverwrite(ReadAllText(displayText), instance);
            }
        }
        catch (Exception exception)
        {
            LogWarning(BuildWallTrainerText2("Training: wall bests could not load: ", GetMessage(exception)));
        }

        if (instance.best == null || instance.best.Length < 3)
        {
            instance.best = new float[3];
        }

        if (instance.bestTime == null || instance.bestTime.Length < 3)
        {
            instance.bestTime = new float[3];
        }
    }

    public bool Placed => AreDifferent(hostObject, null);

    public bool Going { get; private set; }

    public string LastText { get; private set; } = "";

    public float LastHeight { get; private set; } = -1f;

    public int LastMedal { get; private set; } = -1;

    public int Gos { get; private set; }

    public string SlipInfo { get; private set; } = "";

    public (bool Left, bool Right)? DemoTouch { get; set; }

    private Settings CurrentSettings => trainer.S;

    private int SelectedIndex => Mathf.Clamp(CurrentSettings.WallKind.Value, 0, 2);

    public string BestsText
    {
        get
        {
            string[] array = new string[5];
            array[0] = BuildWallTrainerText(0);
            array[1] = " · ";
            array[2] = BuildWallTrainerText(1);
            array[3] = " · ";
            array[4] = BuildWallTrainerText(2);

            return Concat(array);
        }
    }

    public string Info
    {
        get
        {
            if (!AreEqual(hostObject, null))
            {
                return BuildWallTrainerText3(Kinds[selectedIndex], " wall up: a line every metre, your best in gold", Going ? " · on it now" : "");
            }

            return BuildWallTrainerText3("Puts up a ", 13f.ToString("0"), " m wall just in front of you, facing the way you look");
        }
    }

    public string Title => Kinds[Mathf.Max(0, selectedIndex)];

    public string Line
    {
        get
        {
            string[] array = new string[5];
            array[0] = ((elapsedTime13 - elapsedTime9) / elapsedTime10).ToString("0.0");
            array[1] = " m · L ";
            array[2] = intArray[0].ToString();
            array[3] = " · R ";
            array[4] = intArray[1].ToString();

            return Concat(array);
        }
    }

    private void UpdateWallTrainerState()
    {
        try
        {
            WriteAllText(displayText, GetToJson(instance, true));
        }
        catch (Exception exception)
        {
            LogWarning(BuildWallTrainerText2("Training: wall bests could not save: ", GetMessage(exception)));
        }
    }

    public float Best(int kind) => instance.best[Mathf.Clamp(kind, 0, 2)];

    public string ClearBests()
    {
        instance.best     = new float[3];
        instance.bestTime = new float[3];
        UpdateWallTrainerState();
        UpdateWallTrainerState4();

        return "Wall bests cleared";
    }

    public string PlaceHere()
    {
        GorillaTagger val  = GetInstance();
        GTPlayer      val2 = GetInstance2();
        if (!AreEqual(val, null) && !AreEqual(val.mainCamera, null) && !AreEqual(val2, null))
        {
            if (PracticeLobbyPolicy.GetFalse)
            {
                elapsedTime10 = Mathf.Max(0.2f, GetScale(val2));
                Transform capturedTargetTransform = GetTransform(val.mainCamera);
                worldPosition2   = GetForward(capturedTargetTransform);
                worldPosition2.y = 0f;
                worldPosition2   = worldPosition2.sqrMagnitude > 0.0001f ? worldPosition2.normalized : Vector3.forward;
                int value = val2.locomotionEnabledLayers.value;
                worldPosition  = GetPosition(capturedTargetTransform);
                elapsedTime9   = GetPosition(capturedTargetTransform).y - 1f * elapsedTime10;
                selectedIndex2 = ComputeWallTrainerValue(value);
                RaycastHit capturedRaycastHit = default;
                if (GetRaycast(GetPosition(capturedTargetTransform), Vector3.down, ref capturedRaycastHit, 4f * elapsedTime10, value, (QueryTriggerInteraction)1))
                {
                    elapsedTime9   = capturedRaycastHit.point.y;
                    selectedIndex2 = GetLayer(GetGameObject(capturedRaycastHit.collider));
                }

                ClearState();
                selectedIndex = -1;
                if (CheckWallTrainerState(SelectedIndex, value))
                {
                    return "Something's in the way there. Face somewhere more open and try again";
                }

                UpdateWallTrainerState2(SelectedIndex);

                return BuildWallTrainerText2(Kinds[SelectedIndex], " wall up in front of you");
            }

            return "Training is off in public lobbies";
        }

        return "Can't put it up right now";
    }

    private List<(Vector3 Face, Vector3 Faces, float Width, bool Slip)> AddResult(int inputIndex)
    {
        float                                 field = elapsedTime10;
        Vector3                               val   = new(worldPosition.x, elapsedTime9, worldPosition.z);
        Vector3                               val2  = Vector3.Cross(Vector3.up, worldPosition2);
        List<(Vector3, Vector3, float, bool)> list  = new();
        if (inputIndex != 2)
        {
            list.Add((val + worldPosition2 * (0.62f * field), -worldPosition2, 4f * field, false));
        }
        else
        {
            Vector3 val3       = val             + worldPosition2 * (0.95f * field);
            Vector3 val4       = -worldPosition2 - val2;
            Vector3 normalized = val4.normalized;
            val4 = -worldPosition2 + val2;
            Vector3 normalized2 = val4.normalized;
            Vector3 item        = val3 + normalized * (3f * field * 0.5f);
            val4 = val2 - worldPosition2;
            list.Add((item, val4.normalized, 3.4f    * field, true));
            Vector3 item2 = val3 + normalized2 * (3f * field * 0.5f);
            val4 = -val2 - worldPosition2;
            list.Add((item2, val4.normalized, 3.4f * field, false));
        }

        return list;
    }

    private bool CheckWallTrainerState(int inputIndex, int inputIndex2)
    {
        foreach ((Vector3 Face, Vector3 Faces, float Width, bool Slip) item in AddResult(inputIndex))
        {
            Vector3 capturedWorldPosition = item.Face - item.Faces * (0.4f * elapsedTime10 * 0.5f);
            capturedWorldPosition.y = elapsedTime9 + 1.95f * elapsedTime10;
            if (GetCheckBox(inputPosition2: new Vector3(Mathf.Max(0.1f, item.Width * 0.5f - 0.2f * elapsedTime10), 1.5f * elapsedTime10, 0.4f * elapsedTime10 * 0.5f), inputPosition: capturedWorldPosition, inputRotation: Quaternion.LookRotation(item.Faces, Vector3.up), inputIndex: inputIndex2, inputQueryTriggerInteraction: (QueryTriggerInteraction)1))
            {
                return true;
            }
        }

        return false;
    }

    public string Remove()
    {
        bool flag = AreDifferent(hostObject, null);
        ClearState();
        selectedIndex = -1;
        if (!flag)
        {
            return "No wall up";
        }

        return "Wall taken down";
    }

    private void ClearState()
    {
        Going = false;
        if (AreDifferent(hostObject, null))
        {
            SetActive(hostObject, false);
            Destroy(hostObject);
        }

        hostObject = null;
        items.Clear();
        collider        = null;
        targetTransform = targetTransform2 = null;
        labelText       = null;
        foreach (Material item in items2)
        {
            if (AreDifferent(item, null))
            {
                Destroy(item);
            }
        }

        items2.Clear();
    }

    public void Hide()
    {
        Going = false;
        instance2.Hide();
        if (AreDifferent(hostObject, null) && GetActiveSelf(hostObject))
        {
            SetActive(hostObject, false);
        }
    }

    public void Dispose()
    {
        ClearState();
        instance2.Dispose();
    }

    private static int ComputeWallTrainerValue(int inputIndex)
    {
        int num = 0;
        while (true)
        {
            if (num < 32)
            {
                if ((inputIndex & 1 << num) != 0)
                {
                    break;
                }

                num++;

                continue;
            }

            return 0;
        }

        return num;
    }

    private void UpdateWallTrainerState2(int inputIndex)
    {
        ClearState();
        selectedIndex = inputIndex;
        hostObject    = CreateGameObject("Training wall");
        SetDontDestroyOnLoad(hostObject);
        Vector3  val                  = new(worldPosition.x, elapsedTime9, worldPosition.z);
        float    field                = elapsedTime10;
        float    capturedElapsedTime  = 13.5f * field;
        float    capturedElapsedTime2 = elapsedTime9 + 13f * field * 0.5f - 0.25f * field;
        Material val2                 = AddResult2(new Color(0.17f, 0.21f, 0.28f));
        Material val3                 = AddResult2(new Color(0.62f, 0.1f,  0.1f));
        Material val4                 = AddResult2(new Color(0.55f, 0.84f, 1f));
        Color    field2               = PracticeTheme.themeColor;
        Material capturedMaterial     = PracticeUiResources.Add2(new Color(field2.r, field2.g, field2.b, 0.85f));
        foreach ((Vector3 Face, Vector3 Faces, float Width, bool Slip) item in AddResult(inputIndex))
        {
            string capturedDisplayText;
            if (inputIndex != 2)
            {
                capturedDisplayText = "Wall";
            }
            else
            {
                capturedDisplayText = item.Slip ? "Slippery wall" : "Red wall";
            }

            GetComponentState(capturedDisplayText, item.Face, item.Faces, item.Width, capturedElapsedTime, capturedElapsedTime2, inputIndex != 2 ? val2 : item.Slip ? val4 : val3, item.Slip);
            UpdateWallTrainerState3(item.Face + item.Faces * 0.006f * field, item.Faces, inputIndex                                         != 2 ? item.Width : 3f * field, capturedMaterial);
        }

        Vector3 val5                 = inputIndex == 2 ? val + worldPosition2 * (0.75f * field) : val + worldPosition2 * (0.62f * field) - worldPosition2 * 0.012f * field;
        Vector3 val6                 = -worldPosition2;
        float   capturedElapsedTime3 = inputIndex == 2 ? 0.42f                                    * field : 4f * field;
        targetTransform  = GetComponentResult("Best",    val5, val6, capturedElapsedTime3, 0.06f  * field, PracticeUiResources.Add2(Packs.MedalColour(3)));
        targetTransform2 = GetComponentResult("This go", val5, val6, capturedElapsedTime3, 0.035f * field, PracticeUiResources.Add2(new Color(1f, 1f, 1f, 0.9f)));
        SetActive(GetGameObject(targetTransform2), false);
        labelText = GetComponent(GetTransform(hostObject), "", val5 + Vector3.up * 0.12f * field - val6 * -0.01f, val6, 0.0028f * field, 64f, Packs.MedalColour(3));
        UpdateWallTrainerState4();
    }

    private void GetComponentState(string inputText, Vector3 inputPosition, Vector3 inputPosition2, float inputValue, float inputValue2, float inputValue3, Material inputMaterial, bool inputEnabled)
    {
        GameObject val = CreatePrimitive((PrimitiveType)3);
        SetName(val, inputText);
        SetLayer(val, selectedIndex2);
        SetParent(GetTransform(val), GetTransform(hostObject), false);
        Vector3 capturedWorldPosition = inputPosition - inputPosition2 * (0.4f * elapsedTime10 * 0.5f);
        capturedWorldPosition.y = inputValue3;
        SetPositionAndRotation(GetTransform(val), capturedWorldPosition, Quaternion.LookRotation(inputPosition2, Vector3.up));
        SetLocalScale(GetTransform(val), new Vector3(inputValue, inputValue2, 0.4f * elapsedTime10));
        MeshRenderer component = val.GetComponent<MeshRenderer>();
        SetSharedMaterial(component, inputMaterial);
        SetShadowCastingMode(component, 0);
        Collider component2 = val.GetComponent<Collider>();
        items.Add(component2);
        if (inputEnabled)
        {
            collider = component2;
            (int Index, float Slide, string Name) tuple = Clamp();
            int                                   item  = tuple.Index;
            float                                 item2 = tuple.Slide;
            string                                item3 = tuple.Name;
            GorillaSurfaceOverride                val2  = val.AddComponent<GorillaSurfaceOverride>();
            val2.overrideIndex           = item;
            val2.slidePercentageOverride = item2;
            SlipInfo = Concat(new string[5]
            {
                    "slippery like ",
                    item3,
                    " (",
                    Mathf.RoundToInt(item2 * 100f).ToString(),
                    "% slide)",
            });
        }
    }

    private void UpdateWallTrainerState3(Vector3 inputPosition, Vector3 inputPosition2, float inputValue, Material inputMaterial)
    {
        Vector3 val = Vector3.Cross(Vector3.up, inputPosition2);
        for (int i = 1; i <= 13; i++)
        {
            Vector3 val2 = new(inputPosition.x, elapsedTime9 + i                                                                           * elapsedTime10, inputPosition.z);
            GetComponentResult(BuildWallTrainerText2("Metre ",                         i.ToString()), val2, inputPosition2, inputValue, (i % 5 == 0 ? 0.03f : 0.016f)                                                                                                              * elapsedTime10, inputMaterial);
            GetComponent(GetTransform(hostObject), BuildWallTrainerText2(i.ToString(), " M"), val2 + val * (inputValue                     * 0.5f - 0.25f * elapsedTime10) + Vector3.up * 0.09f * elapsedTime10 + inputPosition2 * 0.004f * elapsedTime10, inputPosition2, 0.0022f * elapsedTime10, 64f, new Color(0.85f, 0.93f, 1f));
        }
    }

    private Transform GetComponentResult(string inputText, Vector3 inputPosition, Vector3 inputPosition2, float inputValue, float inputValue2, Material inputMaterial)
    {
        GameObject val = CreatePrimitive((PrimitiveType)3);
        Destroy(val.GetComponent<Collider>());
        SetName(val, inputText);
        SetParent(GetTransform(val), GetTransform(hostObject), false);
        SetPositionAndRotation(GetTransform(val), inputPosition, Quaternion.LookRotation(inputPosition2, Vector3.up));
        SetLocalScale(GetTransform(val), new Vector3(inputValue, inputValue2, 0.004f * elapsedTime10));
        MeshRenderer component = val.GetComponent<MeshRenderer>();
        SetSharedMaterial(component, inputMaterial);
        SetShadowCastingMode(component, 0);

        return GetTransform(val);
    }

    private static TMP_Text GetComponent(Transform inputTransform, string inputText, Vector3 inputPosition, Vector3 inputPosition2, float inputValue, float inputValue2, Color inputColor)
    {
        GameObject val = CreateGameObject2("Label", new Type[3]
        {
                GetTypeFromHandle(typeof(RectTransform).TypeHandle),
                GetTypeFromHandle(typeof(Canvas).TypeHandle),
                GetTypeFromHandle(typeof(CanvasScaler).TypeHandle),
        });

        SetParent(GetTransform(val), inputTransform, false);
        SetRenderMode(val.GetComponent<Canvas>(), (RenderMode)2);
        SetDynamicPixelsPerUnit(val.GetComponent<CanvasScaler>(), 4f);
        RectTransform val2 = (RectTransform)GetTransform(val);
        SetSizeDelta(val2, new Vector2(500f, 100f));
        SetLocalScale(val2, Vector3.one * inputValue);
        SetPositionAndRotation(val2, inputPosition, Quaternion.LookRotation(-inputPosition2, Vector3.up));
        GameObject val3 = CreateGameObject2("Text", new Type[1] { GetTypeFromHandle(typeof(RectTransform).TypeHandle), });
        SetParent(GetTransform(val3), val2, false);
        RectTransform val4 = (RectTransform)GetTransform(val3);
        SetAnchorMin(val4, Vector2.zero);
        SetAnchorMax(val4, Vector2.one);
        Vector2 zero;
        SetOffsetMax(val4, zero = Vector2.zero);
        SetOffsetMin(val4, zero);
        TextMeshProUGUI val5 = val3.AddComponent<TextMeshProUGUI>();
        PracticeUiResources.UpdatePracticeUiResourcesState(val5, true);
        SetFontSize(val5, inputValue2);
        SetAlignment(val5, (TextAlignmentOptions)514);
        SetTextWrappingMode(val5, 0);
        SetOverflowMode(val5, 0);
        SetRaycastTarget(val5, false);
        SetRichText(val5, false);
        SetColor(val5, inputColor);
        SetText(val5, inputText);

        return val5;
    }

    private void UpdateWallTrainerState4()
    {
        if (!AreEqual(targetTransform, null))
        {
            float num = instance.best[selectedIndex < 0 ? SelectedIndex : selectedIndex];
            SetActive(GetGameObject(targetTransform), num > 0f);
            SetActive(GetGameObject(labelText),       num > 0f);
            if (num > 0f)
            {
                Vector3 val = GetPosition(targetTransform);
                SetPosition(targetTransform, new Vector3(val.x, elapsedTime9 + num * elapsedTime10, val.z));
                Vector3 val2 = GetPosition(GetTransform2(labelText));
                SetPosition(GetTransform2(labelText), new Vector3(val2.x, elapsedTime9 + num * elapsedTime10 + 0.12f * elapsedTime10, val2.z));
                SetText(labelText, BuildWallTrainerText3("BEST ", num.ToString("0.0"), " M"));
            }
        }
    }

    private Material AddResult2(Color inputColor)
    {
        Shader   capturedShader = Find("Universal Render Pipeline/Unlit") ?? Find("Unlit/Color");
        Material val2;
        if (AreDifferent(capturedShader, null))
        {
            Material val = CreateMaterial(capturedShader);
            SetColor2(val, inputColor);
            SetName(val, "Training wall");
            val2 = val;
            if (GetHasProperty(val2, "_BaseColor"))
            {
                SetColor3(val2, "_BaseColor", inputColor);
            }
        }
        else
        {
            val2 = PracticeUiResources.Add2(inputColor, 2000);
        }

        items2.Add(val2);

        return val2;
    }

    private static (int Index, float Slide, string Name) Clamp()
    {
        int    item  = 0;
        float  num   = -1f;
        string item2 = "ice";
        try
        {
            List<GTPlayer.MaterialData> list = AreDifferent(GetInstance2(), null) ? GetMaterialData(GetInstance2()) : null;
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    GTPlayer.MaterialData val = list[i];
                    if (val.overrideSlidePercent && !(val.slidePercent >= 1f) && !(val.slidePercent <= num))
                    {
                        num   = val.slidePercent;
                        item  = i;
                        item2 = GetIsNullOrEmpty(val.matName) ? "ice" : GetToLowerInvariant(val.matName);
                    }
                }
            }
        }
        catch (Exception exception)
        {
            LogWarning(BuildWallTrainerText2("Training: surface list could not be read: ", GetMessage(exception)));
        }

        return (Index: item, Slide: num > 0f ? Mathf.Clamp(num, 0.5f, 0.95f) : 0.85f, Name: item2);
    }

    public void Tick(float now, GorillaTagger gt, GTPlayer player)
    {
        Transform val = GetTransform(gt.mainCamera);
        instance2.Tick(val, Mathf.Max(0.2f, GetScale(player)));
        if (AreEqual(hostObject, null))
        {
            return;
        }

        if (!GetActiveSelf(hostObject))
        {
            SetActive(hostObject, true);
        }

        if (selectedIndex != SelectedIndex && !Going)
        {
            UpdateWallTrainerState2(SelectedIndex);
        }

        Vector3 val2 = GetPosition(val);
        float   num  = elapsedTime17 > 0f ? Mathf.Clamp(now - elapsedTime17, 0f, 0.1f) : 0f;
        elapsedTime17 = now;
        bool flag = false;
        for (int i = 0; i < 2; i++)
        {
            bool     flag2            = i == 0;
            Collider capturedCollider = null;
            if (!DemoTouch.HasValue)
            {
                if (GetIsHandTouching(player, flag2))
                {
                    capturedCollider = ComputeWallTrainerValue2(player, flag2, flag2 ? gt.leftHandTransform : gt.rightHandTransform);
                }
            }
            else if (flag2 ? DemoTouch.Value.Left : DemoTouch.Value.Right)
            {
                if (selectedIndex != 2)
                {
                    capturedCollider = items[0];
                }
                else
                {
                    capturedCollider = flag2 ? collider : items[items.Count - 1];
                }
            }

            if (AreDifferent(capturedCollider, null) && !boolArray[i])
            {
                if (!Going)
                {
                    UpdateWallTrainerState5(now, val2);
                }

                intArray[i]++;
                if (AreEqual(capturedCollider, collider))
                {
                    intArray2[i]++;
                }

                floatArray[i] = now;
            }

            boolArray[i] =  AreDifferent(capturedCollider, null);
            flag         |= AreDifferent(capturedCollider, null);
        }

        if (Going)
        {
            if (flag)
            {
                elapsedTime12 = now;
            }

            elapsedTime13 = Mathf.Max(elapsedTime13, val2.y);
            if (now - floatArray[0] < 0.6f && now - floatArray[1] < 0.6f)
            {
                elapsedTime15 += num;
            }
            else
            {
                elapsedTime16 += num;
            }

            if (AreDifferent(targetTransform2, null))
            {
                SetActive(GetGameObject(targetTransform2), elapsedTime13 - elapsedTime9 > 1f * elapsedTime10);
                Vector3 val3 = GetPosition(targetTransform2);
                SetPosition(targetTransform2, new Vector3(val3.x, elapsedTime13, val3.z));
            }

            if (now - elapsedTime12 > 1f)
            {
                ShowState();
            }
        }
    }

    private Collider ComputeWallTrainerValue2(GTPlayer inputGTPlayer, bool inputEnabled, Transform inputTransform)
    {
        RaycastHit val = GetTouchHitInfo(inputGTPlayer, inputEnabled);
        if (AreDifferent(val.collider, null))
        {
            if (!items.Contains(val.collider))
            {
                return null;
            }

            return val.collider;
        }

        if (AreEqual(inputTransform, null))
        {
            return null;
        }

        foreach (Collider item in items)
        {
            if (AreDifferent(item, null))
            {
                Vector3 val2 = ClosestPoint(item, GetPosition(inputTransform)) - GetPosition(inputTransform);
                if (!(val2.sqrMagnitude >= 0.010000001f * elapsedTime10 * elapsedTime10))
                {
                    return item;
                }
            }
        }

        return null;
    }

    private void UpdateWallTrainerState5(float inputValue, Vector3 inputPosition)
    {
        Going         = true;
        elapsedTime11 = elapsedTime12 = inputValue;
        elapsedTime13 = elapsedTime14 = inputPosition.y;
        float field                   = 0f;
        elapsedTime16 = 0f;
        elapsedTime15 = field;
        int[] field2 = intArray;
        int[] field3 = intArray;
        int[] field4 = intArray2;
        intArray2[1] = 0;
        field4[0]    = 0;
        field3[1]    = 0;
        field2[0]    = 0;
    }

    public float Clock(float now)
    {
        if (!Going)
        {
            return 0f;
        }

        return elapsedTime12 - elapsedTime11 + Mathf.Min(now - elapsedTime12, 1f);
    }

    private void ShowState()
    {
        Going = false;
        int   field = selectedIndex;
        float num   = (elapsedTime13 - elapsedTime9)  / elapsedTime10;
        float num2  = (elapsedTime13 - elapsedTime14) / elapsedTime10;
        float num3  = elapsedTime12 - elapsedTime11;
        if (AreDifferent(targetTransform2, null))
        {
            SetActive(GetGameObject(targetTransform2), false);
        }

        if (!(num2 < 0.5f) || !(num3 < 0.8f))
        {
            Gos++;
            int  num4 = MedalFor(field, num);
            bool flag;
            if (flag = !SlowMo.Active && num > instance.best[field] + 0.01f)
            {
                instance.best[field]     = num;
                instance.bestTime[field] = num3;
                UpdateWallTrainerState();
                UpdateWallTrainerState4();
            }

            LastHeight = num;
            LastMedal  = num4;
            float num5 = elapsedTime15 + elapsedTime16 > 0.01f ? elapsedTime15 / (elapsedTime15 + elapsedTime16) : 0f;
            string text = field == 2 ? Concat(new string[5]
            {
                    "slippery ",
                    (intArray2[0] + intArray2[1]).ToString(),
                    " · red ",
                    (intArray[0] + intArray[1] - intArray2[0] - intArray2[1]).ToString(),
                    " hits",
            }) : Concat(new string[5]
            {
                    "left ",
                    intArray[0].ToString(),
                    " · right ",
                    intArray[1].ToString(),
                    " hits",
            });

            string text2 = field switch
                           {
                                   0     => BuildWallTrainerText3(" · one hand ",   Mathf.RoundToInt((1f - num5) * 100f).ToString(), "%"),
                                   1     => BuildWallTrainerText3(" · both hands ", Mathf.RoundToInt(num5        * 100f).ToString(), "%"),
                                   var _ => "",
                           };

            LastText = Concat(new string[10]
            {
                    Kinds[field],
                    ": ",
                    num.ToString("0.0"),
                    " m up, ",
                    num3.ToString("0.0"),
                    " s on the wall · ",
                    text,
                    text2,
                    num4 >= 1 ? BuildWallTrainerText2(" · ", Packs.MedalName(num4)) : "",
                    flag ? " · new best" : SlowMo.Active ? " · slow motion, not saved" : "",
            });

            Banner field2              = instance2;
            string capturedDisplayText = num.ToString("0.0");
            string capturedDisplayText2;
            if (flag)
            {
                capturedDisplayText2 = "   NEW BEST";
            }
            else
            {
                capturedDisplayText2 = num4 >= 1 ? BuildWallTrainerText2("   ", Packs.MedalName(num4)) : "";
            }

            field2.Show(BuildWallTrainerText3(capturedDisplayText, " M", capturedDisplayText2), 2.2f, num4 >= 1 ? Packs.MedalColour(num4) : null);
            trainer.Say(LastText, flag ? PracticeTheme.themeColor3 : num4                                  >= 1 ? Packs.MedalColour(num4) : Color.white);
            PracticeTheme.AddComponent(flag || num4 == 3 ? PracticeTheme.Sfx.Best : PracticeTheme.Sfx.Finish);
        }
    }

    public static int MedalFor(int kind, float height)
    {
        float[] array = MedalAt[Mathf.Clamp(kind, 0, 2)];
        if (!(height >= array[2]))
        {
            if (!(height < array[1]))
            {
                return 2;
            }

            return height >= array[0] ? 1 : 0;
        }

        return 3;
    }

    public static string HowTo(int kind) =>
            kind switch
            {
                    2     => "Slap the icy wall down hard to stay on it, then go up: left hand on the icy wall, right hand off the red one, fast",
                    0     => "One hand: circle it on the wall, pushing down hard each time, and go straight up. Two hands counts as assisted",
                    var _ => "A wall run with both hands at once: circle each hand on the wall, about half as fast as a one-hand vertical",
            };

    private string BuildWallTrainerText(int inputIndex) => BuildWallTrainerText3(Kinds[inputIndex], " ", instance.best[inputIndex] > 0f ? BuildWallTrainerText2(instance.best[inputIndex].ToString("0.0"), " m") : "none yet");

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static string Combine(string inputText, string inputText2) => Path.Combine(inputText, inputText2);

    private static bool GetExists(string inputText) => File.Exists(inputText);

    private static string ReadAllText(string inputText) => File.ReadAllText(inputText);

    private static void SetFromJsonOverwrite(string inputText, object inputInput) => JsonUtility.FromJsonOverwrite(inputText, inputInput);

    private static string GetMessage(Exception inputException) => inputException.Message;

    private static string BuildWallTrainerText2(string inputText, string inputText2) => inputText + inputText2;

    private static void LogWarning(object inputInput) => Debug.LogWarning(inputInput);

    private static string GetToJson(object inputInput, bool inputEnabled) => JsonUtility.ToJson(inputInput, inputEnabled);

    private static void WriteAllText(string inputText, string inputText2) => File.WriteAllText(inputText, inputText2);

    private static string Concat(string[] inputStringArray) => string.Concat(inputStringArray);

    private static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static string BuildWallTrainerText3(string inputText, string inputText2, string inputText3) => inputText + inputText2 + inputText3;

    private static GorillaTagger GetInstance() => GorillaTagger.Instance;

    private static GTPlayer GetInstance2() => GTPlayer.Instance;

    private static float GetScale(GTPlayer inputGTPlayer) => inputGTPlayer.scale;

    private static Transform GetTransform(GameObject inputGameObject) => inputGameObject.transform;

    private static Vector3 GetForward(Transform inputTransform) => inputTransform.forward;

    private static Vector3 GetPosition(Transform inputTransform) => inputTransform.position;

    private static bool GetRaycast(Vector3 inputPosition, Vector3 inputPosition2, ref RaycastHit inputRaycastHit, float inputValue, int inputIndex, QueryTriggerInteraction inputQueryTriggerInteraction) => Physics.Raycast(inputPosition, inputPosition2, out inputRaycastHit, inputValue, inputIndex, inputQueryTriggerInteraction);

    private static GameObject GetGameObject(Component inputComponent) => inputComponent.gameObject;

    private static int GetLayer(GameObject inputGameObject) => inputGameObject.layer;

    private static bool GetCheckBox(Vector3 inputPosition, Vector3 inputPosition2, Quaternion inputRotation, int inputIndex, QueryTriggerInteraction inputQueryTriggerInteraction) => Physics.CheckBox(inputPosition, inputPosition2, inputRotation, inputIndex, inputQueryTriggerInteraction);

    private static void SetActive(GameObject inputGameObject, bool inputEnabled) => inputGameObject.SetActive(inputEnabled);

    private static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);

    private static bool GetActiveSelf(GameObject inputGameObject) => inputGameObject.activeSelf;

    private static GameObject CreateGameObject(string inputText) => new(inputText);

    private static void SetDontDestroyOnLoad(Object inputUnityObject) => Object.DontDestroyOnLoad(inputUnityObject);

    private static GameObject CreatePrimitive(PrimitiveType inputPrimitiveType) => GameObject.CreatePrimitive(inputPrimitiveType);

    private static void SetName(Object inputUnityObject, string inputText) => inputUnityObject.name = inputText;

    private static void SetLayer(GameObject inputGameObject, int inputIndex) => inputGameObject.layer = inputIndex;

    private static void SetParent(Transform inputTransform, Transform inputTransform2, bool inputEnabled) => inputTransform.SetParent(inputTransform2, inputEnabled);

    private static void SetPositionAndRotation(Transform inputTransform, Vector3 inputPosition, Quaternion inputRotation) => inputTransform.SetPositionAndRotation(inputPosition, inputRotation);

    private static void SetLocalScale(Transform inputTransform, Vector3 inputPosition) => inputTransform.localScale = inputPosition;

    private static void SetSharedMaterial(Renderer inputRenderer, Material inputMaterial) => inputRenderer.sharedMaterial = inputMaterial;

    private static void SetShadowCastingMode(Renderer inputRenderer, ShadowCastingMode inputShadowCastingMode) => inputRenderer.shadowCastingMode = inputShadowCastingMode;

    private static Type GetTypeFromHandle(RuntimeTypeHandle inputRuntimeTypeHandle) => Type.GetTypeFromHandle(inputRuntimeTypeHandle);

    private static GameObject CreateGameObject2(string inputText, Type[] inputTypeArray) => new(inputText, inputTypeArray);

    private static void SetRenderMode(Canvas inputCanvas, RenderMode inputRenderMode) => inputCanvas.renderMode = inputRenderMode;

    private static void SetDynamicPixelsPerUnit(CanvasScaler inputCanvasScaler, float inputValue) => inputCanvasScaler.dynamicPixelsPerUnit = inputValue;

    private static void SetSizeDelta(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.sizeDelta = inputPosition;

    private static void SetAnchorMin(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.anchorMin = inputPosition;

    private static void SetAnchorMax(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.anchorMax = inputPosition;

    private static void SetOffsetMax(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.offsetMax = inputPosition;

    private static void SetOffsetMin(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.offsetMin = inputPosition;

    private static void SetFontSize(TMP_Text inputTMP_Text, float inputValue) => inputTMP_Text.fontSize = inputValue;

    private static void SetAlignment(TMP_Text inputTMP_Text, TextAlignmentOptions inputTextAlignmentOptions) => inputTMP_Text.alignment = inputTextAlignmentOptions;

    private static void SetTextWrappingMode(TMP_Text inputTMP_Text, TextWrappingModes inputTextWrappingModes) => inputTMP_Text.textWrappingMode = inputTextWrappingModes;

    private static void SetOverflowMode(TMP_Text inputTMP_Text, TextOverflowModes inputTextOverflowModes) => inputTMP_Text.overflowMode = inputTextOverflowModes;

    private static void SetRaycastTarget(Graphic inputGraphic, bool inputEnabled) => inputGraphic.raycastTarget = inputEnabled;

    private static void SetRichText(TMP_Text inputTMP_Text, bool inputEnabled) => inputTMP_Text.richText = inputEnabled;

    private static void SetColor(Graphic inputGraphic, Color inputColor) => inputGraphic.color = inputColor;

    private static void SetText(TMP_Text inputTMP_Text, string inputText) => inputTMP_Text.text = inputText;

    private static void SetPosition(Transform inputTransform, Vector3 inputPosition) => inputTransform.position = inputPosition;

    private static Transform GetTransform2(TMP_Text inputTMP_Text) => inputTMP_Text.transform;

    private static Shader Find(string inputText) => Shader.Find(inputText);

    private static Material CreateMaterial(Shader inputShader) => new(inputShader);

    private static void SetColor2(Material inputMaterial, Color inputColor) => inputMaterial.color = inputColor;

    private static bool GetHasProperty(Material inputMaterial, string inputText) => inputMaterial.HasProperty(inputText);

    private static void SetColor3(Material inputMaterial, string inputText, Color inputColor) => inputMaterial.SetColor(inputText, inputColor);

    private static List<GTPlayer.MaterialData> GetMaterialData(GTPlayer inputGTPlayer) => inputGTPlayer.materialData;

    private static bool GetIsNullOrEmpty(string inputText) => string.IsNullOrEmpty(inputText);

    private static string GetToLowerInvariant(string inputText) => inputText.ToLowerInvariant();

    private static bool GetIsHandTouching(GTPlayer inputGTPlayer, bool inputEnabled) => inputGTPlayer.IsHandTouching(inputEnabled);

    private static RaycastHit GetTouchHitInfo(GTPlayer inputGTPlayer, bool inputEnabled) => inputGTPlayer.GetTouchHitInfo(inputEnabled);

    private static Vector3 ClosestPoint(Collider inputCollider, Vector3 inputPosition) => inputCollider.ClosestPoint(inputPosition);

    private static void InitializeArray(Array inputArray, RuntimeFieldHandle inputRuntimeFieldHandle) => RuntimeHelpers.InitializeArray(inputArray, inputRuntimeFieldHandle);

    [Serializable]
    private sealed class WallTrainerHelper
    {
        public float[] best = new float[3];

        public float[] bestTime = new float[3];
    }
}