using Avalonia.Controls;
using System;
using System.Linq;
using System.Collections.ObjectModel;
using System.ComponentModel;
using Avalonia.Interactivity;     // For RountedEventArgs 


using NewLibre;

namespace SysAtomic;

public partial class MainWindow : Window
{
  private int _newTabCounter = 1;

  public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
    
     protected override void OnOpened(EventArgs e){
       base.OnOpened(e);
     }

    private async void AddTab_Click(object? sender, RoutedEventArgs e){
      var newTab = new TabItem
      {
          Header = $"Tab {_newTabCounter++}",
          Content = new Avalonia.Controls.TextBlock
          {
              Text = "New tab content",
              Margin = new Avalonia.Thickness(12)
          }
      };

      MainTabControl.Items.Add(newTab);
      MainTabControl.SelectedItem = newTab;

    }

   private async void SelectedProcChanged(object? sender, RoutedEventArgs e){
     InitAllTextBoxes();
      Console.WriteLine($"{sender}  {(e as SelectionChangedEventArgs)}");
      var lb = sender as ListBox; 
      var procInfo = (lb.SelectedItem as ProcInfo);
      try{
      Console.WriteLine($"id {procInfo.ProcId} : {procInfo.Filename}");
      FilenameTB.Text = $"{procInfo.Filename}";
      ProcIdTB.Text = $"{procInfo.ProcId}";
      NameTB.Text = $"{procInfo.Name}";
      FiledateTB.Text = $"{procInfo.FileDate}";
      WorkingSetTB.Text = $"{procInfo?.GetWorkingSet():N0}";
      FileHashTB.Text = $"{procInfo.GenSha256Hash()}";
      FilesizeTB.Text = $"{(String.IsNullOrEmpty(procInfo.Filename) ? string.Empty : new System.IO.FileInfo(procInfo.Filename).Length.ToString("N0"))}";
      }
      catch(Exception ex){
        Console.WriteLine($"Exception occurred: {ex.Message} {ex.StackTrace}");
      }

   }
   private void InitAllTextBoxes(){
      FilenameTB.Text = string.Empty;
      ProcIdTB.Text = string.Empty;
      NameTB.Text = string.Empty;
      FiledateTB.Text = string.Empty;
      WorkingSetTB.Text = string.Empty;
      FileHashTB.Text = string.Empty;
      FilesizeTB.Text = string.Empty;
   }
     protected override void OnLoaded(Avalonia.Interactivity.RoutedEventArgs e)
   {
       base.OnLoaded(e);
Console.WriteLine($"DataContext = {DataContext}");
Console.WriteLine($"Type = {DataContext?.GetType().FullName}");
       var vm = (MainWindowViewModel)DataContext;

       vm.AllProcInfo.Clear();
       var si = new SystemInfo();
       var allItems = si.GetAllProcesses();
       Console.WriteLine($"vm is {vm} : {allItems.Count} {allItems[30].ToString()}");
       vm.AllProcInfo = new ObservableCollection<ProcInfo>(allItems);
Console.WriteLine($"DataContext type = {DataContext?.GetType()}");
Console.WriteLine($"Count before = {vm.AllProcInfo.Count}");
   }
}


 public class MainWindowViewModel :INotifyPropertyChanged {
    public ObservableCollection<ProcInfo> _allProcInfo  = new();
    public ObservableCollection<ProcInfo> AllProcInfo
    {
        get => _allProcInfo;
        set
        {
            _allProcInfo = value;
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nameof(AllProcInfo)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
 }
