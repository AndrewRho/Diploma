using Inpaint.DTO;

namespace Inpaint.Abstractions;

public interface IConfigService
{
    InpaintConfig LoadConfig();
    void SaveConfig();
}