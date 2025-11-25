namespace Inpaint.Abstractions;

public interface IPythonService
{
    void ExecuteInpaintScript(
        IProcessLogger logger,
        string original,
        string mask,
        string result,
        int width,
        int height,
        string prompt,
        string negativePrompt);

    void ExecuteAnalysisScript(IProcessLogger logger, string fileName);
}