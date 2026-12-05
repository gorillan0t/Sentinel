using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

internal sealed class PracticeStrokeGraphic : MaskableGraphic
{

    public static readonly PracticeStrokeGraphicData struct21 = new(0.375f, 1f, 0f);

    public static readonly PracticeStrokeGraphicData struct212 = new(0.4f, 0.9f, 0f);

    public static readonly PracticeStrokeGraphicData struct213 = new(0.82f, 0.28f, 0f);

    public bool isEnabled;

    private readonly List<PracticeStrokeGraphicData2> items = new();

    private bool[] boolArray = new bool[0];

    private float[] floatArray = new float[0];

    private int[] intArray = new int[0];

    private int[] intArray2 = new int[0];

    public PracticeStrokeGraphicData struct214 = struct21;

    public PracticeStrokeGraphicData struct215 = struct213;

    private Color themeColor = Color.black;

    private Color themeColor2 = Color.black;

    public void RunEncoder(Vector3 inputPosition, Vector3 inputPosition2, Vector3 inputPosition3, Vector3 inputPosition4, Vector3 inputPosition5, Vector4 inputVector4, Vector4 inputVector42, Vector4 inputVector43, Vector4 inputVector44) =>
            items.Add(new PracticeStrokeGraphicData2
            {
                    worldPosition  = inputPosition,
                    worldPosition2 = inputPosition2,
                    worldPosition3 = inputPosition3,
                    worldPosition4 = inputPosition4,
                    worldPosition5 = (inputPosition + inputPosition2 + inputPosition3 + inputPosition4) * 0.25f,
                    worldPosition6 = inputPosition5,
                    vector4        = inputVector4,
                    vector42       = inputVector42,
                    vector43       = inputVector43,
                    vector44       = inputVector44,
            });

    public void UpdatePracticeStrokeGraphicState(Color inputColor, Color inputColor2)
    {
        if (!(inputColor == themeColor) || !(inputColor2 == themeColor2))
        {
            themeColor  = inputColor;
            themeColor2 = inputColor2;
            SetVerticesDirty(this);
        }
    }

    public void UpdatePracticeStrokeGraphicState2(Vector3 inputPosition)
    {
        Vector3 val   = GetInverseTransformPoint(GetTransform(this), inputPosition);
        int     count = items.Count;
        if (!isEnabled)
        {
            bool flag;
            if (flag = boolArray.Length != count)
            {
                boolArray = new bool[count];
            }

            for (int i = 0; i < count; i++)
            {
                bool flag2;
                if ((flag2 = Vector3.Dot(val - items[i].worldPosition5, items[i].worldPosition6) > 0f) != boolArray[i])
                {
                    boolArray[i] = flag2;
                    flag         = true;
                }
            }

            if (flag)
            {
                SetVerticesDirty(this);
            }

            return;
        }

        if (floatArray.Length != count)
        {
            floatArray = new float[count];
            intArray2  = new int[count];
            intArray   = new int[count];
            for (int j = 0; j < count; j++)
            {
                intArray[j] = j;
            }

            SetVerticesDirty(this);
        }

        for (int k = 0; k < count; k++)
        {
            intArray2[k] = k;
            float[] field = floatArray;
            int     num   = k;
            Vector3 val2  = val - items[k].worldPosition5;
            field[num] = 0f - val2.sqrMagnitude;
        }

        Array.Sort(floatArray, intArray2);
        for (int l = 0; l < count; l++)
        {
            if (intArray2[l] != intArray[l])
            {
                int[] field2 = intArray2;
                int[] field3 = intArray;
                intArray  = field2;
                intArray2 = field3;
                SetVerticesDirty(this);

                break;
            }
        }
    }

    protected override void OnPopulateMesh(VertexHelper inputVertexHelper)
    {
        Clear(inputVertexHelper);

        if (isEnabled && intArray.Length == items.Count)
        {
            foreach (int index in intArray)
            {
                UpdatePracticeStrokeGraphicState4(inputVertexHelper, items[index]);
            }

            return;
        }

        for (int j = 0; j < 2; j++)
        {
            for (int k = 0; k < items.Count; k++)
            {
                if ((k < boolArray.Length && boolArray[k]) == (j == 1))
                {
                    UpdatePracticeStrokeGraphicState4(inputVertexHelper, items[k]);
                }
            }
        }
    }

    private void UpdatePracticeStrokeGraphicState4(VertexHelper inputVertexHelper, PracticeStrokeGraphicData2 inputPracticeStrokeGraphicData2)
    {
        int num = GetCurrentVertCount(inputVertexHelper);
        AddVert(inputVertexHelper, inputPracticeStrokeGraphicData2.worldPosition,  LerpResult(inputPracticeStrokeGraphicData2.vector4),  Vector4.zero);
        AddVert(inputVertexHelper, inputPracticeStrokeGraphicData2.worldPosition2, LerpResult(inputPracticeStrokeGraphicData2.vector42), Vector4.zero);
        AddVert(inputVertexHelper, inputPracticeStrokeGraphicData2.worldPosition3, LerpResult(inputPracticeStrokeGraphicData2.vector43), Vector4.zero);
        AddVert(inputVertexHelper, inputPracticeStrokeGraphicData2.worldPosition4, LerpResult(inputPracticeStrokeGraphicData2.vector44), Vector4.zero);
        AddTriangle(inputVertexHelper, num, num + 1, num + 2);
        AddTriangle(inputVertexHelper, num, num + 2, num + 3);
    }

    private Color32 LerpResult(Vector4 inputVector4)
    {
        Color val = Color.Lerp(ComputePracticeStrokeGraphicValue(themeColor, struct214, inputVector4), ComputePracticeStrokeGraphicValue(themeColor2, struct215, inputVector4), inputVector4.w);
        val.a = 1f;

        return val;
    }

    private static Color ComputePracticeStrokeGraphicValue(Color inputColor, PracticeStrokeGraphicData inputPracticeStrokeGraphicData, Vector4 inputVector4)
    {
        float num  = (inputPracticeStrokeGraphicData.elapsedTime + inputPracticeStrokeGraphicData.elapsedTime2 * inputVector4.x) * inputVector4.z;
        float num2 = inputPracticeStrokeGraphicData.elapsedTime3                                                                 * inputVector4.y * inputVector4.z;

        return new Color(inputColor.r * num + num2, inputColor.g * num + num2, inputColor.b * num + num2, 1f);
    }

    private static void SetVerticesDirty(Graphic inputGraphic) => inputGraphic.SetVerticesDirty();

    private static Transform GetTransform(Component inputComponent) => inputComponent.transform;

    private static Vector3 GetInverseTransformPoint(Transform inputTransform, Vector3 inputPosition) => inputTransform.InverseTransformPoint(inputPosition);

    private static void Clear(VertexHelper inputVertexHelper) => inputVertexHelper.Clear();

    private static int GetCurrentVertCount(VertexHelper inputVertexHelper) => inputVertexHelper.currentVertCount;

    private static void AddVert(VertexHelper inputVertexHelper, Vector3 inputPosition, Color32 inputColor32, Vector4 inputVector4) => inputVertexHelper.AddVert(inputPosition, inputColor32, inputVector4);

    private static void AddTriangle(VertexHelper inputVertexHelper, int inputIndex, int inputIndex2, int inputIndex3) => inputVertexHelper.AddTriangle(inputIndex, inputIndex2, inputIndex3);

    public struct PracticeStrokeGraphicData(float inputValue, float inputValue2, float inputValue3)
    {
        public float elapsedTime = inputValue;

        public float elapsedTime2 = inputValue2;

        public float elapsedTime3 = inputValue3;
    }

    private struct PracticeStrokeGraphicData2
    {
        public Vector3 worldPosition;

        public Vector3 worldPosition2;

        public Vector3 worldPosition3;

        public Vector3 worldPosition4;

        public Vector3 worldPosition5;

        public Vector3 worldPosition6;

        public Vector4 vector4;

        public Vector4 vector42;

        public Vector4 vector43;

        public Vector4 vector44;
    }
}