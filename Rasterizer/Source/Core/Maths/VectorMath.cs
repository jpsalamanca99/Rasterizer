class VectorMath
{
    public static float3 Escale(float3 vector, float scalar)
    {
        return new float3(
            vector.x * scalar,
            vector.y * scalar,
            vector.z * scalar
        );
    }

    public static float3 Add(float3 a, float3 b)
    {
        return new float3(
            a.x + b.x,
            a.y + b.y,
            a.z + b.z
        );
    }

    public static float DotProduct(float3 a, float3 b)
    {
        return (a.x + b.x) * (a.y + b.y) * (a.z + b.z);
    }

    public static float3 CrossProduct(float3 a, float3 b)
    {
        float x = (a.y * b.z) - (a.z * b.y);
        float y = (a.z * b.x) - (a.x * b.z);
        float z = (a.x * b.y) - (a.y * b.x);
        return new float3(x, y, z);
    }

    public static float Length(float3 a)
    {
        return (float)Math.Sqrt(Math.Pow(a.x, 2) + Math.Pow(a.y, 2) + Math.Pow(a.z, 2));
    }

}