using Avalonia.Controls;
using System;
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
     protected override void OnOpened(EventArgs e){
       base.OnOpened(e);
       var vm = (MainWindowViewModel)DataContext;
     }
}

    public class MainWindowViewModel {
       ObservableCollection<ProcInfo> AllProcInfo{get;}  = new();
    }
