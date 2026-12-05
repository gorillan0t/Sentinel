using System;
using System.Runtime.InteropServices;

internal sealed class MediaFoundationEncoder : IDisposable
{

    private static readonly Guid guid = new("48eba18e-f8c9-4687-bf11-0a74c9f96a8f");

    private static readonly Guid guid2 = new("f7e34c9a-42e8-4714-b74b-cb29d72c35e5");

    private static readonly Guid guid3 = new("73646976-0000-0010-8000-00AA00389B71");

    private static readonly Guid guid4 = new("73647561-0000-0010-8000-00AA00389B71");

    private static readonly Guid guid5 = new("34363248-0000-0010-8000-00AA00389B71");

    private static readonly Guid guid6 = new("00000016-0000-0010-8000-00AA00389B71");

    private static readonly Guid guid7 = new("00001610-0000-0010-8000-00AA00389B71");

    private static readonly Guid guid8 = new("00000001-0000-0010-8000-00AA00389B71");

    private static readonly Guid guid9 = new("20332624-fb0d-4d9e-bd0d-cbf6786c102e");

    private static readonly Guid guid10 = new("e2724bb8-e676-4806-b4b2-a8d6efb44ccd");

    private static readonly Guid guid11 = new("1652c33d-d6b2-4012-b834-72030849a37d");

    private static readonly Guid guid12 = new("c459a2e8-3d2c-4e44-b132-fee5156c7bb0");

    private static readonly Guid guid13 = new("c6376a1e-8d0a-4027-be45-6d9a0ad39bb6");

    private static readonly Guid guid14 = new("644b4e48-1e02-4516-b0eb-c01ca9d49ac6");

    private static readonly Guid guid15 = new("ad76a80b-2d5c-4e0b-b375-64e520137036");

    private static readonly Guid guid16 = new("37e48bf5-645e-4c5b-89de-ada9e29b696a");

    private static readonly Guid guid17 = new("5faeeae7-0290-4c31-9e8a-c534f68d9dba");

    private static readonly Guid guid18 = new("1aab75c8-cfef-451c-ab95-ac034b8e1731");

    private static readonly Guid guid19 = new("322de230-9eeb-43bd-ab7a-ff412251541d");

    private static readonly Guid guid20 = new("f2deb57f-40fa-4764-aa33-ed4f2d1ff669");

    private static readonly Guid guid21 = new("a634a91c-822b-41b9-a494-4de4643612b0");

    private static readonly Guid guid22 = new("08b845d8-2b74-4afe-9d53-be16d2d5ae4f");

    private IntPtr intPtr;

    private bool isEnabled;

    private bool isEnabled2;

    private int selectedIndex = -1;

    private int selectedIndex2 = -1;

    void IDisposable.Dispose() => Dispose();

    public void UpdateMediaFoundationEncoderState(string inputText, int inputIndex, int inputIndex2, int inputIndex3, int inputIndex4, int inputIndex5, bool inputEnabled = true)
    {
        isEnabled2 = CoInitializeEx(IntPtr.Zero, 0) >= 0;
        SetToString(MFStartup(131184, 1), "start Media Foundation");
        isEnabled = true;
        Exception ex = null;
        (bool, bool)[] array = new (bool, bool)[4]
        {
                (true, true),
                (false, true),
                (true, false),
                (false, false),
        };

        for (int i = 0; i < array.Length; i++)
        {
            (bool, bool) tuple = array[i];
            (bool capturedBoolean, bool _) = tuple;
            bool item;
            if (!(item = tuple.Item2) || inputEnabled)
            {
                try
                {
                    UpdateMediaFoundationEncoderState2(inputText, inputIndex, inputIndex2, inputIndex3, inputIndex4, inputIndex5, capturedBoolean, item);

                    return;
                }
                catch (Exception ex2)
                {
                    ex = ex2;
                    SetZero(ref intPtr);
                    selectedIndex2 = -1;
                    selectedIndex  = -1;
                }
            }
        }

        throw ex ?? CreateException("couldn't create the video file");
    }

    private void UpdateMediaFoundationEncoderState2(string inputText, int inputIndex, int inputIndex2, int inputIndex3, int inputIndex4, int inputIndex5, bool inputEnabled, bool inputEnabled2)
    {
        SetToString(MFCreateAttributes(out IntPtr capturedIntPtr, 2), "make settings");
        try
        {
            UpdateMediaFoundationEncoderState7(capturedIntPtr, guid21, inputEnabled ? 1 : 0);
            UpdateMediaFoundationEncoderState7(capturedIntPtr, guid22, 1);
            SetToString(MFCreateSinkWriterFromURL(inputText, IntPtr.Zero, capturedIntPtr, out intPtr), "create the video file");
        }
        finally
        {
            SetZero(ref capturedIntPtr);
        }

        long   capturedTimestampTicks  = (long)inputIndex  << 32 | (uint)inputIndex2;
        long   capturedTimestampTicks2 = (long)inputIndex3 << 32 | 1L;
        long   capturedTimestampTicks3 = 4294967297L;
        IntPtr capturedIntPtr2         = ComputeMediaFoundationEncoderValue2(guid3, guid5);
        IntPtr capturedIntPtr3         = ComputeMediaFoundationEncoderValue2(guid3, guid6);
        try
        {
            UpdateMediaFoundationEncoderState7(capturedIntPtr2, guid9,  inputIndex4);
            UpdateMediaFoundationEncoderState7(capturedIntPtr2, guid15, 100);
            IntPtr[] array = new IntPtr[2] { capturedIntPtr2, capturedIntPtr3, };
            foreach (IntPtr videoMediaType in array)
            {
                UpdateMediaFoundationEncoderState7(videoMediaType, guid10, 2);
                UpdateMediaFoundationEncoderState8(videoMediaType, guid11, capturedTimestampTicks);
                UpdateMediaFoundationEncoderState8(videoMediaType, guid12, capturedTimestampTicks2);
                UpdateMediaFoundationEncoderState8(videoMediaType, guid13, capturedTimestampTicks3);
            }

            UpdateMediaFoundationEncoderState7(capturedIntPtr3, guid14, inputIndex * 4);
            selectedIndex = ComputeMediaFoundationEncoderValue(capturedIntPtr2, capturedIntPtr3);
        }
        finally
        {
            SetZero(ref capturedIntPtr2);
            SetZero(ref capturedIntPtr3);
        }

        if (inputEnabled2)
        {
            IntPtr capturedIntPtr4 = ComputeMediaFoundationEncoderValue2(guid4, guid7);
            IntPtr capturedIntPtr5 = ComputeMediaFoundationEncoderValue2(guid4, guid8);
            try
            {
                IntPtr[] array = new IntPtr[2] { capturedIntPtr4, capturedIntPtr5, };
                foreach (IntPtr audioMediaType in array)
                {
                    UpdateMediaFoundationEncoderState7(audioMediaType, guid20, 16);
                    UpdateMediaFoundationEncoderState7(audioMediaType, guid17, inputIndex5);
                    UpdateMediaFoundationEncoderState7(audioMediaType, guid16, 2);
                }

                UpdateMediaFoundationEncoderState7(capturedIntPtr4, guid18, 24000);
                UpdateMediaFoundationEncoderState7(capturedIntPtr5, guid19, 4);
                UpdateMediaFoundationEncoderState7(capturedIntPtr5, guid18, inputIndex5 * 4);
                selectedIndex2 = ComputeMediaFoundationEncoderValue(capturedIntPtr4, capturedIntPtr5);
            }
            finally
            {
                SetZero(ref capturedIntPtr4);
                SetZero(ref capturedIntPtr5);
            }
        }

        SetToString(GetDelegateForFunctionPointer<Delegate0>(intPtr, 5)(intPtr), "start writing");
    }

    private int ComputeMediaFoundationEncoderValue(IntPtr inputIntPtr, IntPtr inputIntPtr2)
    {
        SetToString(GetDelegateForFunctionPointer<Delegate6>(intPtr, 3)(intPtr, inputIntPtr, out int index),       "add a stream");
        SetToString(GetDelegateForFunctionPointer<Delegate7>(intPtr, 4)(intPtr, index, inputIntPtr2, IntPtr.Zero), "set up the encoder");

        return index;
    }

    public void UpdateMediaFoundationEncoderState3(byte[] inputByteArray, long inputTimestamp, long inputTimestamp2) => UpdateMediaFoundationEncoderState5(selectedIndex, inputByteArray, inputByteArray.Length, inputTimestamp, inputTimestamp2);

    public void UpdateMediaFoundationEncoderState4(short[] inputShortArray, long inputTimestamp, long inputTimestamp2)
    {
        if (selectedIndex2 >= 0)
        {
            byte[] array = new byte[inputShortArray.Length * 2];
            SetBlockCopy(inputShortArray, 0, array, 0, array.Length);
            UpdateMediaFoundationEncoderState5(selectedIndex2, array, array.Length, inputTimestamp, inputTimestamp2);
        }
    }

    private void UpdateMediaFoundationEncoderState5(int inputIndex, byte[] inputByteArray, int inputIndex2, long inputTimestamp, long inputTimestamp2)
    {
        if (!(intPtr == IntPtr.Zero) && inputIndex >= 0 && inputIndex2 > 0)
        {
            SetToString(MFCreateMemoryBuffer(inputIndex2, out IntPtr capturedIntPtr), "make a buffer");
            IntPtr capturedIntPtr2 = IntPtr.Zero;
            try
            {
                SetToString(GetDelegateForFunctionPointer<Delegate4>(capturedIntPtr, 3)(capturedIntPtr, out IntPtr data, out int _, out int _), "lock a buffer");
                SetCopy(inputByteArray, 0, data, inputIndex2);
                GetDelegateForFunctionPointer<Delegate0>(capturedIntPtr, 4)(capturedIntPtr);
                SetToString(GetDelegateForFunctionPointer<Delegate1>(capturedIntPtr, 6)(capturedIntPtr, inputIndex2),        "size a buffer");
                SetToString(MFCreateSample(out capturedIntPtr2),                                                             "make a sample");
                SetToString(GetDelegateForFunctionPointer<Delegate3>(capturedIntPtr2, 42)(capturedIntPtr2, capturedIntPtr),  "fill a sample");
                SetToString(GetDelegateForFunctionPointer<Delegate2>(capturedIntPtr2, 36)(capturedIntPtr2, inputTimestamp),  "time a sample");
                SetToString(GetDelegateForFunctionPointer<Delegate2>(capturedIntPtr2, 38)(capturedIntPtr2, inputTimestamp2), "time a sample");
                SetToString(GetDelegateForFunctionPointer<Delegate5>(intPtr, 6)(intPtr, inputIndex, capturedIntPtr2),        "write to the video file");
            }
            finally
            {
                SetZero(ref capturedIntPtr2);
                SetZero(ref capturedIntPtr);
            }
        }
    }

    public void UpdateMediaFoundationEncoderState6()
    {
        if (intPtr != IntPtr.Zero)
        {
            SetToString(GetDelegateForFunctionPointer<Delegate0>(intPtr, 11)(intPtr), "finish the video file");
        }
    }

    public void Dispose()
    {
        SetZero(ref intPtr);
        if (isEnabled)
        {
            MFShutdown();
        }

        isEnabled = false;
        if (isEnabled2)
        {
            CoUninitialize();
        }

        isEnabled2 = false;
    }

    private static IntPtr ComputeMediaFoundationEncoderValue2(Guid inputGuid, Guid inputGuid2)
    {
        SetToString(MFCreateMediaType(out IntPtr capturedIntPtr), "make a media type");
        UpdateMediaFoundationEncoderState9(capturedIntPtr, guid,  inputGuid);
        UpdateMediaFoundationEncoderState9(capturedIntPtr, guid2, inputGuid2);

        return capturedIntPtr;
    }

    private static void UpdateMediaFoundationEncoderState7(IntPtr inputIntPtr, Guid inputGuid, int inputIndex) => SetToString(GetDelegateForFunctionPointer<Delegate9>(inputIntPtr, 21)(inputIntPtr, ref inputGuid, inputIndex), "set an encoder option");

    private static void UpdateMediaFoundationEncoderState8(IntPtr inputIntPtr, Guid inputGuid, long inputTimestamp) => SetToString(GetDelegateForFunctionPointer<Delegate10>(inputIntPtr, 22)(inputIntPtr, ref inputGuid, inputTimestamp), "set an encoder option");

    private static void UpdateMediaFoundationEncoderState9(IntPtr inputIntPtr, Guid inputGuid, Guid inputGuid2) => SetToString(GetDelegateForFunctionPointer<Delegate8>(inputIntPtr, 24)(inputIntPtr, ref inputGuid, ref inputGuid2), "set an encoder option");

    private static void SetZero(ref IntPtr inputIntPtr)
    {
        if (!(inputIntPtr == IntPtr.Zero))
        {
            GetDelegateForFunctionPointer<Delegate0>(inputIntPtr, 2)(inputIntPtr);
            inputIntPtr = IntPtr.Zero;
        }
    }

    private static void SetToString(int inputIndex, string inputText)
    {
        if (inputIndex < 0)
        {
            throw CreateException(Concat(new string[5]
            {
                    "couldn't ",
                    inputText,
                    " (error 0x",
                    inputIndex.ToString("X8"),
                    ")",
            }));
        }
    }

    private static T GetDelegateForFunctionPointer<T>(IntPtr inputIntPtr, int inputIndex) where T : Delegate => Marshal.GetDelegateForFunctionPointer<T>(ReadIntPtr2(ReadIntPtr(inputIntPtr), inputIndex * IntPtr.Size));

    [DllImport("ole32.dll")]
    private static extern int CoInitializeEx(IntPtr inputIntPtr, int inputIndex);

    [DllImport("ole32.dll")]
    private static extern void CoUninitialize();

    [DllImport("mfplat.dll")]
    private static extern int MFStartup(int inputIndex, int inputIndex2);

    [DllImport("mfplat.dll")]
    private static extern int MFShutdown();

    [DllImport("mfplat.dll")]
    private static extern int MFCreateAttributes(out IntPtr inputIntPtr, int inputIndex);

    [DllImport("mfplat.dll")]
    private static extern int MFCreateMediaType(out IntPtr inputIntPtr);

    [DllImport("mfplat.dll")]
    private static extern int MFCreateSample(out IntPtr inputIntPtr);

    [DllImport("mfplat.dll")]
    private static extern int MFCreateMemoryBuffer(int inputIndex, out IntPtr inputIntPtr);

    [DllImport("mfreadwrite.dll", CharSet = CharSet.Unicode)]
    private static extern int MFCreateSinkWriterFromURL(string inputText, IntPtr inputIntPtr, IntPtr inputIntPtr2, out IntPtr inputIntPtr3);

    private static Exception CreateException(string inputText) => new(inputText);

    private static void SetBlockCopy(Array inputArray, int inputIndex, Array inputArray2, int inputIndex2, int inputIndex3) => Buffer.BlockCopy(inputArray, inputIndex, inputArray2, inputIndex2, inputIndex3);

    private static void SetCopy(byte[] inputByteArray, int inputIndex, IntPtr inputIntPtr, int inputIndex2) => Marshal.Copy(inputByteArray, inputIndex, inputIntPtr, inputIndex2);

    private static string Concat(string[] inputStringArray) => string.Concat(inputStringArray);

    private static IntPtr ReadIntPtr(IntPtr inputIntPtr) => Marshal.ReadIntPtr(inputIntPtr);

    private static IntPtr ReadIntPtr2(IntPtr inputIntPtr, int inputIndex) => Marshal.ReadIntPtr(inputIntPtr, inputIndex);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int Delegate0(IntPtr self);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int Delegate1(IntPtr self, int value);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int Delegate2(IntPtr self, long value);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int Delegate3(IntPtr self, IntPtr value);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int Delegate4(IntPtr self, out IntPtr data, out int max, out int current);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int Delegate5(IntPtr self, int stream, IntPtr sample);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int Delegate6(IntPtr self, IntPtr type, out int index);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int Delegate7(IntPtr self, int stream, IntPtr type, IntPtr parameters);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int Delegate8(IntPtr self, ref Guid key, ref Guid value);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int Delegate9(IntPtr self, ref Guid key, int value);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int Delegate10(IntPtr self, ref Guid key, long value);
}