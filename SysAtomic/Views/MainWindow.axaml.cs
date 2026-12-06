using Avalonia.Controls;
using System.Collections.ObjectModel;

using NewLibre;

namespace SysAtomic;

public partial class MainWindow : Window
{
    //List<ProcInfo> allProcNames;
    ObservableCollection<ProcInfo> AllProcInfo{get;}  = new();

    public MainWindow()
    {
        InitializeComponent();
    }
}
