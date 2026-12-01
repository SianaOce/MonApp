using CommunityToolkit.Mvvm.ComponentModel;

namespace MonApp.Core.Models;

public partial class Event : ObservableObject
{
    public int Id { get; set; }

    [ObservableProperty]
    private string _name = "";

    public bool PresentAtWork { get; set; }

    public bool IncludedAsStaff { get; set; }

    public bool Partial { get; set; }
}
