using UnityEngine;

internal sealed class CameraAudioTap : MonoBehaviour
{
    private void OnAudioFilterRead(float[] data, int channels) => CameraCaptureRecorder.CurrentCameraCaptureRecorder?.CaptureAudio(data, channels);
}