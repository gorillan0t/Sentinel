using GorillaLocomotion;
using UnityEngine;

namespace Training;

public sealed class GhostSource
{

    public Transform[] Bones = new Transform[0];

    public Transform Face;

    public MeshFilter FaceMesh;

    public MeshRenderer FaceRenderer;
    public Transform    Head;

    public Transform LeftHand;

    public Transform RightHand;

    public float Scale = 1f;

    public SkinnedMeshRenderer Skin;

    public static GhostSource Find()
    {
        GorillaTagger val = GetInstance();
        if (!AreEqual(val, null) && !AreEqual(val.mainCamera, null))
        {
            VRRig offlineVRRig = val.offlineVRRig;
            GhostSource ghostSource = new()
            {
                    Head      = GetTransform(val.mainCamera),
                    LeftHand  = !AreDifferent(offlineVRRig, null) || !AreDifferent(offlineVRRig.leftHandTransform,  null) ? val.leftHandTransform : offlineVRRig.leftHandTransform,
                    RightHand = !AreDifferent(offlineVRRig, null) || !AreDifferent(offlineVRRig.rightHandTransform, null) ? val.rightHandTransform : offlineVRRig.rightHandTransform,
            };

            if (AreDifferent(offlineVRRig, null))
            {
                ghostSource.Skin = offlineVRRig.mainSkin;
                if (AreDifferent(ghostSource.Skin, null) && AreDifferent(GetSharedMesh(ghostSource.Skin), null) && GetBones(ghostSource.Skin) != null)
                {
                    ghostSource.Bones = GetBones(ghostSource.Skin);
                }

                ghostSource.FaceRenderer = offlineVRRig.faceSkin;
                if (AreDifferent(ghostSource.FaceRenderer, null))
                {
                    ghostSource.Face     = GetTransform2(ghostSource.FaceRenderer);
                    ghostSource.FaceMesh = ghostSource.FaceRenderer.GetComponent<MeshFilter>();
                }
            }

            return ghostSource;
        }

        return null;
    }

    public void Refresh() => Scale = AreDifferent(GetInstance2(), null) ? GetScale(GetInstance2()) : 1f;

    private static GorillaTagger GetInstance() => GorillaTagger.Instance;

    private static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static Transform GetTransform(GameObject inputGameObject) => inputGameObject.transform;

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static Mesh GetSharedMesh(SkinnedMeshRenderer inputSkinnedMeshRenderer) => inputSkinnedMeshRenderer.sharedMesh;

    private static Transform[] GetBones(SkinnedMeshRenderer inputSkinnedMeshRenderer) => inputSkinnedMeshRenderer.bones;

    private static Transform GetTransform2(Component inputComponent) => inputComponent.transform;

    private static GTPlayer GetInstance2() => GTPlayer.Instance;

    private static float GetScale(GTPlayer inputGTPlayer) => inputGTPlayer.scale;
}