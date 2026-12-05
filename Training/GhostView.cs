using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Training;

public sealed class GhostView
{
    private readonly GameObject hostObject;

    private readonly List<Object> items = new();

    private readonly LineRenderer lineRenderer;

    private readonly Material material;

    private readonly Material material2;

    private readonly Material material3;

    private readonly Material material4;

    private readonly Material material5;

    private readonly MeshRenderer meshRenderer;

    private readonly SkinnedMeshRenderer skinnedMeshRenderer;

    private readonly Transform targetTransform;

    private readonly Transform targetTransform2;

    private readonly Transform targetTransform3;

    private readonly Transform targetTransform4;

    private readonly Transform[] transformArray = new Transform[0];

    private readonly Vector3[] vector3Array = new Vector3[0];

    private readonly Vector3 worldPosition = Vector3.one;

    private GhostClip ghostClip;

    public GhostView(GhostSource inputGhostSource)
    {
        hostObject = CreateGameObject("Training ghost");
        SetDontDestroyOnLoad(hostObject);
        targetTransform = GetTransform(CreateGameObject("Ghost body root"));
        SetParent(targetTransform, GetTransform2(hostObject), false);
        material  = PracticeUiResources.Add2(new Color(1f, 1f, 1f, 0.3f));
        material4 = PracticeUiResources.Add2(new Color(1f, 1f, 1f, 0.55f));
        material5 = PracticeUiResources.Add2(new Color(1f, 1f, 1f, 0.5f));
        float               num                         = Mathf.Max(0.01f, inputGhostSource?.Scale ?? 1f);
        SkinnedMeshRenderer capturedSkinnedMeshRenderer = inputGhostSource?.Skin;
        if (AreDifferent(capturedSkinnedMeshRenderer, null) && AreDifferent(GetSharedMesh(capturedSkinnedMeshRenderer), null) && inputGhostSource.Bones.Length != 0)
        {
            Mesh     val   = GetSharedMesh(capturedSkinnedMeshRenderer);
            string[] array = new string[8];
            array[0] = "body mesh '";
            array[1] = GetName(val);
            array[2] = "' vertices ";
            array[3] = GetVertexCount(val).ToString();
            array[4] = " bones ";
            array[5] = inputGhostSource.Bones.Length.ToString();
            array[6] = " readable ";
            array[7] = GetIsReadable(val).ToString();
            Report   = Concat(array);
            if (GetIsReadable(val) && GetColors32(val).Length != GetVertexCount(val))
            {
                val = Object.Instantiate(val);
                SetName(val, "Training ghost body");
                Color32[] array2 = new Color32[GetVertexCount(val)];
                for (int i = 0; i < array2.Length; i++)
                {
                    array2[i] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
                }

                SetColors32(val, array2);
                items.Add(val);
                Report = BuildGhostViewText(Report, " (white copy)");
            }

            transformArray = new Transform[inputGhostSource.Bones.Length];
            vector3Array   = new Vector3[transformArray.Length];
            for (int j = 0; j < transformArray.Length; j++)
            {
                transformArray[j] = GetTransform(CreateGameObject(BuildGhostViewText("Bone ", j.ToString())));
                SetParent(transformArray[j], targetTransform, false);
                vector3Array[j] = AreDifferent(inputGhostSource.Bones[j], null) ? GetLossyScale(inputGhostSource.Bones[j]) / num : Vector3.one;
            }

            GameObject val4 = CreateGameObject("Ghost body");
            SetParent(GetTransform2(val4), targetTransform, false);
            skinnedMeshRenderer = val4.AddComponent<SkinnedMeshRenderer>();
            SetSharedMesh(skinnedMeshRenderer, val);
            SetBones(skinnedMeshRenderer, transformArray);
            int num2 = Array.IndexOf(inputGhostSource.Bones, GetRootBone(capturedSkinnedMeshRenderer));
            SetRootBone(skinnedMeshRenderer, transformArray[num2 >= 0 ? num2 : 0]);
            SetUpdateWhenOffscreen(skinnedMeshRenderer, true);
            SetShadowCastingMode(skinnedMeshRenderer, 0);
            SetReceiveShadows(skinnedMeshRenderer, false);
            if (AreDifferent(GetSharedMaterial(capturedSkinnedMeshRenderer), null))
            {
                Material val5 = CreateMaterial(GetSharedMaterial(capturedSkinnedMeshRenderer));
                SetName(val5, "Training ghost solid");
                material2 = val5;
                items.Add(material2);
            }

            SetMax(skinnedMeshRenderer, material);
        }
        else
        {
            Report = "no body mesh found: the ghost shows as a head and hands";
        }

        if (AreDifferent(inputGhostSource?.FaceMesh, null) && AreDifferent(GetSharedMesh2(inputGhostSource.FaceMesh), null) && AreDifferent(inputGhostSource.Face, null))
        {
            GameObject val6 = CreateGameObject("Ghost face");
            SetParent(GetTransform2(val6), targetTransform, false);
            SetSharedMesh2(val6.AddComponent<MeshFilter>(), GetSharedMesh2(inputGhostSource.FaceMesh));
            meshRenderer = val6.AddComponent<MeshRenderer>();
            SetShadowCastingMode(meshRenderer, 0);
            SetReceiveShadows(meshRenderer, false);
            material3     = AreDifferent(inputGhostSource.FaceRenderer, null) ? GetSharedMaterial(inputGhostSource.FaceRenderer) : null;
            worldPosition = GetLossyScale(inputGhostSource.Face) / num;
            SetMax(meshRenderer, material);
        }

        targetTransform2 = GetComponentResult("Ghost head",       0.22f);
        targetTransform3 = GetComponentResult("Ghost left hand",  0.1f);
        targetTransform4 = GetComponentResult("Ghost right hand", 0.1f);
        GameObject val7 = CreateGameObject("Ghost trail");
        SetParent(GetTransform2(val7), GetTransform2(hostObject), false);
        lineRenderer = val7.AddComponent<LineRenderer>();
        SetUseWorldSpace(lineRenderer, true);
        SetWidthMultiplier(lineRenderer, 0.025f);
        SetNumCapVertices(lineRenderer, 2);
        SetShadowCastingMode(lineRenderer, 0);
        SetReceiveShadows(lineRenderer, false);
        SetSharedMaterial(lineRenderer, material5);
        SetPositionCount(lineRenderer, 0);
        SetEnabled(lineRenderer, false);
        SetActive(hostObject, false);
    }

    public string Report { get; private set; } = "";

    public bool HasBody => AreDifferent(skinnedMeshRenderer, null);

    public int BoneCount => transformArray.Length;

    private Transform GetComponentResult(string inputText, float inputValue)
    {
        GameObject val = CreatePrimitive(0);
        SetName(val, inputText);
        Destroy(val.GetComponent<Collider>());
        SetParent(GetTransform2(val), GetTransform2(hostObject), false);
        SetLocalScale(GetTransform2(val), Vector3.one * inputValue);
        MeshRenderer component = val.GetComponent<MeshRenderer>();
        SetSharedMaterial(component, material4);
        SetShadowCastingMode(component, 0);
        SetReceiveShadows(component, false);
        MeshFilter component2 = val.GetComponent<MeshFilter>();
        if (AreDifferent(GetSharedMesh2(component2), null) && GetIsReadable(GetSharedMesh2(component2)))
        {
            Mesh      val2  = Object.Instantiate(GetSharedMesh2(component2));
            Color32[] array = new Color32[GetVertexCount(val2)];
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
            }

            SetColors32(val2, array);
            SetSharedMesh2(component2, val2);
            items.Add(val2);
        }

        return GetTransform2(val);
    }

    private static void SetMax(Renderer inputRenderer, Material inputMaterial)
    {
        if (AreEqual(inputRenderer, null) || AreEqual(inputMaterial, null))
        {
            return;
        }

        int[] array = new int[3]
        {
                1,
                GetSharedMaterials(inputRenderer).Length,
                0,
        };

        SkinnedMeshRenderer val = (SkinnedMeshRenderer)(inputRenderer is SkinnedMeshRenderer ? inputRenderer : null);
        array[2] = val == null || !AreDifferent(GetSharedMesh(val), null) ? 1 : GetSubMeshCount(GetSharedMesh(val));
        int        num    = Mathf.Max(array);
        Material[] array2 = GetSharedMaterials(inputRenderer);
        if (array2.Length != num || !AreEqual(array2[0], inputMaterial))
        {
            array2 = new Material[num];
            for (int i = 0; i < num; i++)
            {
                array2[i] = inputMaterial;
            }

            SetSharedMaterials(inputRenderer, array2);
        }
    }

    public void Hide()
    {
        if (GetActiveSelf(hostObject))
        {
            SetActive(hostObject, false);
        }
    }

    public void Show(GhostClip clip, float time, int look, bool showTrail, Vector3 viewer, float strength = 1f)
    {
        if (clip != null && clip.Count != 0)
        {
            if (!GetActiveSelf(hostObject))
            {
                SetActive(hostObject, true);
            }

            int   num  = clip.Find(time, out float blend);
            int   num2 = Mathf.Min(num + 1, clip.Count - 1);
            float num3 = Mathf.Lerp(clip.Scale[num], clip.Scale[num2], blend);
            float num4 = Vector3.Distance(Vector3.Lerp(clip.Head[num], clip.Head[num2], blend), viewer) / Mathf.Max(0.2f, num3);
            float num5 = Mathf.Clamp01((num4 - 0.35f) / 0.9f)                                           * strength;
            if (strength < 0.99f && look == 1)
            {
                look = 0;
            }

            Color field = PracticeTheme.themeColor;
            SetColor(material,  new Color(field.r, field.g, field.b, 0.32f * num5));
            SetColor(material4, new Color(field.r, field.g, field.b, 0.55f * num5));
            SetColor(material5, new Color(field.r, field.g, field.b, 0.45f));
            if (AreDifferent(material2, null))
            {
                Color capturedThemeColor = Color.Lerp(field, Color.white, 0.2f);
                if (GetHasProperty(material2, "_BaseColor"))
                {
                    SetColor2(material2, "_BaseColor", capturedThemeColor);
                }

                if (GetHasProperty(material2, "_Color"))
                {
                    SetColor2(material2, "_Color", capturedThemeColor);
                }
            }

            if (look == 1 && num4 < 1.1f)
            {
                look = 0;
            }

            bool    flag2;
            bool    flag = (flag2 = num5 > 0.01f) && look != 2 && AreDifferent(skinnedMeshRenderer, null) && clip.Bones == transformArray.Length;
            Vector3 val  = Vector3.Lerp(clip.Head[num], clip.Head[num2], blend);
            Vector3 val2 = Quaternion.Slerp(clip.HeadRot[num], clip.HeadRot[num2], blend) * Vector3.forward;
            val2.y = 0f;
            Quaternion val3 = val2.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(val2) : Quaternion.identity;
            Quaternion val4 = Quaternion.Inverse(val3);
            SetPositionAndRotation(targetTransform, val, val3);
            if (AreDifferent(skinnedMeshRenderer, null))
            {
                SetEnabled(skinnedMeshRenderer, flag);
                if (flag)
                {
                    SetMax(skinnedMeshRenderer, look != 1 || !AreDifferent(material2, null) ? material : material2);
                    int bones = clip.Bones;
                    for (int i = 0; i < bones; i++)
                    {
                        int index  = num  * bones + i;
                        int index2 = num2 * bones + i;
                        SetLocalPosition(transformArray[i], val4         * (Vector3.Lerp(clip.BonePos[index], clip.BonePos[index2], blend) - val));
                        SetLocalRotation(transformArray[i], val4         * Quaternion.Slerp(clip.BoneRot[index], clip.BoneRot[index2], blend));
                        SetLocalScale(transformArray[i], vector3Array[i] * num3);
                    }
                }
            }

            if (AreDifferent(meshRenderer, null))
            {
                SetEnabled(meshRenderer, flag);
                if (flag)
                {
                    SetMax(meshRenderer, look != 1 || !AreDifferent(material3, null) ? material : material3);
                    SetLocalPosition(GetTransform3(meshRenderer), val4       * (Vector3.Lerp(clip.Face[num], clip.Face[num2], blend) - val));
                    SetLocalRotation(GetTransform3(meshRenderer), val4       * Quaternion.Slerp(clip.FaceRot[num], clip.FaceRot[num2], blend));
                    SetLocalScale(GetTransform3(meshRenderer), worldPosition * num3);
                }
            }

            bool capturedIsEnabled = flag2 && !flag;
            SetOne(targetTransform2, capturedIsEnabled, Vector3.Lerp(clip.Head[num],  clip.Head[num2],  blend), 0.22f * num3);
            SetOne(targetTransform3, capturedIsEnabled, Vector3.Lerp(clip.Left[num],  clip.Left[num2],  blend), 0.1f  * num3);
            SetOne(targetTransform4, capturedIsEnabled, Vector3.Lerp(clip.Right[num], clip.Right[num2], blend), 0.1f  * num3);
            SetEnabled(lineRenderer, showTrail);
            if (showTrail && ghostClip != clip)
            {
                ghostClip = clip;
                List<Vector3> list = new();
                for (int j = 0; j < clip.Count; j += 2)
                {
                    list.Add(clip.Head[j] - Vector3.up * 0.55f * clip.Scale[j]);
                }

                SetPositionCount(lineRenderer, list.Count);
                SetPositions(lineRenderer, list.ToArray());
            }
        }
        else
        {
            Hide();
        }
    }

    private static void SetOne(Transform inputTransform, bool inputEnabled, Vector3 inputPosition, float inputValue)
    {
        if (GetActiveSelf(GetGameObject(inputTransform)) != inputEnabled)
        {
            SetActive(GetGameObject(inputTransform), inputEnabled);
        }

        if (inputEnabled)
        {
            SetPosition(inputTransform, inputPosition);
            SetLocalScale(inputTransform, Vector3.one * inputValue);
        }
    }

    public void Dispose()
    {
        foreach (Object item in items)
        {
            if (AreDifferent(item, null))
            {
                Destroy(item);
            }
        }

        items.Clear();
        if (AreDifferent(hostObject, null))
        {
            Destroy(hostObject);
        }
    }

    private static GameObject CreateGameObject(string inputText) => new(inputText);

    private static void SetDontDestroyOnLoad(Object inputUnityObject) => Object.DontDestroyOnLoad(inputUnityObject);

    private static Transform GetTransform(GameObject inputGameObject) => inputGameObject.transform;

    private static Transform GetTransform2(GameObject inputGameObject) => inputGameObject.transform;

    private static void SetParent(Transform inputTransform, Transform inputTransform2, bool inputEnabled) => inputTransform.SetParent(inputTransform2, inputEnabled);

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static Mesh GetSharedMesh(SkinnedMeshRenderer inputSkinnedMeshRenderer) => inputSkinnedMeshRenderer.sharedMesh;

    private static string GetName(Object inputUnityObject) => inputUnityObject.name;

    private static int GetVertexCount(Mesh inputMesh) => inputMesh.vertexCount;

    private static bool GetIsReadable(Mesh inputMesh) => inputMesh.isReadable;

    private static string Concat(string[] inputStringArray) => string.Concat(inputStringArray);

    private static Color32[] GetColors32(Mesh inputMesh) => inputMesh.colors32;

    private static void SetName(Object inputUnityObject, string inputText) => inputUnityObject.name = inputText;

    private static void SetColors32(Mesh inputMesh, Color32[] inputColor32Array) => inputMesh.colors32 = inputColor32Array;

    private static string BuildGhostViewText(string inputText, string inputText2) => inputText + inputText2;

    private static Vector3 GetLossyScale(Transform inputTransform) => inputTransform.lossyScale;

    private static void SetSharedMesh(SkinnedMeshRenderer inputSkinnedMeshRenderer, Mesh inputMesh) => inputSkinnedMeshRenderer.sharedMesh = inputMesh;

    private static void SetBones(SkinnedMeshRenderer inputSkinnedMeshRenderer, Transform[] inputTransformArray) => inputSkinnedMeshRenderer.bones = inputTransformArray;

    private static Transform GetRootBone(SkinnedMeshRenderer inputSkinnedMeshRenderer) => inputSkinnedMeshRenderer.rootBone;

    private static void SetRootBone(SkinnedMeshRenderer inputSkinnedMeshRenderer, Transform inputTransform) => inputSkinnedMeshRenderer.rootBone = inputTransform;

    private static void SetUpdateWhenOffscreen(SkinnedMeshRenderer inputSkinnedMeshRenderer, bool inputEnabled) => inputSkinnedMeshRenderer.updateWhenOffscreen = inputEnabled;

    private static void SetShadowCastingMode(Renderer inputRenderer, ShadowCastingMode inputShadowCastingMode) => inputRenderer.shadowCastingMode = inputShadowCastingMode;

    private static void SetReceiveShadows(Renderer inputRenderer, bool inputEnabled) => inputRenderer.receiveShadows = inputEnabled;

    private static Material GetSharedMaterial(Renderer inputRenderer) => inputRenderer.sharedMaterial;

    private static Material CreateMaterial(Material inputMaterial) => new(inputMaterial);

    private static Mesh GetSharedMesh2(MeshFilter inputMeshFilter) => inputMeshFilter.sharedMesh;

    private static void SetSharedMesh2(MeshFilter inputMeshFilter, Mesh inputMesh) => inputMeshFilter.sharedMesh = inputMesh;

    private static void SetUseWorldSpace(LineRenderer inputLineRenderer, bool inputEnabled) => inputLineRenderer.useWorldSpace = inputEnabled;

    private static void SetWidthMultiplier(LineRenderer inputLineRenderer, float inputValue) => inputLineRenderer.widthMultiplier = inputValue;

    private static void SetNumCapVertices(LineRenderer inputLineRenderer, int inputIndex) => inputLineRenderer.numCapVertices = inputIndex;

    private static void SetSharedMaterial(Renderer inputRenderer, Material inputMaterial) => inputRenderer.sharedMaterial = inputMaterial;

    private static void SetPositionCount(LineRenderer inputLineRenderer, int inputIndex) => inputLineRenderer.positionCount = inputIndex;

    private static void SetEnabled(Renderer inputRenderer, bool inputEnabled) => inputRenderer.enabled = inputEnabled;

    private static void SetActive(GameObject inputGameObject, bool inputEnabled) => inputGameObject.SetActive(inputEnabled);

    private static GameObject CreatePrimitive(PrimitiveType inputPrimitiveType) => GameObject.CreatePrimitive(inputPrimitiveType);

    private static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);

    private static void SetLocalScale(Transform inputTransform, Vector3 inputPosition) => inputTransform.localScale = inputPosition;

    private static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static Material[] GetSharedMaterials(Renderer inputRenderer) => inputRenderer.sharedMaterials;

    private static int GetSubMeshCount(Mesh inputMesh) => inputMesh.subMeshCount;

    private static void SetSharedMaterials(Renderer inputRenderer, Material[] inputMaterialArray) => inputRenderer.sharedMaterials = inputMaterialArray;

    private static bool GetActiveSelf(GameObject inputGameObject) => inputGameObject.activeSelf;

    private static void SetColor(Material inputMaterial, Color inputColor) => inputMaterial.color = inputColor;

    private static bool GetHasProperty(Material inputMaterial, string inputText) => inputMaterial.HasProperty(inputText);

    private static void SetColor2(Material inputMaterial, string inputText, Color inputColor) => inputMaterial.SetColor(inputText, inputColor);

    private static void SetPositionAndRotation(Transform inputTransform, Vector3 inputPosition, Quaternion inputRotation) => inputTransform.SetPositionAndRotation(inputPosition, inputRotation);

    private static void SetLocalPosition(Transform inputTransform, Vector3 inputPosition) => inputTransform.localPosition = inputPosition;

    private static void SetLocalRotation(Transform inputTransform, Quaternion inputRotation) => inputTransform.localRotation = inputRotation;

    private static Transform GetTransform3(Component inputComponent) => inputComponent.transform;

    private static void SetPositions(LineRenderer inputLineRenderer, Vector3[] inputVector3Array) => inputLineRenderer.SetPositions(inputVector3Array);

    private static GameObject GetGameObject(Component inputComponent) => inputComponent.gameObject;

    private static void SetPosition(Transform inputTransform, Vector3 inputPosition) => inputTransform.position = inputPosition;
}