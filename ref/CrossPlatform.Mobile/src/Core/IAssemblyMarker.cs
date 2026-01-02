using System.Runtime.CompilerServices;
using Terranova.CrossPlatform.Core.Abstractions;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

[assembly: XamlCompilation(XamlCompilationOptions.Compile)]
[assembly: ExportFont("MaterialSymbolsOutlined.ttf", Alias = "MaterialIcons")]
namespace Terranova.CrossPlatform.Mobile.Core
{
    public interface IAssemblyMarker : ITrnAssemblyMarker
    {
    }
}
