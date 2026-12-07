using Avalonia.Controls;
using System.Collections.ObjectModel;

using NewLibre;

namespace SysAtomic;

public partial class MainWindow : Window
{
    //List<ProcInfo> allProcNames;

    public MainWindow()
    {
        InitializeComponent();
    }
}

    public class MainWindowViewModel {
       ObservableCollection<ProcInfo> AllProcInfo{get;}  = new();
    }
