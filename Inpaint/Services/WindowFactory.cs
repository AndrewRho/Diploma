using System.Windows;
using Inpaint.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Inpaint.Services;

public class WindowFactory : IWindowFactory
{
    private readonly IServiceProvider _serviceProvider;

    public WindowFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public T CreateWindow<T>() where T : Window 
    {
        return ActivatorUtilities.CreateInstance<T>(_serviceProvider);
    }
}