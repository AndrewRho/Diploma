using Inpaint.Abstractions;

namespace Inpaint;

public partial class ProcessLogWindow : IProcessLogger
{
    private string _lastLine = string.Empty;
    
    public ProcessLogWindow()
    {
        InitializeComponent();
    }

    public void LogInfo(string message)
    {
        Dispatcher.Invoke(() => Add(message));
    }

    public void LogError(string message)
    {
        Dispatcher.Invoke(() => Add(message));
    }

    public string GetLastLine()
    {
        return _lastLine;
    }

    private void Add(string message)
    {
        TextBoxLog.Text += message + Environment.NewLine;
        _lastLine = message;
    }
}