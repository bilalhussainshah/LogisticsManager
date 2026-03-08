using LogisticsManager.Models;
using System.Linq;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Windows;

namespace LogisticsManager.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        private readonly IRegionManager _regionManager;

        public DelegateCommand NavigateDashboardCommand { get; }
        public DelegateCommand NavigateProductsCommand { get; }

        public MainWindowViewModel(IRegionManager regionManager)
        {
            _regionManager = regionManager;

            NavigateDashboardCommand = new DelegateCommand(() =>
                _regionManager.RequestNavigate("MainRegion", "DashboardView"));

            NavigateProductsCommand = new DelegateCommand(() =>
                _regionManager.RequestNavigate("MainRegion", "ProductView"));

            using (var context = new LogisticsDbContext())
            {
                MessageBox.Show(context.Database.Connection.ConnectionString);

                    context.Customers.Add(new Customer
                    {
                        Name = "Test Customer",
                        City = "Milan",
                        CreatedDate = DateTime.Now
                    });

                    context.SaveChanges();
            }
        }

    }
}