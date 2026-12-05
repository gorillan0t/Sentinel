using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;

internal sealed class CameraCaptureRecorder
{

    private volatile static CameraCaptureRecorder cameraCaptureRecorder;

    private readonly short[] audioRingBuffer;

    private readonly int audioSampleRate;

    private readonly long frameDurationTicks;

    private readonly int frameHeight;

    private readonly int frameRate;

    private readonly int frameWidth;

    private readonly Queue<(byte[] Data, long Time)> pendingItems = new();

    private readonly RenderTexture readbackRenderTexture;

    private readonly Stack<byte[]> recycledFrameBuffers = new();

    private readonly Stopwatch stopwatch = CreateStopwatch();

    private readonly object syncRoot = CreateObject();

    private int audioReadIndex;

    private volatile string failureMessage;

    private volatile bool finished;

    private long lastCapturedFrame;

    private int pendingReadbacks;

    private int queuedAudioSamples;

    private int renderedFrameCount;

    private volatile bool stopped;

    private bool stopRequested;

    private bool texturesReleased;

    public CameraCaptureRecorder(int requestedHeight, int requestedFrameRate)
    {
        frameHeight        = requestedHeight >= 1080 ? 1080 : 720;
        frameWidth         = frameHeight * 16 / 9;
        frameRate          = requestedFrameRate >= 60 ? 60 : 30;
        frameDurationTicks = 10000000L / frameRate;
        audioSampleRate    = GetOutputSampleRate() == 44100 ? 44100 : 48000;
        audioRingBuffer    = new short[audioSampleRate * 2 * 4];
        CreateDirectory(OutputFolderPath);
        OutputFilePath = Combine(OutputFolderPath, BuildCameraCaptureRecorderText("rec_", DateTime.Now.ToString("yyyyMMdd_HHmmss_fff"), ".mp4"));
        RenderTexture val = CreateRenderTexture(frameWidth, frameHeight, 24);
        SetName(val, "Sentinel camera recording");
        CurrentRenderTexture = val;
        Create(CurrentRenderTexture);
        RenderTexture val2 = CreateRenderTexture2(frameWidth, frameHeight, 0, (RenderTextureFormat)20, (RenderTextureReadWrite)2);
        SetName(val2, "Sentinel camera recording (upright)");
        readbackRenderTexture = val2;
        Create(readbackRenderTexture);
        AudioListener val3 = Object.FindFirstObjectByType<AudioListener>();
        if (AreDifferent(val3, null) && AreEqual(val3.GetComponent<CameraAudioTap>(), null))
        {
            GetGameObject(val3).AddComponent<CameraAudioTap>();
        }

        Start(stopwatch);
        cameraCaptureRecorder = this;
        Thread capturedThread = CreateThread(RunEncoder);
        SetIsBackground(capturedThread, true);
        SetName2(capturedThread, "Sentinel camera recorder");
        Start2(capturedThread);
    }

    public static CameraCaptureRecorder CurrentCameraCaptureRecorder => cameraCaptureRecorder;

    public static string OutputFolderPath => Combine(GetFolderPath(Environment.SpecialFolder.MyVideos), "Sentinel Camera");

    public RenderTexture CurrentRenderTexture { get; }

    public string OutputFilePath { get; }

    public float CurrentValue => (float)GetElapsed(stopwatch).TotalSeconds;

    public string FailureMessage => failureMessage;

    public bool IsAvailable => finished;

    public void CaptureFrame(RenderTexture sourceFrame)
    {
        if (stopped)
        {
            return;
        }

        if (renderedFrameCount++ > 0 && AreDifferent(sourceFrame, null))
        {
            SetBlit(CurrentRenderTexture, sourceFrame);
        }

        if (renderedFrameCount < 2)
        {
            return;
        }

        long num = (long)GetRound(GetElapsed(stopwatch).TotalSeconds * frameRate);
        if (num <= lastCapturedFrame)
        {
            return;
        }

        lastCapturedFrame = num;
        object field             = syncRoot;
        bool   capturedIsEnabled = false;
        try
        {
            SetEnter(field, ref capturedIsEnabled);
            if (pendingItems.Count + pendingReadbacks >= 12)
            {
                return;
            }
        }
        finally
        {
            if (capturedIsEnabled)
            {
                SetExit(field);
            }
        }

        SetBlit2(CurrentRenderTexture, readbackRenderTexture, new Vector2(1f, -1f), new Vector2(0f, 1f));
        long frameTimestamp = num * frameDurationTicks;
        pendingReadbacks++;
        try
        {
            GetRequest(readbackRenderTexture, 0, (TextureFormat)14, inputAsyncGPUReadbackRequest =>
                                                                    {
                                                                        OnFrameReadback(inputAsyncGPUReadbackRequest, frameTimestamp);
                                                                    });
        }
        catch
        {
            pendingReadbacks--;

            throw;
        }
    }

    private void OnFrameReadback(AsyncGPUReadbackRequest readback, long frameTimestamp)
    {
        try
        {
            if (stopped || readback.hasError)
            {
                return;
            }

            NativeArray<byte> data              = readback.GetData<byte>();
            object            field             = syncRoot;
            bool              capturedIsEnabled = false;
            byte[]            array;
            try
            {
                SetEnter(field, ref capturedIsEnabled);
                array = recycledFrameBuffers.Count > 0 ? recycledFrameBuffers.Pop() : null;
            }
            finally
            {
                if (capturedIsEnabled)
                {
                    SetExit(field);
                }
            }

            if (array == null || array.Length != data.Length)
            {
                array = new byte[data.Length];
            }

            data.CopyTo(array);
            field             = syncRoot;
            capturedIsEnabled = false;
            try
            {
                SetEnter(field, ref capturedIsEnabled);
                pendingItems.Enqueue((array, frameTimestamp));
                SetPulse(syncRoot);
            }
            finally
            {
                if (capturedIsEnabled)
                {
                    SetExit(field);
                }
            }
        }
        finally
        {
            pendingReadbacks--;
            if (stopRequested)
            {
                ReleaseTexturesWhenReady();
            }
        }
    }

    public void CaptureAudio(float[] audioSamples, int requestedHeight)
    {
        if (stopped || requestedHeight <= 0)
        {
            return;
        }

        int    num               = audioSamples.Length / requestedHeight;
        object field             = syncRoot;
        bool   capturedIsEnabled = false;
        try
        {
            SetEnter(field, ref capturedIsEnabled);
            for (int i = 0; i < num; i++)
            {
                float num2 = audioSamples[i * requestedHeight];
                QueueAudioSample(num2);
                QueueAudioSample(requestedHeight > 1 ? audioSamples[i * requestedHeight + 1] : num2);
            }
        }
        finally
        {
            if (capturedIsEnabled)
            {
                SetExit(field);
            }
        }
    }

    private void QueueAudioSample(float inputValue)
    {
        if (queuedAudioSamples == audioRingBuffer.Length)
        {
            audioReadIndex = (audioReadIndex + 1) % audioRingBuffer.Length;
            queuedAudioSamples--;
        }

        audioRingBuffer[(audioReadIndex + queuedAudioSamples) % audioRingBuffer.Length] = (short)(GetMax(-1f, GetMin(1f, inputValue)) * 32767f);
        queuedAudioSamples++;
    }

    public void StopRecording()
    {
        if (stopRequested)
        {
            return;
        }

        stopRequested = true;
        stopped       = true;
        if (cameraCaptureRecorder == this)
        {
            cameraCaptureRecorder = null;
        }

        Stop(stopwatch);
        object field             = syncRoot;
        bool   capturedIsEnabled = false;
        try
        {
            SetEnter(field, ref capturedIsEnabled);
            SetPulseAll(syncRoot);
        }
        finally
        {
            if (capturedIsEnabled)
            {
                SetExit(field);
            }
        }

        ReleaseTexturesWhenReady();
    }

    private void ReleaseTexturesWhenReady()
    {
        if (!texturesReleased && pendingReadbacks == 0)
        {
            texturesReleased = true;
            SetRelease(CurrentRenderTexture);
            Destroy(CurrentRenderTexture);
            SetRelease(readbackRenderTexture);
            Destroy(readbackRenderTexture);
        }
    }

    private void RunEncoder()
    {
        MediaFoundationEncoder @class = new();
        try
        {
            int capturedSelectedIndex = (frameHeight >= 1080 ? 16000000 : 8000000) / 2 * (frameRate > 30 ? 3 : 2);
            @class.UpdateMediaFoundationEncoderState(OutputFilePath, frameWidth, frameHeight, frameRate, capturedSelectedIndex, audioSampleRate);
            List<(byte[], long)> list = new();
            long                 num  = 0L;
            bool                 flag;
            do
            {
                short[] array             = null;
                object  field             = syncRoot;
                bool    capturedIsEnabled = false;
                try
                {
                    SetEnter(field, ref capturedIsEnabled);
                    if (pendingItems.Count == 0 && !stopped)
                    {
                        GetWait(syncRoot, 20);
                    }

                    while (pendingItems.Count > 0)
                    {
                        list.Add(pendingItems.Dequeue());
                    }

                    if (queuedAudioSamples > 0)
                    {
                        array = new short[queuedAudioSamples];
                        for (int i = 0; i < queuedAudioSamples; i++)
                        {
                            array[i] = audioRingBuffer[(audioReadIndex + i) % audioRingBuffer.Length];
                        }

                        queuedAudioSamples = 0;
                        audioReadIndex     = 0;
                    }

                    flag = stopped && pendingItems.Count == 0;
                }
                finally
                {
                    if (capturedIsEnabled)
                    {
                        SetExit(field);
                    }
                }

                foreach ((byte[], long) item in list)
                {
                    @class.UpdateMediaFoundationEncoderState3(item.Item1, item.Item2, frameDurationTicks);
                    field             = syncRoot;
                    capturedIsEnabled = false;
                    try
                    {
                        SetEnter(field, ref capturedIsEnabled);
                        recycledFrameBuffers.Push(item.Item1);
                    }
                    finally
                    {
                        if (capturedIsEnabled)
                        {
                            SetExit(field);
                        }
                    }
                }

                list.Clear();
                if (array != null)
                {
                    long num2 = array.Length                                         / 2;
                    @class.UpdateMediaFoundationEncoderState4(array, num * 10000000L / audioSampleRate, num2 * 10000000L / audioSampleRate);
                    num += num2;
                }
            } while (!flag);

            @class.UpdateMediaFoundationEncoderState6();
        }
        catch (Exception exception2)
        {
            failureMessage = GetMessage(exception2);
            stopped        = true;
            if (cameraCaptureRecorder == this)
            {
                cameraCaptureRecorder = null;
            }

            LogWarning(BuildCameraCaptureRecorderText2("Sentinel camera: recording failed: ", GetMessage(exception2)));
        }
        finally
        {
            @class.Dispose();
            finished = true;
        }
    }

    private static string GetFolderPath(Environment.SpecialFolder inputSpecialFolder) => Environment.GetFolderPath(inputSpecialFolder);

    private static string Combine(string inputText, string inputText2) => Path.Combine(inputText, inputText2);

    private static TimeSpan GetElapsed(Stopwatch inputStopwatch) => inputStopwatch.Elapsed;

    private static Stopwatch CreateStopwatch() => new();

    private static object CreateObject() => new();

    private static int GetOutputSampleRate() => AudioSettings.outputSampleRate;

    private static DirectoryInfo CreateDirectory(string inputText) => Directory.CreateDirectory(inputText);

    private static string BuildCameraCaptureRecorderText(string inputText, string inputText2, string inputText3) => inputText + inputText2 + inputText3;

    private static RenderTexture CreateRenderTexture(int requestedHeight, int requestedFrameRate, int inputIndex3) => new(requestedHeight, requestedFrameRate, inputIndex3);

    private static void SetName(Object inputUnityObject, string inputText) => inputUnityObject.name = inputText;

    private static bool Create(RenderTexture sourceFrame) => sourceFrame.Create();

    private static RenderTexture CreateRenderTexture2(int requestedHeight, int requestedFrameRate, int inputIndex3, RenderTextureFormat inputRenderTextureFormat, RenderTextureReadWrite inputRenderTextureReadWrite) => new(requestedHeight, requestedFrameRate, inputIndex3, inputRenderTextureFormat, inputRenderTextureReadWrite);

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static GameObject GetGameObject(Component inputComponent) => inputComponent.gameObject;

    private static void Start(Stopwatch inputStopwatch) => inputStopwatch.Start();

    private static Thread CreateThread(ThreadStart inputThreadStart) => new(inputThreadStart);

    private static void SetIsBackground(Thread inputThread, bool inputEnabled) => inputThread.IsBackground = inputEnabled;

    private static void SetName2(Thread inputThread, string inputText) => inputThread.Name = inputText;

    private static void Start2(Thread inputThread) => inputThread.Start();

    private static void SetBlit(Texture inputTexture, RenderTexture sourceFrame) => Graphics.Blit(inputTexture, sourceFrame);

    private static double GetRound(double inputValue) => Math.Round(inputValue);

    private static void SetEnter(object inputInput, ref bool inputEnabled) => Monitor.Enter(inputInput, ref inputEnabled);

    private static void SetExit(object inputInput) => Monitor.Exit(inputInput);

    private static void SetBlit2(Texture inputTexture, RenderTexture sourceFrame, Vector2 inputPosition, Vector2 inputPosition2) => Graphics.Blit(inputTexture, sourceFrame, inputPosition, inputPosition2);

    private static AsyncGPUReadbackRequest GetRequest(Texture inputTexture, int requestedHeight, TextureFormat inputTextureFormat, Action<AsyncGPUReadbackRequest> inputActionAsyncGPUReadbackRequest) => AsyncGPUReadback.Request(inputTexture, requestedHeight, inputTextureFormat, inputActionAsyncGPUReadbackRequest);

    private static void SetPulse(object inputInput) => Monitor.Pulse(inputInput);

    private static float GetMin(float inputValue, float inputValue2) => Math.Min(inputValue, inputValue2);

    private static float GetMax(float inputValue, float inputValue2) => Math.Max(inputValue, inputValue2);

    private static void Stop(Stopwatch inputStopwatch) => inputStopwatch.Stop();

    private static void SetPulseAll(object inputInput) => Monitor.PulseAll(inputInput);

    private static void SetRelease(RenderTexture sourceFrame) => sourceFrame.Release();

    private static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);

    private static bool GetWait(object inputInput, int requestedHeight) => Monitor.Wait(inputInput, requestedHeight);

    private static string GetMessage(Exception inputException) => inputException.Message;

    private static string BuildCameraCaptureRecorderText2(string inputText, string inputText2) => inputText + inputText2;

    private static void LogWarning(object inputInput) => Debug.LogWarning(inputInput);

    private sealed class CameraCaptureRecorderCallbackState
    {
        public CameraCaptureRecorder cameraCaptureRecorder;

        public long frameDurationTicks;

        internal void CaptureFrame(AsyncGPUReadbackRequest readback) => cameraCaptureRecorder.OnFrameReadback(readback, frameDurationTicks);
    }
}