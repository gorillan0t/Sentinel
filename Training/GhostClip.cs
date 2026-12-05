using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using UnityEngine;
using CompressionLevel = System.IO.Compression.CompressionLevel;
using Object = UnityEngine.Object;

namespace Training;

public sealed class GhostClip
{
    public const float Rate = 30f;

    private const int selectedIndex = 1196708935;

    private const int selectedIndex2 = 1;

    public readonly List<Vector3> BonePos = new();

    public readonly List<Quaternion> BoneRot = new();

    public readonly List<Vector3> Face = new();

    public readonly List<Quaternion> FaceRot = new();

    public readonly List<Vector3> Head = new();

    public readonly List<Quaternion> HeadRot = new();

    public readonly List<Vector3> Left = new();

    public readonly List<Vector3> Right = new();

    public readonly List<float> Scale = new();

    public readonly List<float> T = new();

    public int Bones;

    public GhostClip(int inputIndex) => Bones = inputIndex;

    public int Count => T.Count;

    public float Duration
    {
        get
        {
            if (T.Count <= 0)
            {
                return 0f;
            }

            return T[T.Count - 1];
        }
    }

    public void Capture(float time, GhostSource from)
    {
        T.Add(time);
        Head.Add(GetPosition(from.Head));
        HeadRot.Add(GetRotation(from.Head));
        Left.Add(AreDifferent(from.LeftHand,   null) ? GetPosition(from.LeftHand) : GetPosition(from.Head));
        Right.Add(AreDifferent(from.RightHand, null) ? GetPosition(from.RightHand) : GetPosition(from.Head));
        Face.Add(AreDifferent(from.Face,       null) ? GetPosition(from.Face) : GetPosition(from.Head));
        FaceRot.Add(AreDifferent(from.Face,    null) ? GetRotation(from.Face) : GetRotation(from.Head));
        Scale.Add(from.Scale);
        for (int i = 0; i < Bones; i++)
        {
            Transform capturedTargetTransform = i < from.Bones.Length ? from.Bones[i] : null;
            BonePos.Add(AreDifferent(capturedTargetTransform, null) ? GetPosition(capturedTargetTransform) : GetPosition(from.Head));
            BoneRot.Add(AreDifferent(capturedTargetTransform, null) ? GetRotation(capturedTargetTransform) : Quaternion.identity);
        }
    }

    public int Find(float time, out float blend)
    {
        blend = 0f;
        if (T.Count == 0)
        {
            return -1;
        }

        if (time <= T[0])
        {
            return 0;
        }

        if (time < T[T.Count - 1])
        {
            int num  = 0;
            int num2 = T.Count - 1;
            while (num2 - num > 1)
            {
                int num3 = (num + num2) / 2;
                if (T[num3] <= time)
                {
                    num = num3;
                }
                else
                {
                    num2 = num3;
                }
            }

            float num4 = T[num2] - T[num];
            blend = num4 > 1E-05f ? (time - T[num]) / num4 : 0f;

            return num;
        }

        return T.Count - 1;
    }

    public Vector3 HeadAt(float time)
    {
        int num = Find(time, out float blend);
        if (num < 0)
        {
            return Vector3.zero;
        }

        if (num + 1 >= Count)
        {
            return Head[num];
        }

        return Vector3.Lerp(Head[num], Head[num + 1], blend);
    }

    public GhostClip Copy()
    {
        GhostClip ghostClip = new(Bones);
        ghostClip.T.AddRange(T);
        ghostClip.Head.AddRange(Head);
        ghostClip.HeadRot.AddRange(HeadRot);
        ghostClip.Left.AddRange(Left);
        ghostClip.Right.AddRange(Right);
        ghostClip.Face.AddRange(Face);
        ghostClip.FaceRot.AddRange(FaceRot);
        ghostClip.Scale.AddRange(Scale);
        ghostClip.BonePos.AddRange(BonePos);
        ghostClip.BoneRot.AddRange(BoneRot);

        return ghostClip;
    }

    public bool Save(string path)
    {
        try
        {
            string     capturedDisplayText = BuildGhostClipText(path, ".tmp");
            FileStream fileStream          = Create(capturedDisplayText);
            try
            {
                GZipStream gZipStream = CreateGZipStream(fileStream, CompressionLevel.Fastest);
                try
                {
                    BinaryWriter binaryWriter = CreateBinaryWriter(gZipStream);
                    try
                    {
                        Write(binaryWriter, 1196708935);
                        Write(binaryWriter, 1);
                        Write(binaryWriter, Bones);
                        Write(binaryWriter, Count);
                        for (int i = 0; i < Count; i++)
                        {
                            Write2(binaryWriter, T[i]);
                            SetX(binaryWriter, Head[i]);
                            SetX2(binaryWriter, HeadRot[i]);
                            SetX(binaryWriter, Left[i]);
                            SetX(binaryWriter, Right[i]);
                            SetX(binaryWriter, Face[i]);
                            SetX2(binaryWriter, FaceRot[i]);
                            Write2(binaryWriter, Scale[i]);
                            for (int j = 0; j < Bones; j++)
                            {
                                SetX(binaryWriter, BonePos[i  * Bones + j]);
                                SetX2(binaryWriter, BoneRot[i * Bones + j]);
                            }
                        }
                    }
                    finally
                    {
                        if (binaryWriter != null)
                        {
                            Dispose(binaryWriter);
                        }
                    }
                }
                finally
                {
                    if (gZipStream != null)
                    {
                        Dispose(gZipStream);
                    }
                }
            }
            finally
            {
                if (fileStream != null)
                {
                    Dispose(fileStream);
                }
            }

            if (GetExists(path))
            {
                SetDelete(path);
            }

            Move(capturedDisplayText, path);

            return true;
        }
        catch (Exception exception2)
        {
            LogWarning(BuildGhostClipText2("Training: ghost could not save to ", path, ": ", GetMessage(exception2)));

            return false;
        }
    }

    public static GhostClip Load(string path)
    {
        if (!GetExists(path))
        {
            return null;
        }

        try
        {
            FileStream fileStream = OpenRead(path);
            try
            {
                GZipStream gZipStream = CreateGZipStream2(fileStream, CompressionMode.Decompress);
                try
                {
                    BinaryReader binaryReader = CreateBinaryReader(gZipStream);
                    try
                    {
                        if (ReadInt32(binaryReader) == 1196708935 && ReadInt32(binaryReader) == 1)
                        {
                            int num  = ReadInt32(binaryReader);
                            int num2 = ReadInt32(binaryReader);
                            if (num >= 0 && num <= 512 && num2 >= 0 && num2 <= 200000)
                            {
                                GhostClip ghostClip = new(num);
                                for (int i = 0; i < num2; i++)
                                {
                                    ghostClip.T.Add(ReadSingle(binaryReader));
                                    ghostClip.Head.Add(CreateVector3(binaryReader));
                                    ghostClip.HeadRot.Add(CreateQuaternion(binaryReader));
                                    ghostClip.Left.Add(CreateVector3(binaryReader));
                                    ghostClip.Right.Add(CreateVector3(binaryReader));
                                    ghostClip.Face.Add(CreateVector3(binaryReader));
                                    ghostClip.FaceRot.Add(CreateQuaternion(binaryReader));
                                    ghostClip.Scale.Add(ReadSingle(binaryReader));
                                    for (int j = 0; j < num; j++)
                                    {
                                        ghostClip.BonePos.Add(CreateVector3(binaryReader));
                                        ghostClip.BoneRot.Add(CreateQuaternion(binaryReader));
                                    }
                                }

                                return ghostClip;
                            }

                            return null;
                        }

                        return null;
                    }
                    finally
                    {
                        if (binaryReader != null)
                        {
                            Dispose(binaryReader);
                        }
                    }
                }
                finally
                {
                    if (gZipStream != null)
                    {
                        Dispose(gZipStream);
                    }
                }
            }
            finally
            {
                if (fileStream != null)
                {
                    Dispose(fileStream);
                }
            }
        }
        catch (Exception exception)
        {
            LogWarning(BuildGhostClipText2("Training: ghost ", path, " could not load: ", GetMessage(exception)));

            return null;
        }
    }

    private static void SetX(BinaryWriter inputBinaryWriter, Vector3 inputPosition)
    {
        Write2(inputBinaryWriter, inputPosition.x);
        Write2(inputBinaryWriter, inputPosition.y);
        Write2(inputBinaryWriter, inputPosition.z);
    }

    private static void SetX2(BinaryWriter inputBinaryWriter, Quaternion inputRotation)
    {
        Write2(inputBinaryWriter, inputRotation.x);
        Write2(inputBinaryWriter, inputRotation.y);
        Write2(inputBinaryWriter, inputRotation.z);
        Write2(inputBinaryWriter, inputRotation.w);
    }

    private static Vector3 CreateVector3(BinaryReader inputBinaryReader) => new(ReadSingle(inputBinaryReader), ReadSingle(inputBinaryReader), ReadSingle(inputBinaryReader));

    private static Quaternion CreateQuaternion(BinaryReader inputBinaryReader) => new(ReadSingle(inputBinaryReader), ReadSingle(inputBinaryReader), ReadSingle(inputBinaryReader), ReadSingle(inputBinaryReader));

    private static Vector3 GetPosition(Transform inputTransform) => inputTransform.position;

    private static Quaternion GetRotation(Transform inputTransform) => inputTransform.rotation;

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static string BuildGhostClipText(string inputText, string inputText2) => inputText + inputText2;

    private static FileStream Create(string inputText) => File.Create(inputText);

    private static GZipStream CreateGZipStream(Stream inputStream, CompressionLevel inputCompressionLevel) => new(inputStream, inputCompressionLevel);

    private static BinaryWriter CreateBinaryWriter(Stream inputStream) => new(inputStream);

    private static void Write(BinaryWriter inputBinaryWriter, int inputIndex) => inputBinaryWriter.Write(inputIndex);

    private static void Write2(BinaryWriter inputBinaryWriter, float inputValue) => inputBinaryWriter.Write(inputValue);

    private static void Dispose(IDisposable inputIDisposable) => inputIDisposable.Dispose();

    private static bool GetExists(string inputText) => File.Exists(inputText);

    private static void SetDelete(string inputText) => File.Delete(inputText);

    private static void Move(string inputText, string inputText2) => File.Move(inputText, inputText2);

    private static string GetMessage(Exception inputException) => inputException.Message;

    private static string BuildGhostClipText2(string inputText, string inputText2, string inputText3, string inputText4) => inputText + inputText2 + inputText3 + inputText4;

    private static void LogWarning(object inputInput) => Debug.LogWarning(inputInput);

    private static FileStream OpenRead(string inputText) => File.OpenRead(inputText);

    private static GZipStream CreateGZipStream2(Stream inputStream, CompressionMode inputCompressionMode) => new(inputStream, inputCompressionMode);

    private static BinaryReader CreateBinaryReader(Stream inputStream) => new(inputStream);

    private static int ReadInt32(BinaryReader inputBinaryReader) => inputBinaryReader.ReadInt32();

    private static float ReadSingle(BinaryReader inputBinaryReader) => inputBinaryReader.ReadSingle();
}