using System.Windows;
using Inpaint.Abstractions;

namespace Inpaint;

public partial class ConfigWindow 
{
    private readonly IConfigService _configService;
    
    public ConfigWindow(IConfigService configService)
    {
        _configService = configService;
        InitializeComponent();
        MapToView();
    }

    private void MapToView()
    {
        var config = _configService.LoadConfig();

        TextBoxProcessed.Text = config.ProcessImageFolder;
        TextBoxBrisque.Text = config.BrisqueScriptPath;
        TextBoxFilter.Text = config.ImageFilter;
        TextBoxInitial.Text = config.InitialImageFolder;
        TextBoxMask.Text = config.MaskImageFolder;
        TextBoxPython.Text = config.PythonExe;
        TextBoxInpaint.Text = config.InpaintScriptPath;
    }

    private void MapToData()
    {
        var config = _configService.LoadConfig();

        config.ProcessImageFolder = TextBoxProcessed.Text;
        config.BrisqueScriptPath = TextBoxBrisque.Text;
        config.ImageFilter = TextBoxFilter.Text;
        config.InitialImageFolder = TextBoxInitial.Text;
        config.MaskImageFolder = TextBoxMask.Text;
        config.PythonExe = TextBoxPython.Text;
        config.InpaintScriptPath = TextBoxInpaint.Text;
        
        _configService.SaveConfig();
    }

    private void CancelClicked(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void OkClicked(object sender, RoutedEventArgs e)
    {
        MapToData();
        Close();
    }
}