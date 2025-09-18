using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiBankingExercise.Interface;
using MauiBankingExercise.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace MauiBankingExercise.ViewModels
{
    /// <summary>
    /// ViewModel backing the initial customer selection screen.
    /// Responsible for retrieving the list of customers from the API
    /// and exposing them (with loading / error state) for the UI to display.
    /// </summary>
    public partial class CustomerSelectionScreenViewModel : BaseViewModel
    {
        private readonly IBankingService _bankingApiService; // Abstraction over the API layer – keeps VM testable

        // The CommunityToolkit [ObservableProperty] attribute generates a public property
        // with change notification for each backing field below.
        [ObservableProperty]
        private bool isLoading;               // True while data is being retrieved

        [ObservableProperty]
        private ObservableCollection<Customer> customers; // Bindable collection of customers for the UI

        [ObservableProperty]
        private string errorMessage;          // Non-empty when an error occurred

        public CustomerSelectionScreenViewModel(IBankingService bankingApiService)
        {
            _bankingApiService = bankingApiService ?? throw new ArgumentNullException(nameof(bankingApiService));
            customers = new ObservableCollection<Customer>();
            errorMessage = string.Empty;
        }

        /// <summary>
        /// Loads all customers from the API and populates the observable collection.
        /// Guarded against concurrent execution and updates UI state flags.
        /// </summary>
        [RelayCommand]
        public async Task LoadCustomersAsync()
        {
            if (IsLoading) return; // Prevent duplicate triggers
            IsLoading = true;
            ErrorMessage = string.Empty;

            try
            {
                var customerList = await _bankingApiService.GetAllCustomersAsync();

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Customers.Clear();
                    if (customerList != null && customerList.Any())
                    {
                        foreach (var customer in customerList)
                        {
                            Customers.Add(customer);
                        }
                    }
                    else
                    {
                        ErrorMessage = "No customers found.";
                    }
                });
            }
            catch (Exception ex)
            {
                // Keep a concise user-facing message – detailed diagnostics are intentionally avoided per request.
                ErrorMessage = "Failed to load customers.";
                // (Optional) Could log to an external telemetry solution here.
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// Navigates to the dashboard for the selected customer.
        /// </summary>
        /// <param name="customer">The selected customer row from the UI.</param>
        [RelayCommand]
        private async Task SelectCustomer(Customer customer)
        {
            if (customer == null) return;
            if (Shell.Current == null) return; // Shell not ready – cannot navigate

            var route = $"{nameof(MauiBankingExercise.Views.CustomerDashBoardView)}?customerId={customer.CustomerId}";
            await Shell.Current.GoToAsync(route);
        }
    }
}