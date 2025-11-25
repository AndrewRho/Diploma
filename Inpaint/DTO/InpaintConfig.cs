using Inpaint.JTO;

namespace Inpaint.DTO;

public class InpaintConfig
{
    public string ProcessImageFolder { get; set; } = string.Empty;
    public string MaskImageFolder { get; set; } = string.Empty;
    public string InitialImageFolder { get; set; } = string.Empty;
    public string ImageFilter { get; set; } = string.Empty;
    
    public string LastFileName { get; set; } = string.Empty;
    
    public AreaJson[] LastAreas { get; set; } = [];

    public string PythonExe { get; set; } = string.Empty;
    public string InpaintScriptPath { get; set; } = string.Empty;
    public string BrisqueScriptPath { get; set; } = string.Empty;

    public string Prompt { get; set; } = string.Empty;
    public string NegativePrompt { get; set; } = string.Empty;
}