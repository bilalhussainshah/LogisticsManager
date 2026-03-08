using System.Windows;
using Prism.Ioc;
using Prism.Unity;
using LogisticsManager.Views;

namespace LogisticsManager
{
    public partial class App : PrismApplication
    {
        protected override Window CreateShell()
        {
            return Container.Resolve<MainWindow>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
        }
    }
}