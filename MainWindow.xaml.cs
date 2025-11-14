using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Windows.Foundation;
using Windows.Foundation.Collections;
using System.Collections.ObjectModel;
using Tercera.Model;
using System.Threading.Tasks;
using Windows.Storage.Pickers;
using Windows.Storage;
using System.Text;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Tercera
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        private readonly ObservableCollection<Item> _items = new();
        private readonly JsonService _jsonService = new(JsonService.DefaultDataPath);

        public MainWindow()
        {
            InitializeComponent();
            ItemListView.ItemsSource = _items;
            AddButton.Click += AddButton_Click;
            EditButton.Click += EditButton_Click;
            DeleteButton.Click += DeleteButton_Click;
            RefreshButton.Click += RefreshButton_Click;
            ExportButton.Click += ExportButton_Click;
            ItemListView.SelectionChanged += ItemListView_SelectionChanged;

            // Load initial data
            _ = LoadItemsAsync();
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e) => await AddItemAsync();
        private async void EditButton_Click(object sender, RoutedEventArgs e) => await EditItemAsync();
        private async void DeleteButton_Click(object sender, RoutedEventArgs e) => await DeleteItemAsync();
        private async void RefreshButton_Click(object sender, RoutedEventArgs e) => await LoadItemsAsync();
        private async void ExportButton_Click(object sender, RoutedEventArgs e) => await ExportItemsAsync();

        private void ItemListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool hasSelection = ItemListView.SelectedItem != null;
            EditButton.IsEnabled = hasSelection;
            DeleteButton.IsEnabled = hasSelection;
        }

        private async Task ExportItemsAsync()
        {
            var formatComboBox = new ComboBox
            {
                Header = "Export format",
                ItemsSource = new[] { "CSV", "TXT" },
                SelectedIndex = 0
            };

            var dialog = new ContentDialog
            {
                Title = "Export Items",
                PrimaryButtonText = "Export",
                CloseButtonText = "Cancel",
                Content = formatComboBox,
                XamlRoot = Content.XamlRoot
            };

            if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;

            var selectedFormat = formatComboBox.SelectedItem.ToString();
            var fileSavePicker = new FileSavePicker();

            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
            WinRT.Interop.InitializeWithWindow.Initialize(fileSavePicker, hwnd);

            fileSavePicker.SuggestedStartLocation = PickerLocationId.DocumentsLibrary;
            fileSavePicker.FileTypeChoices.Add(selectedFormat!, new List<string> { $".{selectedFormat!.ToLower()}" });
            fileSavePicker.SuggestedFileName = "items";

            StorageFile file = await fileSavePicker.PickSaveFileAsync();
            if (file == null) return;

            var content = new StringBuilder();
            if (selectedFormat == "CSV")
            {
                content.AppendLine("Id,Name,Description");
                foreach (var item in _items)
                {
                    content.AppendLine($"\"{item.Id}\",\"{item.Name}\",\"{item.Description}\"");
                }
            }
            else // TXT
            {
                foreach (var item in _items)
                {
                    content.AppendLine($"Id: {item.Id}");
                    content.AppendLine($"Name: {item.Name}");
                    content.AppendLine($"Description: {item.Description}");
                    content.AppendLine();
                }
            }
            await FileIO.WriteTextAsync(file, content.ToString());
        }

        private async Task LoadItemsAsync()
        {
            var items = await _jsonService.LoadAsync();
            _items.Clear();
            foreach (var item in items) _items.Add(item);
            
            // Disable buttons if there are no items after loading
            bool hasItems = _items.Any();
            EditButton.IsEnabled = hasItems && ItemListView.SelectedItem != null;
            DeleteButton.IsEnabled = hasItems && ItemListView.SelectedItem != null;
        }

        private async Task AddItemAsync()
        {
            var nameBox = new TextBox { Header = "Name" };
            var descBox = new TextBox { Header = "Description" };
            var dialog = new ContentDialog
            {
                Title = "Add Item",
                PrimaryButtonText = "Save",
                CloseButtonText = "Cancel",
                Content = new StackPanel { Children = { nameBox, descBox } },
                XamlRoot = Content.XamlRoot
            };

            if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;

            var newItem = new Item { Name = nameBox.Text, Description = descBox.Text };
            _items.Insert(0, newItem);
            await _jsonService.SaveAsync(_items);
            ItemListView.SelectedItem = newItem;
        }

        private async Task EditItemAsync()
        {
            if (ItemListView.SelectedItem is not Item selected) return;
            var nameBox = new TextBox { Header = "Name", Text = selected.Name };
            var descBox = new TextBox { Header = "Description", Text = selected.Description };
            var dialog = new ContentDialog
            {
                Title = "Edit Item",
                PrimaryButtonText = "Save",
                CloseButtonText = "Cancel",
                Content = new StackPanel { Children = { nameBox, descBox } },
                XamlRoot = Content.XamlRoot
            };

            if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;

            selected.Name = nameBox.Text;
            selected.Description = descBox.Text;
            await _jsonService.SaveAsync(_items);
        }

        private async Task DeleteItemAsync()
        {
            if (ItemListView.SelectedItem is not Item selected) return;
            var dialog = new ContentDialog
            {
                Title = "Delete",
                Content = "Confirm delete?",
                PrimaryButtonText = "Yes",
                CloseButtonText = "No",
                XamlRoot = Content.XamlRoot
            };

            if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;

            _items.Remove(selected);
            await _jsonService.SaveAsync(_items);
        }
    }
}
