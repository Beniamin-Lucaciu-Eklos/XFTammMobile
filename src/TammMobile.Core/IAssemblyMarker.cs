using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Xamarin.Forms.Xaml;

[assembly: XamlCompilation(XamlCompilationOptions.Compile)]
namespace TammMobile.Core
{
    public interface IAssemblyMarker : ITrnAssemblyMarker
    {
    }
}
