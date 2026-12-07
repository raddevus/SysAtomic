using Avalonia.Controls;
using System;
using System.Linq;
using System.Collections.ObjectModel;

using NewLibre;

namespace SysAtomic;

public partial class MainWindow : Window
{
    //List<ProcInfo> allProcNames;
    MainWindowViewModel DataContext;
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
     protected override void OnOpened(EventArgs e){
       base.OnOpened(e);
     }

     protected override void OnLoaded(Avalonia.Interactivity.RoutedEventArgs e)
   {
       base.OnLoaded(e);
Console.WriteLine($"DataContext = {DataContext}");
Console.WriteLine($"Type = {DataContext?.GetType().FullName}");
       var vm = (MainWindowViewModel)DataContext;
       var si = new SystemInfo();
       var allItems = si.GetAllProcesses();
       Console.WriteLine($"vm is {vm} : {allItems.Count} {allItems[30].ToString()}");
       vm.AllProcInfo = new ObservableCollection<ProcInfo>(allItems);
//       foreach (ProcInfo pi in allItems){
//          vm.AllProcInfo.Add(pi.Name);
//          Console.WriteLine($"{pi.Name}");
//       }
Console.WriteLine($"DataContext type = {DataContext?.GetType()}");
Console.WriteLine($"Count before = {vm.AllProcInfo.Count}");
var list = this.FindControl<ListBox>("ProcList");
list.ItemsSource = vm.AllProcInfo;
Console.WriteLine($"ItemsSource = {list.ItemsSource}");

       // Window is loaded
   }
}


 public class MainWindowViewModel {
    public ObservableCollection<ProcInfo> AllProcInfo{get;set;}  = new();
 }
