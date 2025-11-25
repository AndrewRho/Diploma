namespace Inpaint.DTO;

public class ProcessingPlan
{
    public int ThreadNumber { get; }
    public int TargetX { get; }
    public int TargetY { get; }
    
    public Corner AvoidCorner { get; }
    
    public int SampleX { get; }
    public int SampleY { get; }

    public ProcessingPlan(int threadNumber, int targetX, int targetY, Corner avoidCorner, int sampleX, int sampleY)
    {
        ThreadNumber = threadNumber;
        TargetX = targetX;
        TargetY = targetY;
        AvoidCorner = avoidCorner;
        SampleX = sampleX;
        SampleY = sampleY;
    }
}