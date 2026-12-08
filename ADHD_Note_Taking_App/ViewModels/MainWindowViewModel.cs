namespace ADHD_Note_Taking_App.ViewModels;

public class MainWindowViewModel : BindableBase
{
    private bool _navOpen;

    public bool NavOpen
    {
        get => _navOpen;
        set => SetProperty(ref _navOpen, value);
    }
}