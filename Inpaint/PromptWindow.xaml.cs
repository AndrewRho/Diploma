using System.Windows;
using Inpaint.Abstractions;

namespace Inpaint;

public partial class PromptWindow
{
    private readonly IConfigService _configService;
    
    public PromptWindow(IConfigService configService)
    {
        _configService = configService;
        InitializeComponent();
        var config = configService.LoadConfig();
        TextBoxPositive.Text = config.Prompt;
        TextBoxNegative.Text = config.NegativePrompt;
    }

    private void OkClicked(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        var config = _configService.LoadConfig();
        config.Prompt = TextBoxPositive.Text;
        config.NegativePrompt = TextBoxNegative.Text;
        Close();
    }

    private void CancelClicked(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}