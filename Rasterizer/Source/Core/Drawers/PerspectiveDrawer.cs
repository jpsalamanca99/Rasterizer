using static VectorMath;

class PerspectiveDrawer(int width, int height, RenderObject cube)
{
    public int width = width;
    public int height = height;
    public RenderObject cube = cube;

    public float3[,] Draw(Camera camera)
    {
        float3[,] image = new float3[width, height];
        float[,] depthMap = new float[width, height];
        for (int i = 0; i < depthMap.GetLength(0); i++)
        {
            for (int j = 0; j < depthMap.GetLength(1); j++)
            {
                depthMap[i, j] = float.PositiveInfinity;
            }
        }

        List<Triangle> faces = camera.ProjectObjectToPlane(cube);
        for (int i = 0; i < faces.Count; i++)
        {
            int minX = (int)faces[i].minCoordenates.x;
            int maxX = (int)faces[i].maxCoordenates.x;
            int minY = (int)faces[i].minCoordenates.y;
            int maxY = (int)faces[i].maxCoordenates.y;
            for (int y = minY; y < maxY; y++)
            {
                for (int x = minX; x < maxX; x++)
                {
                    if (CheckPointInFace(faces[i], new float3(x, y, 0), out float3 weights))
                    {
                        float3 depths = new(faces[i].pointA.z, faces[i].pointB.z, faces[i].pointC.z);
                        float pixelDepth = DotProduct(depths, weights);
                        if (pixelDepth < depthMap[x, y])
                        {
                            image[x, y] = faces[i].color;
                            depthMap[x, y] = pixelDepth;
                        }
                    }
                }
            }
        }
        return image;
    }

    // Check baricentric coordenates
    private static bool CheckPointInFace(Triangle face, float3 point, out float3 weights)
    {
        float3[] faceAsVectors = face.GetAsVectors();
        float3[] pointVectors = face.GetPointVectors(point);
        float3 ABxAP = CrossProduct(faceAsVectors[0], pointVectors[0]);
        float3 BCxBP = CrossProduct(faceAsVectors[1], pointVectors[1]);
        float3 CAxCP = CrossProduct(faceAsVectors[2], pointVectors[2]);
        float areaABP = Length(ABxAP);
        float areaBCP = Length(BCxBP);
        float areaCAP = Length(CAxCP);

        weights = GetPointWeights(areaABP, areaBCP, areaCAP);

        if (areaABP + areaBCP + areaCAP < 0) return false;
        if (ABxAP.z <= 0 && BCxBP.z <= 0 && CAxCP.z <= 0) return true;
        return false;
    }

    private static float3 GetPointWeights(float areaABP, float areaBCP, float areaCAP)
    {
        float normalizer = 1 / (areaABP + areaBCP + areaCAP);
        float weightA = areaABP * normalizer;
        float weightB = areaBCP * normalizer;
        float weightC = areaCAP * normalizer;

        return new float3(weightA, weightB, weightC);
    }
}
