using CommunityToolkit.Mvvm.ComponentModel;

namespace MonApp.Core.Models;

public partial class TeamSchedule : ObservableObject
{
    public int Id { get; set; }

    [ObservableProperty]
    private string _nameCycle = "";

    [ObservableProperty]
    private string _pattern = "";

    [ObservableProperty]
    private string? _dateOrigin;
}
