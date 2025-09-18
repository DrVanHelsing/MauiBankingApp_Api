using MauiBankingExercise.ViewModels;

namespace MauiBankingExercise.Views;

public partial class TransactionScreen : ContentPage
{
    public TransactionScreen(TransactionScreenViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm; // Provide ViewModel to XAML page
    }

    // Fallback click handler for the submit button – executes the command manually
    // in scenarios where command binding might not trigger (edge template issues).
    private void OnSubmitClicked(object sender, EventArgs e)
    {
        if (BindingContext is TransactionScreenViewModel vm && vm.SubmitTransactionCommand.CanExecute(null))
        {
            vm.SubmitTransactionCommand.Execute(null);
        }
    }

    private void Entry_Completed(object sender, EventArgs e)
    {
        if (BindingContext is TransactionScreenViewModel vm && vm.ValidateAmountCommand.CanExecute(null))
        {
            vm.ValidateAmountCommand.Execute(null);
        }
    }
}
