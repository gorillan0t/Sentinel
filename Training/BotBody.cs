using System;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Training;

public sealed class BotBody
{

    private readonly bool[]     boolArray = new bool[0];
    private readonly GameObject hostObject;

    private readonly Material[] materialArray = new Material[0];

    private readonly MaterialPropertyBlock materialPropertyBlock = CreateMaterialPropertyBlock();

    private readonly MeshRenderer meshRenderer;

    private readonly MeshRenderer meshRenderer2;

    private readonly SkinnedMeshRenderer skinnedMeshRenderer;

    private readonly Transform targetTransform;

    private readonly Transform[] transformArray = new Transform[0];

    private readonly Vector3[] vector3Array = new Vector3[0];

    private readonly Vector3 worldPosition = Vector3.one;

    public BotBody(GhostSource inputGhostSource, string inputText)
    {
        hostObject = CreateGameObject(inputText);
        SetDontDestroyOnLoad(hostObject);
        float               num                         = Mathf.Max(0.01f, inputGhostSource?.Scale ?? 1f);
        SkinnedMeshRenderer capturedSkinnedMeshRenderer = inputGhostSource?.Skin;
        if (AreDifferent(capturedSkinnedMeshRenderer, null) && AreDifferent(GetSharedMesh(capturedSkinnedMeshRenderer), null) && inputGhostSource.Bones.Length != 0)
        {
            transformArray = new Transform[inputGhostSource.Bones.Length];
            vector3Array   = new Vector3[transformArray.Length];
            for (int i = 0; i < transformArray.Length; i++)
            {
                transformArray[i] = GetTransform(CreateGameObject(BuildBotBodyText("Bone ", i.ToString())));
                SetParent(transformArray[i], GetTransform2(hostObject), false);
                vector3Array[i] = AreDifferent(inputGhostSource.Bones[i], null) ? GetLossyScale(inputGhostSource.Bones[i]) / num : Vector3.one;
            }

            GameObject val = CreateGameObject("Body");
            SetParent(GetTransform2(val), GetTransform2(hostObject), false);
            skinnedMeshRenderer = val.AddComponent<SkinnedMeshRenderer>();
            SetSharedMesh(skinnedMeshRenderer, GetSharedMesh(capturedSkinnedMeshRenderer));
            SetBones(skinnedMeshRenderer, transformArray);
            int num2 = Array.IndexOf(inputGhostSource.Bones, GetRootBone(capturedSkinnedMeshRenderer));
            SetRootBone(skinnedMeshRenderer, transformArray[num2 >= 0 ? num2 : 0]);
            SetUpdateWhenOffscreen(skinnedMeshRenderer, true);
            SetShadowCastingMode(skinnedMeshRenderer, 0);
            Material[] array = GetSharedMaterials(capturedSkinnedMeshRenderer);
            boolArray     = new bool[Mathf.Max(1, GetSubMeshCount(GetSharedMesh(capturedSkinnedMeshRenderer)))];
            materialArray = new Material[boolArray.Length];
            for (int j = 0; j < boolArray.Length; j++)
            {
                Material val2 = j < array.Length ? array[j] : null;
                boolArray[j]     = AreEqual(val2, null) || GetIndexOf(GetName(val2), "chest", StringComparison.OrdinalIgnoreCase) < 0;
                materialArray[j] = boolArray[j] ? null : val2;
            }
        }

        if (AreDifferent(skinnedMeshRenderer, null) && AreDifferent(inputGhostSource.FaceMesh, null) && AreDifferent(GetSharedMesh2(inputGhostSource.FaceMesh), null) && AreDifferent(inputGhostSource.Face, null))
        {
            GameObject val3 = CreateGameObject("Face");
            SetParent(GetTransform2(val3), GetTransform2(hostObject), false);
            SetSharedMesh2(val3.AddComponent<MeshFilter>(), GetSharedMesh2(inputGhostSource.FaceMesh));
            meshRenderer = val3.AddComponent<MeshRenderer>();
            SetSharedMaterial(meshRenderer, AreDifferent(inputGhostSource.FaceRenderer, null) ? GetSharedMaterial(inputGhostSource.FaceRenderer) : null);
            SetShadowCastingMode(meshRenderer, 0);
            worldPosition = GetLossyScale(inputGhostSource.Face) / num;
        }

        if (AreEqual(skinnedMeshRenderer, null))
        {
            GameObject val4 = CreatePrimitive(0);
            Destroy(val4.GetComponent<Collider>());
            SetParent(GetTransform2(val4), GetTransform2(hostObject), false);
            targetTransform = GetTransform2(val4);
            meshRenderer2   = val4.GetComponent<MeshRenderer>();
        }

        SetActive(hostObject, false);
    }

    public int BoneCount => transformArray.Length;

    public Color? Colour { get; private set; }

    internal Transform GetNull
    {
        get
        {
            if (!AreDifferent(meshRenderer, null))
            {
                return null;
            }

            return GetTransform3(meshRenderer);
        }
    }

    public bool Visible
    {
        get
        {
            if (AreDifferent(hostObject, null))
            {
                return GetActiveSelf(hostObject);
            }

            return false;
        }
    }

    public void SetColour(Color c)
    {
        Colour = c;
        if (AreEqual(skinnedMeshRenderer, null))
        {
            return;
        }

        SetColor(materialPropertyBlock, "_BaseColor", c);
        SetColor(materialPropertyBlock, "_Color",     c);
        for (int i = 0; i < boolArray.Length; i++)
        {
            if (boolArray[i])
            {
                SetPropertyBlock(skinnedMeshRenderer, materialPropertyBlock, i);
            }
        }

        if (AreDifferent(meshRenderer, null))
        {
            SetPropertyBlock2(meshRenderer, materialPropertyBlock);
        }
    }

    internal Transform ComputeBotBodyValue(int inputIndex)
    {
        if (inputIndex >= 0 && inputIndex < transformArray.Length)
        {
            return transformArray[inputIndex];
        }

        return null;
    }

    private void UpdateBotBodyState(Vector3 inputPosition, float inputValue, Material inputMaterial)
    {
        if (!GetActiveSelf(hostObject))
        {
            SetActive(hostObject, true);
        }

        SetPositionAndRotation(GetTransform2(hostObject), inputPosition, Quaternion.Euler(0f, inputValue, 0f));
        if (AreDifferent(skinnedMeshRenderer, null) && AreDifferent(GetSharedMaterial(skinnedMeshRenderer), inputMaterial))
        {
            Material[] array = new Material[Mathf.Max(1, GetSubMeshCount(GetSharedMesh(skinnedMeshRenderer)))];
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = i >= materialArray.Length || !AreDifferent(materialArray[i], null) ? inputMaterial : materialArray[i];
            }

            SetSharedMaterials(skinnedMeshRenderer, array);
        }
    }

    public void ShowPose(Vector3 head, float yaw, float scale, Vector3[] pos, Quaternion[] rot, Vector3 facePos, Quaternion faceRot, Material skin)
    {
        UpdateBotBodyState(head, yaw, skin);
        if (!AreEqual(skinnedMeshRenderer, null) && pos != null && pos.Length == transformArray.Length)
        {
            for (int i = 0; i < transformArray.Length; i++)
            {
                SetLocalPosition(transformArray[i], pos[i] * scale);
                SetLocalRotation(transformArray[i], rot[i]);
                SetLocalScale(transformArray[i], vector3Array[i] * scale);
            }

            if (AreDifferent(meshRenderer, null))
            {
                SetLocalPosition(GetTransform3(meshRenderer), facePos * scale);
                SetLocalRotation(GetTransform3(meshRenderer), faceRot);
                SetLocalScale(GetTransform3(meshRenderer), worldPosition * scale);
            }
        }
        else
        {
            UpdateBotBodyState2(scale, skin);
        }
    }

    private void UpdateBotBodyState2(float inputValue, Material inputMaterial)
    {
        if (!AreEqual(targetTransform, null))
        {
            SetLocalPosition(targetTransform, -Vector3.up * 0.2f * inputValue);
            SetLocalScale(targetTransform, Vector3.one    * 0.5f * inputValue);
            SetSharedMaterial(meshRenderer2, inputMaterial);
        }
    }

    public void Show(BotMoves moves, float t, Vector3 head, float yaw, float scale, Material skin)
    {
        UpdateBotBodyState(head, yaw, skin);
        if (AreDifferent(skinnedMeshRenderer, null) && moves != null && moves.Bones == transformArray.Length)
        {
            moves.Apply(t, scale, transformArray, vector3Array, AreDifferent(meshRenderer, null) ? GetTransform3(meshRenderer) : null, worldPosition);
        }
        else
        {
            UpdateBotBodyState2(scale, skin);
        }
    }

    public void Hide()
    {
        if (GetActiveSelf(hostObject))
        {
            SetActive(hostObject, false);
        }
    }

    public void Dispose()
    {
        if (AreDifferent(hostObject, null))
        {
            Destroy(hostObject);
        }
    }

    private static MaterialPropertyBlock CreateMaterialPropertyBlock() => new();

    private static GameObject CreateGameObject(string inputText) => new(inputText);

    private static void SetDontDestroyOnLoad(Object inputUnityObject) => Object.DontDestroyOnLoad(inputUnityObject);

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static Mesh GetSharedMesh(SkinnedMeshRenderer inputSkinnedMeshRenderer) => inputSkinnedMeshRenderer.sharedMesh;

    private static string BuildBotBodyText(string inputText, string inputText2) => inputText + inputText2;

    private static Transform GetTransform(GameObject inputGameObject) => inputGameObject.transform;

    private static Transform GetTransform2(GameObject inputGameObject) => inputGameObject.transform;

    private static void SetParent(Transform inputTransform, Transform inputTransform2, bool inputEnabled) => inputTransform.SetParent(inputTransform2, inputEnabled);

    private static Vector3 GetLossyScale(Transform inputTransform) => inputTransform.lossyScale;

    private static void SetSharedMesh(SkinnedMeshRenderer inputSkinnedMeshRenderer, Mesh inputMesh) => inputSkinnedMeshRenderer.sharedMesh = inputMesh;

    private static void SetBones(SkinnedMeshRenderer inputSkinnedMeshRenderer, Transform[] inputTransformArray) => inputSkinnedMeshRenderer.bones = inputTransformArray;

    private static Transform GetRootBone(SkinnedMeshRenderer inputSkinnedMeshRenderer) => inputSkinnedMeshRenderer.rootBone;

    private static void SetRootBone(SkinnedMeshRenderer inputSkinnedMeshRenderer, Transform inputTransform) => inputSkinnedMeshRenderer.rootBone = inputTransform;

    private static void SetUpdateWhenOffscreen(SkinnedMeshRenderer inputSkinnedMeshRenderer, bool inputEnabled) => inputSkinnedMeshRenderer.updateWhenOffscreen = inputEnabled;

    private static void SetShadowCastingMode(Renderer inputRenderer, ShadowCastingMode inputShadowCastingMode) => inputRenderer.shadowCastingMode = inputShadowCastingMode;

    private static Material[] GetSharedMaterials(Renderer inputRenderer) => inputRenderer.sharedMaterials;

    private static int GetSubMeshCount(Mesh inputMesh) => inputMesh.subMeshCount;

    private static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static string GetName(Object inputUnityObject) => inputUnityObject.name;

    private static int GetIndexOf(string inputText, string inputText2, StringComparison inputStringComparison) => inputText.IndexOf(inputText2, inputStringComparison);

    private static Mesh GetSharedMesh2(MeshFilter inputMeshFilter) => inputMeshFilter.sharedMesh;

    private static void SetSharedMesh2(MeshFilter inputMeshFilter, Mesh inputMesh) => inputMeshFilter.sharedMesh = inputMesh;

    private static Material GetSharedMaterial(Renderer inputRenderer) => inputRenderer.sharedMaterial;

    private static void SetSharedMaterial(Renderer inputRenderer, Material inputMaterial) => inputRenderer.sharedMaterial = inputMaterial;

    private static GameObject CreatePrimitive(PrimitiveType inputPrimitiveType) => GameObject.CreatePrimitive(inputPrimitiveType);

    private static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);

    private static void SetActive(GameObject inputGameObject, bool inputEnabled) => inputGameObject.SetActive(inputEnabled);

    private static void SetColor(MaterialPropertyBlock inputMaterialPropertyBlock, string inputText, Color inputColor) => inputMaterialPropertyBlock.SetColor(inputText, inputColor);

    private static void SetPropertyBlock(Renderer inputRenderer, MaterialPropertyBlock inputMaterialPropertyBlock, int inputIndex) => inputRenderer.SetPropertyBlock(inputMaterialPropertyBlock, inputIndex);

    private static void SetPropertyBlock2(Renderer inputRenderer, MaterialPropertyBlock inputMaterialPropertyBlock) => inputRenderer.SetPropertyBlock(inputMaterialPropertyBlock);

    private static Transform GetTransform3(Component inputComponent) => inputComponent.transform;

    private static bool GetActiveSelf(GameObject inputGameObject) => inputGameObject.activeSelf;

    private static void SetPositionAndRotation(Transform inputTransform, Vector3 inputPosition, Quaternion inputRotation) => inputTransform.SetPositionAndRotation(inputPosition, inputRotation);

    private static void SetSharedMaterials(Renderer inputRenderer, Material[] inputMaterialArray) => inputRenderer.sharedMaterials = inputMaterialArray;

    private static void SetLocalPosition(Transform inputTransform, Vector3 inputPosition) => inputTransform.localPosition = inputPosition;

    private static void SetLocalRotation(Transform inputTransform, Quaternion inputRotation) => inputTransform.localRotation = inputRotation;

    private static void SetLocalScale(Transform inputTransform, Vector3 inputPosition) => inputTransform.localScale = inputPosition;
}