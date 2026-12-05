using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using GorillaLocomotion;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;

namespace Sentinel;

[DefaultExecutionOrder(32000)]
public sealed class CamRig : MonoBehaviour
{
    public const int FirstPerson = 0;

    public const int Selfie = 1;

    public const int ThirdPerson = 2;

    private const int selectedIndex = 1024;

    private const int selectedIndex2 = 576;

    public Transform FrontLens;

    public Transform BackLens;

    public int HiddenLayer = -1;

    private Behaviour behaviour;

    private Camera camera;

    private Camera camera2;

    private Camera camera3;

    private CameraCaptureRecorder cameraCaptureRecorder;

    private string displayText2;

    private float elapsedTime2;

    private float elapsedTime3;

    private float elapsedTime4;

    private float elapsedTime5;

    private bool isEnabled4;

    private bool isEnabled5;

    private bool isEnabled6;

    private bool isEnabled7;

    private RenderTexture renderTexture;

    private RenderTexture renderTexture2;

    private int selectedIndex3;

    private int selectedIndex4;

    private int selectedIndex5 = -1;

    private int selectedIndex6 = -1;

    private Quaternion targetRotation;

    private Quaternion targetRotation2 = Quaternion.identity;

    private Vector3 worldPosition;

    private Vector3 worldPosition3 = Vector3.forward;

    public static CamRig Ins { get; private set; }

    public CamSettings Settings { get; private set; }

    public bool Active { get; set; }

    public bool Flipped { get; private set; }

    public bool Running { get; private set; }

    public string Status { get; private set; } = "Starting up";

    public float Fps { get; private set; }

    public RenderTexture Preview => renderTexture;

    public Vector3 Position { get; private set; }

    public int Mode
    {
        get
        {
            if (Settings.Mode.Value != 1 && Settings.Mode.Value != 2)
            {
                return 0;
            }

            return Settings.Mode.Value;
        }
    }

    private bool GetFalse
    {
        get
        {
            if (Mode == 0)
            {
                return !Flipped;
            }

            return false;
        }
    }

    public static string SnapFolder => Combine(GetFolderPath(Environment.SpecialFolder.MyPictures), "Sentinel Camera");

    public bool Recording => cameraCaptureRecorder != null;

    public float RecordSeconds
    {
        get
        {
            if (cameraCaptureRecorder == null)
            {
                return 0f;
            }

            return cameraCaptureRecorder.CurrentValue;
        }
    }

    internal CameraCaptureRecorder CurrentCameraCaptureRecorder { get; private set; }

    private void LateUpdate()
    {
        float num = Mathf.Max(GetUnscaledDeltaTime(), 0.0001f);
        Fps = Fps <= 0f ? 1f / num : Mathf.Lerp(Fps, 1f / num, Mathf.Clamp01(num * 2f));
        if (CamHost.Allowed() && Active)
        {
            GorillaTagger val = GetInstance();
            if (!AreEqual(val, null) && !AreEqual(val.mainCamera, null))
            {
                if (!GetComponentInChildrenResult(val))
                {
                    return;
                }

                if (cameraCaptureRecorder != null)
                {
                    if (cameraCaptureRecorder.FailureMessage == null)
                    {
                        cameraCaptureRecorder.CaptureFrame(renderTexture);
                    }
                    else
                    {
                        StopRecording();
                    }
                }

                LerpState(val, num);
                ClampState();
                GetComponentState(val);
            }
            else
            {
                StopRecordingState();
                Status = "Waiting for Gorilla Tag to load";
            }
        }
        else
        {
            StopRecordingState();
            Status = "Camera is put away";
        }
    }

    private void OnEnable() => SetBeginCameraRendering((Action<ScriptableRenderContext, Camera>)UpdateCamRigState2);

    private void OnDisable()
    {
        SetBeginCameraRendering2((Action<ScriptableRenderContext, Camera>)UpdateCamRigState2);
        StopRecordingState();
    }

    private void OnDestroy()
    {
        StopRecordingState();
        UpdateCamRigState3(ref renderTexture);
        UpdateCamRigState3(ref renderTexture2);
        if (AreDifferent(camera2, null))
        {
            Destroy(GetGameObject(camera2));
        }

        if (AreEqual(Ins, this))
        {
            Ins = null;
        }
    }

    public void Init(CamSettings settings)
    {
        Settings       = settings;
        Ins            = this;
        selectedIndex5 = LayerMask.NameToLayer("MirrorOnly");
        selectedIndex6 = LayerMask.NameToLayer("FirstPersonOnly");
    }

    public void SetMode(int mode) => Settings.Mode.Value = mode == 1 || mode == 2 ? mode : 0;

    public void ToggleHeadLock() => Settings.HeadLock.Value = !Settings.HeadLock.Value;

    public void ToggleFlip()
    {
        Flipped = !Flipped;
        if (Mode == 0)
        {
            isEnabled7 = true;
        }
    }

    public void ResetAll()
    {
        Settings.Reset();
        Flipped    = false;
        isEnabled7 = true;
    }

    public void JumpToTarget() => isEnabled7 = true;

    public bool Snap(string path = null)
    {
        if (Running && !AreEqual(camera2, null) && selectedIndex4 == 0)
        {
            displayText2   = path;
            selectedIndex4 = 1;

            return true;
        }

        return false;
    }

    public bool StartRecording()
    {
        if (Running && !AreEqual(camera2, null) && cameraCaptureRecorder == null)
        {
            try
            {
                cameraCaptureRecorder = new CameraCaptureRecorder(Settings.VideoHeight.Value, Settings.VideoFps.Value);
            }
            catch (Exception exception)
            {
                LogWarning(BuildCamRigText("Sentinel camera: can't record: ", GetMessage(exception)));
                cameraCaptureRecorder = null;

                return false;
            }

            CurrentCameraCaptureRecorder = cameraCaptureRecorder;

            return true;
        }

        return false;
    }

    public void StopRecording()
    {
        if (cameraCaptureRecorder != null)
        {
            CameraCaptureRecorder field = cameraCaptureRecorder;
            cameraCaptureRecorder = null;
            if (AreDifferent(camera2, null) && AreDifferent(renderTexture, null))
            {
                SetTargetTexture(camera2, renderTexture);
            }

            field.StopRecording();
        }
    }

    public Camera MakeDesktopCamera(string name)
    {
        if (AreEqual(camera, null))
        {
            return null;
        }

        GameObject capturedHostObject = CreateGameObject(BuildCamRigText(name, " holder"));
        SetActive(capturedHostObject, false);
        GameObject val = Instantiate(GetGameObject(camera), GetTransform(capturedHostObject), false);
        SetName(val, name);
        SetTag(val, "Untagged");
        List<GameObject> list       = new();
        IEnumerator      enumerator = GetEnumerator(GetTransform(val));
        try
        {
            while (MoveNext(enumerator))
            {
                Transform capturedTargetTransform = (Transform)GetCurrent(enumerator);
                list.Add(GetGameObject(capturedTargetTransform));
            }
        }
        finally
        {
            if (enumerator is IDisposable capturedIDisposable)
            {
                Dispose(capturedIDisposable);
            }
        }

        foreach (GameObject item in list)
        {
            DestroyImmediate(item);
        }

        Component[] components = val.GetComponents<Component>();
        foreach (Component val2 in components)
        {
            if (!(val2 is Transform) && !(val2 is Camera) && !AreEqual2(GetName(GetType(val2)), "UniversalAdditionalCameraData"))
            {
                DestroyImmediate(val2);
            }
        }

        Component    val3                 = GetComponent(val, "UniversalAdditionalCameraData");
        PropertyInfo capturedPropertyInfo = AreDifferent(val3, null) ? GetProperty(GetType(val3), "allowXRRendering") : null;
        if (AreDifferent2(capturedPropertyInfo, null) && GetCanWrite(capturedPropertyInfo))
        {
            SetValue(capturedPropertyInfo, val3, false);
        }

        Camera component = val.GetComponent<Camera>();
        SetEnabled(component, false);
        SetStereoTargetEye(component, 0);
        SetTargetTexture(component, null);
        SetParent(GetTransform(val), GetTransform2(this), false);
        Destroy(capturedHostObject);

        return component;
    }

    private bool GetComponentInChildrenResult(GorillaTagger inputGorillaTagger)
    {
        if (AreEqual(camera, null))
        {
            isEnabled5 = false;
            Running    = false;
            Status     = "Looking for the monitor camera";
            if (GetUnscaledTime() < elapsedTime4)
            {
                return false;
            }

            elapsedTime4 = GetUnscaledTime() + 1f;
            camera       = AreDifferent(inputGorillaTagger.thirdPersonCamera, null) ? inputGorillaTagger.thirdPersonCamera.GetComponentInChildren<Camera>(true) : null;
            if (AreEqual(camera, null))
            {
                return false;
            }

            if (AreDifferent(camera2, null))
            {
                Destroy(GetGameObject(camera2));
            }

            camera2 = null;
        }

        if (!isEnabled5)
        {
            worldPosition  = GetPosition(GetTransform3(camera));
            targetRotation = GetRotation(GetTransform3(camera));
            elapsedTime2   = GetFieldOfView(camera);
            elapsedTime3   = GetNearClipPlane(camera);
            selectedIndex3 = GetCullingMask(camera);
            behaviour      = null;
            Behaviour[] components = camera.GetComponents<Behaviour>();
            foreach (Behaviour val in components)
            {
                if (AreDifferent(val, null) && AreEqual2(GetName(GetType(val)), "CinemachineBrain"))
                {
                    behaviour = val;
                }
            }

            isEnabled4 = AreDifferent(behaviour, null) && GetEnabled(behaviour);
            isEnabled5 = true;
            isEnabled6 = false;
        }

        if (AreDifferent(behaviour, null) && GetEnabled(behaviour))
        {
            SetEnabled(behaviour, false);
        }

        if (!GetIsActiveAndEnabled(camera))
        {
            Running = false;
            Status  = "The game's own camera is using the monitor right now";

            return false;
        }

        if (AreEqual(camera2, null))
        {
            camera2 = MakeDesktopCamera("Sentinel camera screen");
            if (AreDifferent(camera2, null))
            {
                SetDepth(camera2, -10f);
            }
        }

        Running = true;
        Status  = "";

        return true;
    }

    private void LerpState(GorillaTagger inputGorillaTagger, float inputValue)
    {
        Transform  val   = GetTransform(inputGorillaTagger.mainCamera);
        Vector3    val2  = GetPosition(val);
        bool       value = Settings.HeadLock.Value;
        Vector3    capturedWorldPosition;
        Quaternion capturedTargetRotation;
        if (GetFalse)
        {
            capturedWorldPosition  = val2;
            capturedTargetRotation = !value || Mathf.Abs(GetForward(val).y) >= 0.98f ? GetRotation(val) : Quaternion.LookRotation(GetForward(val), Vector3.up);
        }
        else if (Mode == 2)
        {
            MoveTowardsState(val, inputValue, out capturedWorldPosition, out capturedTargetRotation);
        }
        else
        {
            Transform capturedTargetTransform = Flipped ? BackLens : FrontLens;
            if (!AreEqual(capturedTargetTransform, null))
            {
                capturedWorldPosition = GetPosition(capturedTargetTransform);
                Vector3 val3 = GetForward(capturedTargetTransform);
                capturedTargetRotation = value && Mathf.Abs(val3.y) < 0.98f ? Quaternion.LookRotation(val3, Vector3.up) : GetRotation(capturedTargetTransform);
            }
            else
            {
                capturedWorldPosition  = val2;
                capturedTargetRotation = GetRotation(val);
            }
        }

        float value2 = Settings.Smooth.Value;
        if (isEnabled6 && !isEnabled7 && value2 > 0.001f)
        {
            float num  = Mathf.Lerp(30f, 2.5f, value2);
            float num2 = Mathf.Lerp(70f, 14f,  value2);
            Position        = GetFalse ? capturedWorldPosition : Vector3.Lerp(Position, capturedWorldPosition, 1f - Mathf.Exp((0f - inputValue) * num2));
            targetRotation2 = Quaternion.Slerp(targetRotation2, capturedTargetRotation, 1f - Mathf.Exp((0f - inputValue) * num));
        }
        else
        {
            Position        = capturedWorldPosition;
            targetRotation2 = capturedTargetRotation;
            isEnabled6      = true;
            isEnabled7      = false;
        }
    }

    private static float GetValue01f()
    {
        GTPlayer capturedGTPlayer = GetInstance2();
        float    num              = AreDifferent(capturedGTPlayer, null) ? GetScale(capturedGTPlayer) : 1f;
        if (!(num <= 0.01f))
        {
            return num;
        }

        return 1f;
    }

    private void MoveTowardsState(Transform inputTransform, float inputValue, out Vector3 inputPosition, out Quaternion inputRotation)
    {
        Vector3 val = GetForward(inputTransform);
        val.y = 0f;
        if (val.sqrMagnitude < 0.04f)
        {
            val   = GetUp(inputTransform) * (GetForward(inputTransform).y < 0f ? 1f : -1f);
            val.y = 0f;
        }

        if (val.sqrMagnitude > 0.0001f)
        {
            worldPosition3 = val.normalized;
        }

        Vector3    val2               = Flipped ? -worldPosition3 : worldPosition3;
        float      num                = GetValue01f();
        Vector3    val3               = GetPosition(inputTransform)       + Vector3.up * (0.1f                    * num);
        Vector3    val4               = val3                              + val2       * (0.15f                   * num);
        Vector3    val5               = val3 + Vector3.up * (0.35f * num) - val2       * (Settings.Distance.Value * num) - val4;
        float      num2               = val5.magnitude;
        Vector3    val6               = val5 / num2;
        RaycastHit capturedRaycastHit = default;
        if (GetSphereCast(val4, 0.08f * num, val6, ref capturedRaycastHit, num2, GetValue(), (QueryTriggerInteraction)1))
        {
            num2 = Mathf.Max(0.3f * num, capturedRaycastHit.distance - 0.05f * num);
        }

        elapsedTime5  = num2 < elapsedTime5 || isEnabled7 || !isEnabled6 ? num2 : Mathf.MoveTowards(elapsedTime5, num2, inputValue * 2f * num);
        inputPosition = val4 + val6 * elapsedTime5;
        inputRotation = Quaternion.LookRotation(val3 + val2 * (0.8f * num) - inputPosition, Vector3.up);
    }

    private static int GetValue()
    {
        GTPlayer val = GetInstance2();
        int      num = AreDifferent(val, null) ? val.locomotionEnabledLayers.value : 0;
        if (num == 0)
        {
            return 1;
        }

        return num;
    }

    private void ClampState()
    {
        RenderTexture capturedRenderTexture;
        if (selectedIndex4 == 1)
        {
            int num  = Mathf.Clamp(GetWidth(),  320, 7680);
            int num2 = Mathf.Clamp(GetHeight(), 180, 4320);
            if (AreEqual(renderTexture2, null) || GetWidth2(renderTexture2) != num || GetHeight2(renderTexture2) != num2)
            {
                UpdateCamRigState3(ref renderTexture2);
                RenderTexture val = CreateRenderTexture(num, num2, 24);
                SetName(val, "Sentinel camera snapshot");
                renderTexture2 = val;
                Create(renderTexture2);
            }

            capturedRenderTexture = renderTexture2;
            selectedIndex4        = 2;
            StartCoroutine(this, ComputeCamRigValue3());
        }
        else if (selectedIndex4 != 2)
        {
            if (AreEqual(renderTexture, null))
            {
                RenderTexture val2 = CreateRenderTexture(1024, 576, 24);
                SetName(val2, "Sentinel camera screen");
                renderTexture = val2;
                Create(renderTexture);
            }

            capturedRenderTexture = cameraCaptureRecorder != null ? cameraCaptureRecorder.CurrentRenderTexture : renderTexture;
        }
        else
        {
            capturedRenderTexture = renderTexture2;
        }

        if (!AreEqual(camera2, null))
        {
            if (AreDifferent(GetTargetTexture(camera2), capturedRenderTexture))
            {
                SetTargetTexture(camera2, capturedRenderTexture);
            }

            if (!GetEnabled(camera2))
            {
                SetEnabled(camera2, true);
            }
        }
    }

    private void GetComponentState(GorillaTagger inputGorillaTagger)
    {
        bool flag = GetFalse;
        if (!AreEqual(camera3, null) && !AreDifferent(GetGameObject(camera3), inputGorillaTagger.mainCamera))
        {
            if (!flag)
            {
                goto IL_0045;
            }
        }
        else
        {
            camera3 = inputGorillaTagger.mainCamera.GetComponent<Camera>();
            if (!flag)
            {
                goto IL_0045;
            }
        }

        int num = ComputeCamRigValue();

        goto IL_0053;
        IL_0045:
        num = ComputeCamRigValue2();
        IL_0053:
        int num2 = num;
        if (HiddenLayer >= 0)
        {
            num2 &= ~(1 << HiddenLayer);
        }

        float capturedElapsedTime = !flag || !AreDifferent(camera3, null) ? 0.03f * GetValue01f() : Mathf.Max(0.005f, GetNearClipPlane(camera3));
        UpdateCamRigState(camera, capturedElapsedTime);
        SetCullingMask(camera, num2);
        if (AreDifferent(camera2, null))
        {
            UpdateCamRigState(camera2, capturedElapsedTime);
            SetCullingMask(camera2, num2);
        }
    }

    private void UpdateCamRigState(Camera inputCamera, float inputValue)
    {
        SetPositionAndRotation(GetTransform3(inputCamera), Position, targetRotation2);
        SetFieldOfView(inputCamera, Settings.Fov.Value);
        SetNearClipPlane(inputCamera, inputValue);
    }

    private int ComputeCamRigValue()
    {
        if (AreDifferent(camera3, null))
        {
            return GetCullingMask(camera3);
        }

        int num = selectedIndex3;
        if (selectedIndex5 >= 0)
        {
            num &= ~(1 << selectedIndex5);
        }

        if (selectedIndex6 >= 0)
        {
            num |= 1 << selectedIndex6;
        }

        return num;
    }

    private int ComputeCamRigValue2()
    {
        int num = selectedIndex3;
        if (selectedIndex5 >= 0)
        {
            num |= 1 << selectedIndex5;
        }

        if (selectedIndex6 >= 0)
        {
            num &= ~(1 << selectedIndex6);
        }

        return num;
    }

    private void UpdateCamRigState2(ScriptableRenderContext inputScriptableRenderContext, Camera inputCamera)
    {
        if (Running && !AreEqual(inputCamera, null) && (!AreDifferent(inputCamera, camera) || !AreDifferent(inputCamera, camera2)))
        {
            if (GetFalse && AreDifferent(camera3, null))
            {
                Position = GetPosition(GetTransform3(camera3));
            }

            SetPositionAndRotation(GetTransform3(inputCamera), Position, targetRotation2);
            SetFieldOfView(inputCamera, Settings.Fov.Value);
        }
    }

    private IEnumerator ComputeCamRigValue3()
    {
        yield return CamRigCoroutineState.CreateWaitForEndOfFrame();
        try
        {
            RenderTexture field                 = renderTexture2;
            Texture2D     capturedTexture       = CamRigCoroutineState.CreateTexture2D(CamRigCoroutineState.GetWidth(field), CamRigCoroutineState.GetHeight(field), (TextureFormat)3, false);
            RenderTexture capturedRenderTexture = CamRigCoroutineState.GetActive();
            CamRigCoroutineState.SetActive(field);
            CamRigCoroutineState.ReadPixels(capturedTexture, new Rect(0f, 0f, CamRigCoroutineState.GetWidth(field), CamRigCoroutineState.GetHeight(field)), 0, 0, false);
            CamRigCoroutineState.SetActive(capturedRenderTexture);
            byte[]         byteArray        = CamRigCoroutineState.GetRawTextureData(capturedTexture);
            GraphicsFormat graphicsFormat   = CamRigCoroutineState.GetGraphicsFormat(capturedTexture);
            uint           identifierValue  = (uint)CamRigCoroutineState.GetWidth(capturedTexture);
            uint           identifierValue2 = (uint)CamRigCoroutineState.GetHeight(capturedTexture);
            CamRigCoroutineState.Destroy(capturedTexture);
            string displayText = displayText2;
            if (CamRigCoroutineState.GetIsNullOrEmpty(displayText))
            {
                CamRigCoroutineState.CreateDirectory(SnapFolder);
                displayText = CamRigCoroutineState.Combine(SnapFolder, CamRigCoroutineState.BuildCamRigText("snap_", DateTime.Now.ToString("yyyyMMdd_HHmmss_fff"), ".png"));
            }

            CamRigCoroutineState.GetQueueUserWorkItem(inputInput =>
                                                      {
                                                          try
                                                          {
                                                              CamRigCallbackState.WriteAllBytes(displayText, CamRigCallbackState.GetEncodeArrayToPNG(byteArray, graphicsFormat, identifierValue, identifierValue2, 0u));
                                                          }
                                                          catch (Exception exception4)
                                                          {
                                                              CamRigCallbackState.LogWarning(CamRigCallbackState.BuildCamRigText("Sentinel camera: could not save the snapshot: ", CamRigCallbackState.GetMessage(exception4)));
                                                          }
                                                      });
        }
        catch (Exception exception3)
        {
            CamRigCoroutineState.LogWarning(CamRigCoroutineState.BuildCamRigText2("Sentinel camera: snapshot failed: ", CamRigCoroutineState.GetMessage(exception3)));
        }
        finally
        {
            selectedIndex4 = 0;
            displayText2   = null;
        }
    }

    private void StopRecordingState()
    {
        StopRecording();
        if (AreDifferent(camera, null) && isEnabled5)
        {
            SetPositionAndRotation(GetTransform3(camera), worldPosition, targetRotation);
            SetFieldOfView(camera, elapsedTime2);
            SetNearClipPlane(camera, elapsedTime3);
            SetCullingMask(camera, selectedIndex3);
            if (AreDifferent(behaviour, null) && isEnabled4)
            {
                SetEnabled(behaviour, true);
            }
        }

        if (AreDifferent(camera2, null) && GetEnabled(camera2))
        {
            SetEnabled(camera2, false);
            SetTargetTexture(camera2, null);
        }

        isEnabled5 = false;
        behaviour  = null;
        Running    = false;
        isEnabled6 = false;
    }

    private void UpdateCamRigState3(ref RenderTexture inputRenderTexture)
    {
        if (!AreEqual(inputRenderTexture, null))
        {
            if (AreDifferent(camera2, null) && AreEqual(GetTargetTexture(camera2), inputRenderTexture))
            {
                SetTargetTexture(camera2, null);
            }

            SetRelease(inputRenderTexture);
            Destroy(inputRenderTexture);
            inputRenderTexture = null;
        }
    }

    private static string GetFolderPath(Environment.SpecialFolder inputSpecialFolder) => Environment.GetFolderPath(inputSpecialFolder);

    private static string Combine(string inputText, string inputText2) => Path.Combine(inputText, inputText2);

    private static void SetBeginCameraRendering(Action<ScriptableRenderContext, Camera> inputActionScriptableRenderContextCamera) => RenderPipelineManager.beginCameraRendering += inputActionScriptableRenderContextCamera;

    private static void SetBeginCameraRendering2(Action<ScriptableRenderContext, Camera> inputActionScriptableRenderContextCamera) => RenderPipelineManager.beginCameraRendering -= inputActionScriptableRenderContextCamera;

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static GameObject GetGameObject(Component inputComponent) => inputComponent.gameObject;

    private static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);

    private static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static string GetMessage(Exception inputException) => inputException.Message;

    private static string BuildCamRigText(string inputText, string inputText2) => inputText + inputText2;

    private static void LogWarning(object inputInput) => Debug.LogWarning(inputInput);

    private static void SetTargetTexture(Camera inputCamera, RenderTexture inputRenderTexture) => inputCamera.targetTexture = inputRenderTexture;

    private static GameObject CreateGameObject(string inputText) => new(inputText);

    private static void SetActive(GameObject inputGameObject, bool inputEnabled) => inputGameObject.SetActive(inputEnabled);

    private static Transform GetTransform(GameObject inputGameObject) => inputGameObject.transform;

    private static void SetName(Object inputUnityObject, string inputText) => inputUnityObject.name = inputText;

    private static void SetTag(GameObject inputGameObject, string inputText) => inputGameObject.tag = inputText;

    private static IEnumerator GetEnumerator(Transform inputTransform) => inputTransform.GetEnumerator();

    private static object GetCurrent(IEnumerator inputIEnumerator) => inputIEnumerator.Current;

    private static bool MoveNext(IEnumerator inputIEnumerator) => inputIEnumerator.MoveNext();

    private static void Dispose(IDisposable inputIDisposable) => inputIDisposable.Dispose();

    private static void DestroyImmediate(Object inputUnityObject) => Object.DestroyImmediate(inputUnityObject);

    private static Type GetType(object inputInput) => inputInput.GetType();

    private static string GetName(MemberInfo inputMemberInfo) => inputMemberInfo.Name;

    private static bool AreEqual2(string inputText, string inputText2) => inputText == inputText2;

    private static Component GetComponent(GameObject inputGameObject, string inputText) => inputGameObject.GetComponent(inputText);

    private static PropertyInfo GetProperty(Type inputType, string inputText) => inputType.GetProperty(inputText);

    private static bool AreDifferent2(PropertyInfo inputPropertyInfo, PropertyInfo inputPropertyInfo2) => inputPropertyInfo != inputPropertyInfo2;

    private static bool GetCanWrite(PropertyInfo inputPropertyInfo) => inputPropertyInfo.CanWrite;

    private static void SetValue(PropertyInfo inputPropertyInfo, object inputInput, object inputInput2) => inputPropertyInfo.SetValue(inputInput, inputInput2);

    private static void SetEnabled(Behaviour inputBehaviour, bool inputEnabled) => inputBehaviour.enabled = inputEnabled;

    private static void SetStereoTargetEye(Camera inputCamera, StereoTargetEyeMask inputStereoTargetEyeMask) => inputCamera.stereoTargetEye = inputStereoTargetEyeMask;

    private static Transform GetTransform2(Component inputComponent) => inputComponent.transform;

    private static void SetParent(Transform inputTransform, Transform inputTransform2, bool inputEnabled) => inputTransform.SetParent(inputTransform2, inputEnabled);

    private static float GetUnscaledDeltaTime() => Time.unscaledDeltaTime;

    private static GorillaTagger GetInstance() => GorillaTagger.Instance;

    private static float GetUnscaledTime() => Time.unscaledTime;

    private static Transform GetTransform3(Component inputComponent) => inputComponent.transform;

    private static Vector3 GetPosition(Transform inputTransform) => inputTransform.position;

    private static Quaternion GetRotation(Transform inputTransform) => inputTransform.rotation;

    private static float GetFieldOfView(Camera inputCamera) => inputCamera.fieldOfView;

    private static float GetNearClipPlane(Camera inputCamera) => inputCamera.nearClipPlane;

    private static int GetCullingMask(Camera inputCamera) => inputCamera.cullingMask;

    private static bool GetEnabled(Behaviour inputBehaviour) => inputBehaviour.enabled;

    private static bool GetIsActiveAndEnabled(Behaviour inputBehaviour) => inputBehaviour.isActiveAndEnabled;

    private static void SetDepth(Camera inputCamera, float inputValue) => inputCamera.depth = inputValue;

    private static Vector3 GetForward(Transform inputTransform) => inputTransform.forward;

    private static GTPlayer GetInstance2() => GTPlayer.Instance;

    private static float GetScale(GTPlayer inputGTPlayer) => inputGTPlayer.scale;

    private static Vector3 GetUp(Transform inputTransform) => inputTransform.up;

    private static bool GetSphereCast(Vector3 inputPosition, float inputValue, Vector3 inputPosition2, ref RaycastHit inputRaycastHit, float inputValue2, int inputIndex, QueryTriggerInteraction inputQueryTriggerInteraction) => Physics.SphereCast(inputPosition, inputValue, inputPosition2, out inputRaycastHit, inputValue2, inputIndex, inputQueryTriggerInteraction);

    private static int GetWidth() => Screen.width;

    private static int GetHeight() => Screen.height;

    private static int GetWidth2(Texture inputTexture) => inputTexture.width;

    private static int GetHeight2(Texture inputTexture) => inputTexture.height;

    private static RenderTexture CreateRenderTexture(int inputIndex, int inputIndex2, int inputIndex3) => new(inputIndex, inputIndex2, inputIndex3);

    private static bool Create(RenderTexture inputRenderTexture) => inputRenderTexture.Create();

    private static Coroutine StartCoroutine(MonoBehaviour inputMonoBehaviour, IEnumerator inputIEnumerator) => inputMonoBehaviour.StartCoroutine(inputIEnumerator);

    private static RenderTexture GetTargetTexture(Camera inputCamera) => inputCamera.targetTexture;

    private static void SetCullingMask(Camera inputCamera, int inputIndex) => inputCamera.cullingMask = inputIndex;

    private static void SetPositionAndRotation(Transform inputTransform, Vector3 inputPosition, Quaternion inputRotation) => inputTransform.SetPositionAndRotation(inputPosition, inputRotation);

    private static void SetFieldOfView(Camera inputCamera, float inputValue) => inputCamera.fieldOfView = inputValue;

    private static void SetNearClipPlane(Camera inputCamera, float inputValue) => inputCamera.nearClipPlane = inputValue;

    private static void SetRelease(RenderTexture inputRenderTexture) => inputRenderTexture.Release();

    private sealed class CamRigCallbackState
    {

        public byte[] byteArray;
        public string displayText;

        public GraphicsFormat graphicsFormat;

        public uint identifierValue;

        public uint identifierValue2;

        internal void UpdateCamRigState(object inputInput)
        {
            try
            {
                WriteAllBytes(displayText, GetEncodeArrayToPNG(byteArray, graphicsFormat, identifierValue, identifierValue2, 0u));
            }
            catch (Exception exception)
            {
                LogWarning(BuildCamRigText("Sentinel camera: could not save the snapshot: ", GetMessage(exception)));
            }
        }

        internal static byte[] GetEncodeArrayToPNG(Array inputArray, GraphicsFormat inputGraphicsFormat, uint inputUint, uint inputUint2, uint inputUint3) => ImageConversion.EncodeArrayToPNG(inputArray, inputGraphicsFormat, inputUint, inputUint2, inputUint3);

        internal static void WriteAllBytes(string inputText, byte[] inputByteArray) => File.WriteAllBytes(inputText, inputByteArray);

        internal static string GetMessage(Exception inputException) => inputException.Message;

        internal static string BuildCamRigText(string inputText, string inputText2) => inputText + inputText2;

        internal static void LogWarning(object inputInput) => Debug.LogWarning(inputInput);
    }

    private sealed class CamRigCoroutineState : IEnumerator<object>, IEnumerator, IDisposable
    {

        public  CamRig camRig;
        private int    selectedIndex;

        public CamRigCoroutineState(int inputIndex) => selectedIndex = inputIndex;

        public object Current { get; private set; }

        object IEnumerator.Current => Current;

        void IDisposable.Dispose() { }

        bool IEnumerator.MoveNext() => MoveNext();

        void IEnumerator.Reset() => throw CreateNotSupportedException();

        private bool MoveNext()
        {
            int    num    = selectedIndex;
            CamRig camRig = this.camRig;
            switch (num)
            {
                case 1:
                    selectedIndex = -1;
                    try
                    {
                        RenderTexture field                 = camRig.renderTexture2;
                        Texture2D     capturedTexture       = CreateTexture2D(GetWidth(field), GetHeight(field), (TextureFormat)3, false);
                        RenderTexture capturedRenderTexture = GetActive();
                        SetActive(field);
                        ReadPixels(capturedTexture, new Rect(0f, 0f, GetWidth(field), GetHeight(field)), 0, 0, false);
                        SetActive(capturedRenderTexture);
                        byte[]         byteArray        = GetRawTextureData(capturedTexture);
                        GraphicsFormat graphicsFormat   = GetGraphicsFormat(capturedTexture);
                        uint           identifierValue  = (uint)GetWidth(capturedTexture);
                        uint           identifierValue2 = (uint)GetHeight(capturedTexture);
                        Destroy(capturedTexture);
                        string displayText = camRig.displayText2;
                        if (GetIsNullOrEmpty(displayText))
                        {
                            CreateDirectory(SnapFolder);
                            displayText = Combine(SnapFolder, BuildCamRigText("snap_", DateTime.Now.ToString("yyyyMMdd_HHmmss_fff"), ".png"));
                        }

                        GetQueueUserWorkItem(inputInput =>
                                             {
                                                 try
                                                 {
                                                     CamRigCallbackState.WriteAllBytes(displayText, CamRigCallbackState.GetEncodeArrayToPNG(byteArray, graphicsFormat, identifierValue, identifierValue2, 0u));
                                                 }
                                                 catch (Exception exception4)
                                                 {
                                                     CamRigCallbackState.LogWarning(CamRigCallbackState.BuildCamRigText("Sentinel camera: could not save the snapshot: ", CamRigCallbackState.GetMessage(exception4)));
                                                 }
                                             });
                    }
                    catch (Exception exception3)
                    {
                        LogWarning(BuildCamRigText2("Sentinel camera: snapshot failed: ", GetMessage(exception3)));
                    }
                    finally
                    {
                        camRig.selectedIndex4 = 0;
                        camRig.displayText2   = null;
                    }

                    return false;

                default:
                    return false;

                case 0:
                    selectedIndex = -1;
                    Current       = CreateWaitForEndOfFrame();
                    selectedIndex = 1;

                    return true;
            }
        }

        internal static WaitForEndOfFrame CreateWaitForEndOfFrame() => new();

        internal static int GetWidth(Texture inputTexture) => inputTexture.width;

        internal static int GetHeight(Texture inputTexture) => inputTexture.height;

        internal static Texture2D CreateTexture2D(int inputIndex, int inputIndex2, TextureFormat inputTextureFormat, bool inputEnabled) => new(inputIndex, inputIndex2, inputTextureFormat, inputEnabled);

        internal static RenderTexture GetActive() => RenderTexture.active;

        internal static void SetActive(RenderTexture inputRenderTexture) => RenderTexture.active = inputRenderTexture;

        internal static void ReadPixels(Texture2D inputTexture2D, Rect inputRect, int inputIndex, int inputIndex2, bool inputEnabled) => inputTexture2D.ReadPixels(inputRect, inputIndex, inputIndex2, inputEnabled);

        internal static byte[] GetRawTextureData(Texture2D inputTexture2D) => inputTexture2D.GetRawTextureData();

        internal static GraphicsFormat GetGraphicsFormat(Texture inputTexture) => inputTexture.graphicsFormat;

        internal static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);

        internal static bool GetIsNullOrEmpty(string inputText) => string.IsNullOrEmpty(inputText);

        internal static DirectoryInfo CreateDirectory(string inputText) => Directory.CreateDirectory(inputText);

        internal static string BuildCamRigText(string inputText, string inputText2, string inputText3) => inputText + inputText2 + inputText3;

        internal static string Combine(string inputText, string inputText2) => Path.Combine(inputText, inputText2);

        internal static bool GetQueueUserWorkItem(WaitCallback inputWaitCallback) => ThreadPool.QueueUserWorkItem(inputWaitCallback);

        internal static string GetMessage(Exception inputException) => inputException.Message;

        internal static string BuildCamRigText2(string inputText, string inputText2) => inputText + inputText2;

        internal static void LogWarning(object inputInput) => Debug.LogWarning(inputInput);

        internal static NotSupportedException CreateNotSupportedException() => new();
    }
}