using CommunityToolkit.Mvvm.ComponentModel;

namespace MonApp.Core.Models;

public partial class AuthorizationToWork : ObservableObject
{
    public int Id { get; set; }

    [ObservableProperty]
    private string _name = "";
}
