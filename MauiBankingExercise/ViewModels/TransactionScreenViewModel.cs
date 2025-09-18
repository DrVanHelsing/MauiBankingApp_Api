using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using MauiBankingExercise.Models;
using MauiBankingExercise.Interface;
using Microsoft.Maui.Controls;
using System.Diagnostics;

namespace MauiBankingExercise.ViewModels
{
    /// <summary>
    /// ViewModel backing the transaction screen for a specific account.
    /// This ViewModel follows the MVVM pattern and handles:
    /// - Loading account summary and transaction history
    /// - Validating user input for new transactions
    /// - Submitting deposit/withdrawal operations to the API
    /// - Managing UI state (loading indicators, error messages)
    /// </summary>
    [QueryProperty(nameof(AccountId), "accountId")] // Enables Shell routing to supply accountId parameter
    public class TransactionScreenViewModel : BaseViewModel
    {
        #region Private Fields

        /// <summary>
        /// Injected service for making API calls to the banking backend
        /// </summary>
        private readonly IBankingService _bankingApiService;

        /// <summary>
        /// The ID of the account being viewed/managed. Set via navigation parameter.
        /// </summary>
        private int _accountId;

        /// <summary>
        /// The loaded account entity containing balance, account number, etc.
        /// Null until data is loaded from the API.
        /// </summary>
        private Account? _account;

        /// <summary>
        /// Observable collection of transactions for data binding to UI lists.
        /// Updates automatically trigger UI refresh when items are added/removed.
        /// </summary>
        private ObservableCollection<Transaction> _transactions;

        /// <summary>
        /// Flag indicating whether an async operation is in progress.
        /// Used to show/hide loading indicators and disable UI controls.
        /// </summary>
        private bool _isLoading;

        /// <summary>
        /// User-entered transaction amount as a string.
        /// Kept as string to allow for easy two-way binding and validation feedback.
        /// </summary>
        private string? _transactionAmount;

        /// <summary>
        /// Currently selected transaction type ("Deposit" or "Withdrawal").
        /// Bound to Picker control selection.
        /// </summary>
        private string? _selectedTransactionType;

        /// <summary>
        /// Static list of available transaction types for Picker data source.
        /// </summary>
        private List<string> _transactionTypes;

        /// <summary>
        /// Error message to display to user when validation or API calls fail.
        /// Bound to Label in UI to show user-friendly error feedback.
        /// </summary>
        private string? _formError;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the TransactionScreenViewModel.
        /// Sets up initial state and command bindings.
        /// </summary>
        /// <param name="bankingApiService">Injected service for API communication</param>
        public TransactionScreenViewModel(IBankingService bankingApiService)
        {
            // Store the injected service for later use
            _bankingApiService = bankingApiService;
            
            // Initialize collections and data
            _transactions = new ObservableCollection<Transaction>();
            _transactionTypes = new List<string> { "Deposit", "Withdrawal" };
            
            // Set up command bindings with validation
            // SubmitTransactionCommand: Executes OnSubmitTransaction, enabled based on CanSubmitTransaction
            SubmitTransactionCommand = new Command(OnSubmitTransaction, CanSubmitTransaction);
            
            // ValidateAmountCommand: Forces re-evaluation of submit button state when amount changes
            ValidateAmountCommand = new Command(_ => ((Command)SubmitTransactionCommand).ChangeCanExecute());
        }

        #endregion

        #region Public Properties

        /// <summary>
        /// Account identifier passed via navigation routing.
        /// When set, automatically triggers loading of account data.
        /// This property is populated by Shell navigation via [QueryProperty] attribute.
        /// </summary>
        public int AccountId
        {
            get => _accountId;
            set 
            { 
                // Use SetProperty for INotifyPropertyChanged support
                // Fire-and-forget the async loading operation if value actually changed
                if (SetProperty(ref _accountId, value)) 
                    _ = LoadAccountDataAsync(); 
            }
        }

        /// <summary>
        /// Loaded account summary containing balance, account number, etc.
        /// Bound to UI elements to display account information.
        /// </summary>
        public Account? Account 
        { 
            get => _account; 
            set => SetProperty(ref _account, value); 
        }

        /// <summary>
        /// Recent transactions for the account.
        /// ObservableCollection automatically notifies UI when items are added/removed.
        /// Bound to CollectionView or ListView for displaying transaction history.
        /// </summary>
        public ObservableCollection<Transaction> Transactions 
        { 
            get => _transactions; 
            set => SetProperty(ref _transactions, value); 
        }

        /// <summary>
        /// Static list of transaction types for Picker control.
        /// Contains "Deposit" and "Withdrawal" options.
        /// </summary>
        public List<string> TransactionTypes 
        { 
            get => _transactionTypes; 
            set => SetProperty(ref _transactionTypes, value); 
        }

        /// <summary>
        /// Currently selected transaction type from the UI Picker.
        /// When changed, clears any previous errors and re-validates the submit button.
        /// </summary>
        public string? SelectedTransactionType
        {
            get => _selectedTransactionType;
            set 
            { 
                if (SetProperty(ref _selectedTransactionType, value)) 
                {
                    // Clear any previous validation errors when user changes selection
                    FormError = null;
                    
                    // Re-evaluate whether the submit button should be enabled
                    ((Command)SubmitTransactionCommand).ChangeCanExecute(); 
                }
            }
        }

        /// <summary>
        /// Raw user input for transaction amount.
        /// Kept as string to maintain exactly what user typed until validation.
        /// When changed, clears errors and re-validates submit button availability.
        /// </summary>
        public string? TransactionAmount
        {
            get => _transactionAmount;
            set 
            { 
                if (SetProperty(ref _transactionAmount, value)) 
                {
                    // Clear any previous validation errors when user types
                    FormError = null;
                    
                    // Re-evaluate submit button enabled state
                    ((Command)SubmitTransactionCommand).ChangeCanExecute(); 
                }
            }
        }

        /// <summary>
        /// User-visible validation or processing error message.
        /// Displayed in UI to provide feedback when operations fail.
        /// Automatically cleared when user changes form inputs.
        /// </summary>
        public string? FormError 
        { 
            get => _formError; 
            set => SetProperty(ref _formError, value); 
        }

        /// <summary>
        /// Indicates whether an async operation is in progress.
        /// Used to drive ActivityIndicator visibility and disable form submission.
        /// When changed, re-evaluates submit button availability.
        /// </summary>
        public bool IsLoading
        {
            get => _isLoading;
            set 
            { 
                if (SetProperty(ref _isLoading, value)) 
                    // Disable submit button while loading
                    ((Command)SubmitTransactionCommand).ChangeCanExecute(); 
            }
        }

        #endregion

        #region Commands

        /// <summary>
        /// Command bound to the submit/process transaction button.
        /// Performs validation and submits the transaction to the API.
        /// Enabled/disabled based on form validation state.
        /// </summary>
        public ICommand SubmitTransactionCommand { get; }

        /// <summary>
        /// Auxiliary command to force re-evaluation of submit button state.
        /// Typically triggered by text change events on amount Entry field.
        /// </summary>
        public ICommand ValidateAmountCommand { get; }

        #endregion

        #region Private Methods

        /// <summary>
        /// Loads account summary and transaction history for the active AccountId.
        /// Called automatically when AccountId changes via navigation.
        /// Handles API errors gracefully and updates UI state.
        /// </summary>
        private async Task LoadAccountDataAsync()
        {
            // Validate we have a valid account ID before making API calls
            if (AccountId <= 0) return;
            
            // Show loading indicator to user
            IsLoading = true;
            
            try
            {
                // Load account details from API
                Account = await _bankingApiService.GetAccountByIdAsync(AccountId);
                
                // Load recent transactions for this account
                var transactions = await _bankingApiService.GetTransactionsByAccountIdAsync(AccountId);
                
                // Update the observable collection (triggers UI refresh)
                Transactions.Clear();
                foreach (var t in transactions) 
                    Transactions.Add(t);
            }
            catch (Exception ex)
            {
                // Log the detailed error for debugging
                Debug.WriteLine($"Error loading account data: {ex.Message}");
                
                // Show user-friendly error message
                FormError = "Failed to load account data. Please try again.";
            }
            finally 
            { 
                // Always hide loading indicator, regardless of success/failure
                IsLoading = false; 
            }
        }

        /// <summary>
        /// Determines if the transaction form is currently valid for submission.
        /// Used by SubmitTransactionCommand to enable/disable the submit button.
        /// Checks all required fields and validates business rules.
        /// </summary>
        /// <returns>True if form is valid and can be submitted</returns>
        private bool CanSubmitTransaction()
        {
            // Can't submit while an operation is in progress
            if (IsLoading) return false;
            
            // Must have selected a transaction type (Deposit or Withdrawal)
            if (string.IsNullOrWhiteSpace(SelectedTransactionType)) return false;
            
            // Must have entered an amount
            if (string.IsNullOrWhiteSpace(TransactionAmount)) return false;
            
            // Amount must be a valid positive decimal number
            if (!decimal.TryParse(TransactionAmount, out var amount) || amount <= 0) return false;
            
            // Must have successfully loaded account information
            if (Account == null) return false;
            
            // All validation passed
            return true;
        }

        /// <summary>
        /// Validates and submits a new transaction (deposit or withdrawal).
        /// Performs comprehensive validation, calls API, and handles the response.
        /// On success: refreshes data, clears form, and shows success message.
        /// On failure: displays appropriate error message to user.
        /// </summary>
        private async void OnSubmitTransaction()
        {
            try
            {
                // Clear any previous errors
                FormError = null;
                
                #region Input Validation
                
                // Validate amount is a positive decimal
                if (!decimal.TryParse(TransactionAmount, out var amount) || amount <= 0)
                {
                    FormError = "Please enter a valid amount greater than zero";
                    return;
                }

                // Ensure transaction type is selected
                if (string.IsNullOrWhiteSpace(SelectedTransactionType))
                {
                    FormError = "Please select a transaction type";
                    return;
                }

                // Ensure account data is loaded
                if (Account == null)
                {
                    FormError = "Account information not available";
                    return;
                }

                #endregion

                #region Withdrawal-Specific Validation
                
                // Additional validation for withdrawal transactions
                if (SelectedTransactionType.Equals("Withdrawal", StringComparison.OrdinalIgnoreCase))
                {
                    // Client-side balance check
                    if (amount > Account.AccountBalance)
                    {
                        FormError = $"Insufficient balance. Available: {Account.AccountBalance:C}";
                        return;
                    }
                    
                    // Server-side validation (handles concurrent transactions, holds, etc.)
                    Debug.WriteLine($"Validating withdrawal: Account={AccountId}, Amount={amount}");
                    var isValid = await _bankingApiService.ValidateWithdrawalAsync(AccountId, amount);
                    Debug.WriteLine($"Withdrawal validation result: {isValid}");
                    
                    if (!isValid)
                    {
                        FormError = "Insufficient balance for withdrawal";
                        return;
                    }
                }

                #endregion

                #region Transaction Submission
                
                // Show loading indicator during API call
                IsLoading = true;
                
                // Submit the transaction to the API
                Debug.WriteLine($"Attempting to create transaction: Account={AccountId}, Amount={amount}, Type={SelectedTransactionType}");
                var success = await _bankingApiService.CreateTransactionAsync(AccountId, amount, SelectedTransactionType);
                Debug.WriteLine($"Transaction creation result: {success}");
                
                if (success)
                {
                    Debug.WriteLine("Transaction successful, refreshing data...");
                    
                    // Reload account data to get updated balance and transaction list
                    await LoadAccountDataAsync();
                    
                    // Clear the form for next transaction
                    TransactionAmount = string.Empty;
                    SelectedTransactionType = null;
                    
                    // Show success confirmation to user
                    Debug.WriteLine("Displaying success alert...");
                    await Application.Current.MainPage.DisplayAlert("Success", "Transaction processed successfully", "OK");
                }
                else
                {
                    // Transaction failed - show error message
                    FormError = "Transaction failed. Please check your connection and try again.";
                    Debug.WriteLine("Transaction failed - setting error message");
                }

                #endregion
            }
            catch (Exception ex)
            {
                // Handle any unexpected errors (network issues, API errors, etc.)
                Debug.WriteLine($"Transaction error: {ex}");
                FormError = $"Error: {ex.Message}";
            }
            finally 
            { 
                // Always hide loading indicator when operation completes
                IsLoading = false;
                Debug.WriteLine("Transaction process completed, loading set to false");
            }
        }

        #endregion
    }
}
