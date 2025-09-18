using MauiBankingExercise.ViewModels;
using MauiBankingExercise.Models;
using Microsoft.Maui.Controls;

namespace MauiBankingExercise.Views;

public partial class CustomerDashBoardView : ContentPage
{
    private CustomerDashBoardViewModel _viewModel;

    // Parameterless constructor so Shell route activation works via reflection.
    public CustomerDashBoardView() : this(ServiceHelper.GetService<CustomerDashBoardViewModel>()) { }

    // DI-enabled constructor for manual resolution/testing.
    public CustomerDashBoardView(CustomerDashBoardViewModel vm)
    {
        InitializeComponent();
        _viewModel = vm;
        BindingContext = vm; // Provide ViewModel to XAML bindings
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
    }

    // Fallback tap handler (in case command binding fails in template on some platforms).
    private void OnAccountTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is Account account && BindingContext is CustomerDashBoardViewModel vm && vm.ViewTransactionsCommand.CanExecute(account))
        {
            vm.ViewTransactionsCommand.Execute(account);
        }
    }
}