using System.Windows;
using System.Windows.Controls;
using MonApp.ViewModels;

namespace MonApp.Views;

public partial class EmployeesView : UserControl
{
    public EmployeesView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is EmployeesViewModel viewModel)
            viewModel.RefreshCommand.Execute(null);
    }
}
