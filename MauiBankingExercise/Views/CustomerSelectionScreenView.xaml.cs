using MauiBankingExercise.Models;
using MauiBankingExercise.ViewModels;

namespace MauiBankingExercise.Views;

public partial class CustomerSelectionScreenView : ContentPage
{
    public CustomerSelectionScreenView(CustomerSelectionScreenViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm; // Attach supplied ViewModel instance
    }

    // Automatically load customers when the page becomes visible.
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is CustomerSelectionScreenViewModel vm)
        {
            await vm.LoadCustomersAsync();
        }
    }

    // Fallback click handler for the Open button (template safety net if command binding fails).
    private void OnOpenClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is Customer customer && BindingContext is CustomerSelectionScreenViewModel vm && vm.SelectCustomerCommand.CanExecute(customer))
        {
            vm.SelectCustomerCommand.Execute(customer);
        }
    }
}