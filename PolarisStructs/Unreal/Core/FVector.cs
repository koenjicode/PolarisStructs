namespace PolarisStructs.Unreal.Core;

/// <summary>Unreal's vector, three doubles since UE5. World positions are in centimetres with Z up.</summary>
[StructLayout(LayoutKind.Sequential)]
public struct FVector
{
    public double X;
    public double Y;
    public double Z;

    public readonly Vector3 ToVector3() => new((float)X, (float)Y, (float)Z);
}
