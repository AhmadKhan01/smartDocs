namespace SmartDocs.Application.Services;

public static class CosineSimilarity
{
    public static double Calculate(float[] first, float[] second)
    {
        double dotProduct = 0;
        double firstLength = 0;
        double secondLength = 0;

        for (int i = 0; i < first.Length; i++)
        {
            dotProduct += first[i] * second[i];
            firstLength += first[i] * first[i];
            secondLength += second[i] * second[i];
        }

        if (firstLength == 0 || secondLength == 0)
        {
            return 0;
        }

        return dotProduct / (Math.Sqrt(firstLength) * Math.Sqrt(secondLength));
    }
}