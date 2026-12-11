using System;
using System.Windows;
using TwinCatAdsTool.Gui.ViewModels;
using Wpf.Ui.Abstractions;

namespace TwinCatAdsTool.Gui.Views.Pages
{
    /// <summary>
    /// Hands the navigation view its pages with the matching view model already attached.
    ///
    /// The view models are the ones the kernel built and initialised at startup; letting the
    /// navigation view construct them itself would produce a second, uninitialised set that never
    /// talks to the plc.
    /// </summary>
    public class NavigationPageProvider : INavigationViewPageProvider
    {
        private readonly TabsViewModel tabs;

        private ExplorePage explorePage;

        public NavigationPageProvider(TabsViewModel tabs)
        {
            this.tabs = tabs ?? throw new ArgumentNullException(nameof(tabs));
        }

        public object GetPage(Type pageType)
        {
            if (pageType == typeof(BackupPage))
            {
                return WithDataContext(new BackupPage(), tabs.BackupViewModel);
            }

            if (pageType == typeof(RestorePage))
            {
                return WithDataContext(new RestorePage(), tabs.RestoreViewModel);
            }

            if (pageType == typeof(ComparePage))
            {
                return WithDataContext(new ComparePage(), tabs.CompareViewModel);
            }

            if (pageType == typeof(ExplorePage))
            {
                // Built once and handed back on every visit. The page holds the scope, and the scope's
                // plot model belongs to one plot view for as long as that view lives: a second page
                // would bring a second plot view onto the same model, and oxyplot throws when it
                // binds. The old view is not released on leaving the page, nor when the scope has
                // been moved into a window of its own, so reusing the page is what keeps it one.
                return explorePage ??= (ExplorePage)WithDataContext(new ExplorePage(), tabs.ExploreViewModel);
            }

            // The help holds no state and talks to no plc, so it is the one page with no view model.
            return pageType == typeof(HelpPage) ? new HelpPage() : null;
        }

        private static FrameworkElement WithDataContext(FrameworkElement page, object dataContext)
        {
            page.DataContext = dataContext;
            return page;
        }
    }
}
