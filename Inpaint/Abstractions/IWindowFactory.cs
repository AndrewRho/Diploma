using System.Windows;

namespace Inpaint.Abstractions;

public interface IWindowFactory
{
    T CreateWindow<T>() where T : Window;
}