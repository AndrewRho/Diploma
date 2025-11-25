namespace Inpaint.DTO;

public class SampleCollection
{
    private const float SimilarityThreshold = 0.99f;
    private readonly List<Sample> _allSamples = new();
    private readonly List<Sample>?[,] _indexedSamples = new List<Sample>[256, 128];

    public void AddSample(Sample sample)
    {
        _allSamples.Add(sample);
        var meanIndex = (int)sample.Mean;
        var sigmaIndex = (int)sample.Sigma;

        var indexedList = _indexedSamples[meanIndex, sigmaIndex];
        
        if (indexedList == null)
        {
            indexedList = new List<Sample>();
            _indexedSamples[meanIndex, sigmaIndex] = indexedList;
        }
        
        indexedList.Add(sample);
    }

    public Sample? GetSimilar(Sample lookingFor, Corner avoidCorner)
    {
        var meanIndex = (int)lookingFor.Mean;
        var sigmaIndex = (int)lookingFor.Sigma;
        
        var thisGroup = _indexedSamples[meanIndex, sigmaIndex];
        if (thisGroup == null || thisGroup.Count == 0)
        {
            return null;
        }
        
        var maxSimilarity = 0f;
        Sample? best = null;
        foreach (var s in thisGroup)
        {
            var similarity = s.GetSimilarity(lookingFor, avoidCorner);
            if (similarity > maxSimilarity)
            {
                maxSimilarity = similarity;
                best = s;
            }

            if (maxSimilarity >= SimilarityThreshold)
            {
                return s;
            }
        }

        return best;
    }

}