using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using MauiBankingExercise.Models;
using MauiBankingExercise.Interface;
using Microsoft.Maui.Controls;

namespace MauiBankingExercise.ViewModels
{
    /// <summary>
    /// ViewModel for the customer dashboard screen. Loads a single customer's profile
    /// and associated bank accounts once a customer id is supplied via Shell navigation.
    /// Exposes a command to navigate to the transaction history / processing screen for an account.
    /// </summary>
    [QueryProperty(nameof(CustomerId), "customerId")] // Enables receiving 'customerId' from Shell route query string
    public partial class CustomerDashBoardViewModel : BaseViewModel
    {
        private readonly IBankingService _bankingService;          // Gateway to the backend API
        private int _customerId;                                    // Backing field for selected customer id
        private Customer? _customer;                                // Loaded customer entity
        private ObservableCollection<Account> _accounts;            // Customer accounts (bindable)
        private bool _isLoading;                                    // Busy flag for UI state

        public CustomerDashBoardViewModel(IBankingService bankingService)
        {
            _bankingService = bankingService;
            _accounts = new ObservableCollection<Account>();
            ViewTransactionsCommand = new Command<Account>(OnViewTransactions); // Command bound from item template
        }

        /// <summary>
        /// Customer identifier passed from the previous page. Setting triggers data load.
        /// </summary>
        public int CustomerId
        {
            get => _customerId;
            set
            {
                if (SetProperty(ref _customerId, value))
                {
                    // Fire and forget – view model handles its own loading lifecycle.
                    _ = LoadCustomerDataAsync();
                }
            }
        }

        /// <summary>
        /// The loaded customer profile information.
        /// </summary>
        public Customer? Customer
        {
            get => _customer;
            set => SetProperty(ref _customer, value);
        }

        /// <summary>
        /// Accounts associated with the current customer.
        /// </summary>
        public ObservableCollection<Account> Accounts
        {
            get => _accounts;
            set => SetProperty(ref _accounts, value);
        }

        /// <summary>
        /// True while customer and account data are being retrieved.
        /// </summary>
        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        /// <summary>
        /// Command executed when an account row is tapped to view / process transactions.
        /// </summary>
        public ICommand ViewTransactionsCommand { get; }

        /// <summary>
        /// Retrieves the customer details and their accounts from the API service.
        /// Refreshes the bound observable collection so the UI updates automatically.
        /// </summary>
        private async Task LoadCustomerDataAsync()
        {
            if (CustomerId <= 0) return; // Ignore invalid navigation input
            IsLoading = true;
            try
            {
                Customer = await _bankingService.GetCustomerByIdAsync(CustomerId);
                if (Customer == null) return; // Could show a user friendly message here

                var accounts = await _bankingService.GetAccountsByCustomerIdAsync(CustomerId);
                Accounts.Clear();
                if (accounts != null)
                {
                    foreach (var account in accounts)
                    {
                        Accounts.Add(account);
                    }
                }
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// Navigates to the transaction screen for the selected account.
        /// </summary>
        private async void OnViewTransactions(Account account)
        {
            if (account == null) return;
            if (Shell.Current == null) return; // Navigation not available
            await Shell.Current.GoToAsync($"{nameof(Views.TransactionScreen)}?accountId={account.AccountId}");
        }
    }
}
