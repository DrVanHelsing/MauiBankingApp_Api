namespace MauiBankingExercise;
using MauiBankingExercise.Views;

    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Register routes consistently - use class names directly for clarity
            Routing.RegisterRoute(nameof(CustomerDashBoardView), typeof(CustomerDashBoardView));
            Routing.RegisterRoute(nameof(TransactionScreen), typeof(TransactionScreen));
        }
    }

