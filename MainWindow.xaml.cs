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
            AddButton.Click += async (s, e) => await AddItemAsync();
            EditButton.Click += async (s, e) => await EditItemAsync();
            DeleteButton.Click += async (s, e) => await DeleteItemAsync();
            RefreshButton.Click += async (s, e) => await LoadItemsAsync();
            ItemListView.SelectionChanged += (s, e) =>
            {
                bool hasSelection = ItemListView.SelectedItem != null;
                EditButton.IsEnabled = hasSelection;
                DeleteButton.IsEnabled = hasSelection;
            };
            _ = LoadItemsAsync(); // Carga inicial
        }

        private async Task LoadItemsAsync()
        {
            var items = await _jsonService.LoadAsync();
            _items.Clear();
            foreach (var item in items) _items.Add(item);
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
            if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            {
                var newItem = new Item { Name = nameBox.Text, Description = descBox.Text };
                _items.Insert(0, newItem);
                await _jsonService.SaveAsync(_items.ToList());
                ItemListView.SelectedItem = newItem;
            }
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
            if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            {
                selected.Name = nameBox.Text;
                selected.Description = descBox.Text;
                await _jsonService.SaveAsync(_items.ToList());
            }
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
            if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            {
                _items.Remove(selected);
                await _jsonService.SaveAsync(_items.ToList());
            }
        }
    }
}
