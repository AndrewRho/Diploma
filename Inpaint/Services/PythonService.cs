using System.Diagnostics;
using Inpaint.Abstractions;

namespace Inpaint.Services;

public class PythonService : IPythonService
{
    private readonly IConfigService _configService;

    public PythonService(IConfigService configService)
    {
        _configService = configService;
    }

    public void ExecuteInpaintScript
    (
        IProcessLogger logger,
        string original,
        string mask,
        string result, 
        int width,
        int height,
        string prompt,
        string negativePrompt)
    {
        var config = _configService.LoadConfig();

        width -= width % 8;
        height -= height % 8;
        
        var args = $"--image=\"{original}\" --mask=\"{mask}\" --out=\"{result}\" --width={width} --height={height} --prompt=\"{prompt}\" --nprompt=\"{negativePrompt}\"";
        
        var psi = new ProcessStartInfo
        {
            FileName = config.PythonExe,
            Arguments = $"\"{config.InpaintScriptPath}\" {args}",

            UseShellExecute = false,   
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true    
        };

        using var process = new Process();
        process.StartInfo = psi;
        RunProcess(process, logger);
    }

    public void ExecuteAnalysisScript(IProcessLogger logger, string fileName)
    {
        var config = _configService.LoadConfig();
        var args = $"{fileName}";
        var psi = new ProcessStartInfo
        {
            FileName = config.PythonExe,
            Arguments = $"\"{config.BrisqueScriptPath}\" {args}",
            UseShellExecute = false,   
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true    
        };
        
        using var process = new Process();
        process.StartInfo = psi;
        RunProcess(process, logger);
    }

    private static void RunProcess(Process process, IProcessLogger logger)
    {
        process.OutputDataReceived += (_, e) =>
        {
            if (e.Data != null)
            {
                logger.LogInfo(e.Data);
            }
        };
        
        process.ErrorDataReceived += (_, e) =>
        {
            if (e.Data != null)
            {
                logger.LogError(e.Data);
            }
        };

        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();
        process.WaitForExit();
    }
}