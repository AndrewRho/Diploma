using System.IO;
using System.Text;
using Inpaint.Abstractions;
using Inpaint.DTO;
using Newtonsoft.Json;

namespace Inpaint.Services;

public class ConfigService : IConfigService
{
    private InpaintConfig? _config;
    
    public InpaintConfig LoadConfig()
    {
        if (_config != null)
        {
            return _config;
        }
        
        var fileName = AppDomain.CurrentDomain.BaseDirectory + "config.json";
        if (!File.Exists(fileName))
        {
            _config = new InpaintConfig();
            return _config;
        }
        
        var json = File.ReadAllText(fileName, Encoding.UTF8);
        _config = JsonConvert.DeserializeObject<InpaintConfig>(json) ?? new InpaintConfig();
        return _config;
    }

    public void SaveConfig()
    {
        if (_config == null)
        {
            return;
        }
        
        var fileName = AppDomain.CurrentDomain.BaseDirectory + "config.json";
        var json = JsonConvert.SerializeObject(_config, Formatting.Indented);
        File.WriteAllText(fileName, json, Encoding.UTF8);
    }
}