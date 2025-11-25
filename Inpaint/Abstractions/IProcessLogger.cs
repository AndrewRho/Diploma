namespace Inpaint.Abstractions;

public interface IProcessLogger
{
    void LogInfo( string message );
    void LogError( string message );
}