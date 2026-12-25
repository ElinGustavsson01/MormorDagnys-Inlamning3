using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using MormorDagnys.Application.DTOs;
using MormorDagnys.Application.Interfaces;

namespace MormorDagnys.Presentation;

public sealed class MainWindow : Window
{
    // Färgpalett: pudrig rosa, vanilj och mörk bärton.
    private static readonly IBrush Blush = new SolidColorBrush(Color.Parse("#FCE9EF"));
    private static readonly IBrush Rose = new SolidColorBrush(Color.Parse("#F2B8C9"));
    private static readonly IBrush Berry = new SolidColorBrush(Color.Parse("#8B365B"));
    private static readonly IBrush Ink = new SolidColorBrush(Color.Parse("#492D3B"));
    private static readonly IBrush Cream = new SolidColorBrush(Color.Parse("#FFFAF5"));
    private static readonly IBrush Line = new SolidColorBrush(Color.Parse("#E5B8C8"));
    private static readonly IBrush Green = new SolidColorBrush(Color.Parse("#526A4E"));

    private readonly ISupplierService _supplierService;
    private readonly IRawMaterialService _rawMaterialService;
    private readonly TextBlock _status = new() { TextWrapping = TextWrapping.Wrap, Foreground = Ink, FontSize = 15 };
    private readonly TextBlock _supplierCount = new() { Foreground = Green, FontSize = 15 };
    private readonly TextBlock _materialCount = new() { Foreground = Green, FontSize = 15 };
    private bool _busy;

    private readonly ListBox _supplierList = MakeList();
    private readonly ListBox _rawMaterialList = MakeList();
    private readonly TextBox _supplierName = Input("Företagsnamn");
    private readonly TextBox _contact = Input("Kontaktperson");
    private readonly TextBox _phone = Input("Telefon");
    private readonly TextBox _email = Input("E-post");
    private readonly TextBox _street = Input("Gatuadress");
    private readonly TextBox _postalCode = Input("Postnummer");
    private readonly TextBox _city = Input("Ort");
    private readonly TextBox _ingredientName = Input("Råvarans namn");
    private readonly TextBox _articleNumber = Input("Artikelnummer");
    private readonly TextBox _price = Input("Exempel: 12,50");
    private readonly TextBox _newPrice = Input("Nytt pris per kg");
    private readonly ComboBox _newSupplier = MakeComboBox();
    private readonly ComboBox _editSupplier = MakeComboBox();

    private IReadOnlyList<SupplierDto> _suppliers = [];
    private IReadOnlyList<RawMaterialDto> _rawMaterials = [];

    public MainWindow(ISupplierService supplierService, IRawMaterialService rawMaterialService)
    {
        _supplierService = supplierService;
        _rawMaterialService = rawMaterialService;
        Title = "Mormor Dagnys Konditori";
        Width = 1120;
        Height = 760;
        MinWidth = 850;
        MinHeight = 600;
        RequestedThemeVariant = ThemeVariant.Light;
        Background = Blush;
        FontSize = 15;
        Content = BuildLayout();
        Opened += async (_, _) => await RunSafelyAsync(RefreshAllAsync);
    }

    private Control BuildLayout()
    {
        var root = new DockPanel { Margin = new Thickness(18) };
        var header = new StackPanel { Spacing = 3 };
        header.Children.Add(new TextBlock
        {
            Text = "✿  Mormor Dagnys Konditori  ✿",
            FontSize = 32, FontWeight = FontWeight.Bold,
            FontFamily = new FontFamily("Georgia"), Foreground = Berry,
            HorizontalAlignment = HorizontalAlignment.Center
        });
        header.Children.Add(new TextBlock
        {
            Text = "❀  Leverantörer & råvaror  ❀",
            FontSize = 15, Foreground = Ink,
            HorizontalAlignment = HorizontalAlignment.Center
        });
        var banner = new Border
        {
            Background = Rose, BorderBrush = Line, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(18), Padding = new Thickness(18),
            Margin = new Thickness(0, 0, 0, 12), Child = header
        };
        DockPanel.SetDock(banner, Dock.Top);
        root.Children.Add(banner);

        _status.Text = "Ansluter till databasen...";
        var statusPanel = new DockPanel();
        var refresh = ActionButton("Uppdatera listor", false);
        refresh.Margin = new Thickness(12, 0, 0, 0);
        refresh.Click += async (_, _) => await RunSafelyAsync(RefreshAllAsync);
        DockPanel.SetDock(refresh, Dock.Right);
        statusPanel.Children.Add(refresh);
        _status.VerticalAlignment = VerticalAlignment.Center;
        statusPanel.Children.Add(_status);
        var statusCard = Card(statusPanel);
        statusCard.Margin = new Thickness(0, 12, 0, 0);
        DockPanel.SetDock(statusCard, Dock.Bottom);
        root.Children.Add(statusCard);

        var tabs = new TabControl { Background = Cream };
        tabs.Items.Add(new TabItem { Header = "✿  Leverantörer", Foreground = Berry, FontWeight = FontWeight.SemiBold, Content = BuildSupplierTab() });
        tabs.Items.Add(new TabItem { Header = "❀  Råvaror", Foreground = Berry, FontWeight = FontWeight.SemiBold, Content = BuildRawMaterialTab() });
        tabs.SelectedIndex = 0;
        root.Children.Add(tabs);
        return root;
    }

    private Control BuildSupplierTab()
    {
        var listPanel = new StackPanel { Spacing = 10 };
        listPanel.Children.Add(SectionTitle("Registrerade leverantörer"));
        listPanel.Children.Add(_supplierCount);
        listPanel.Children.Add(Label("Markera en leverantör i listan."));
        listPanel.Children.Add(_supplierList);
        var delete = ActionButton("Ta bort markerad leverantör", false);
        delete.Click += async (_, _) => await DeleteSelectedSupplierAsync();
        listPanel.Children.Add(delete);
        listPanel.Children.Add(Label("Råvarorna behålls när leverantören tas bort."));

        var form = new StackPanel { Spacing = 5 };
        form.Children.Add(SectionTitle("Lägg till leverantör"));
        AddField(form, "Företagsnamn *", _supplierName);
        AddField(form, "Kontaktperson", _contact);
        AddField(form, "Telefon", _phone);
        AddField(form, "E-post", _email);
        AddField(form, "Gatuadress *", _street);
        AddField(form, "Postnummer *", _postalCode);
        AddField(form, "Ort *", _city);
        var add = ActionButton("Spara leverantör");
        add.Click += async (_, _) => await AddSupplierAsync();
        form.Children.Add(add);
        return TwoColumns(listPanel, form);
    }

    private Control BuildRawMaterialTab()
    {
        var left = new StackPanel { Spacing = 10 };
        left.Children.Add(SectionTitle("Råvaror och leverantörer"));
        left.Children.Add(_materialCount);
        left.Children.Add(Label("Namn · artikelnummer · pris per kg · leverantör"));
        _rawMaterialList.SelectionChanged += (_, _) => LoadSelectedRawMaterial();
        left.Children.Add(_rawMaterialList);
        left.Children.Add(Label("Markera en råvara för att ändra pris eller leverantör."));

        var right = new StackPanel { Spacing = 5 };
        right.Children.Add(SectionTitle("Lägg till råvara"));
        AddField(right, "Råvarans namn *", _ingredientName);
        AddField(right, "Artikelnummer *", _articleNumber);
        AddField(right, "Pris per kg (kr) *", _price);
        AddField(right, "Leverantör *", _newSupplier);
        var add = ActionButton("Spara råvara");
        add.Click += async (_, _) => await AddRawMaterialAsync();
        right.Children.Add(add);

        right.Children.Add(new Separator { Margin = new Thickness(0, 10) });
        right.Children.Add(SectionTitle("Ändra markerad råvara"));
        AddField(right, "Nytt pris per kg", _newPrice);
        var updatePrice = ActionButton("Uppdatera pris");
        updatePrice.Click += async (_, _) => await UpdatePriceAsync();
        right.Children.Add(updatePrice);
        AddField(right, "Ny leverantör", _editSupplier);
        var updateSupplier = ActionButton("Uppdatera leverantör");
        updateSupplier.Click += async (_, _) => await UpdateSupplierAsync();
        right.Children.Add(updateSupplier);

        return TwoColumns(left, right);
    }

    private async Task RefreshAllAsync()
    {
        int? selectedSupplierId = (_supplierList.SelectedItem as SupplierDto)?.SupplierId;
        int? selectedMaterialId = (_rawMaterialList.SelectedItem as RawMaterialDto)?.SupplierIngredientId;
        var suppliers = await _supplierService.GetAllAsync();
        var materials = await _rawMaterialService.GetAllAsync();

        _suppliers = suppliers;
        _rawMaterials = materials.OrderBy(r => r.Name).ThenBy(r => r.SupplierName).ToList();

        _supplierList.ItemsSource = _suppliers;
        _supplierList.SelectedItem = _suppliers.FirstOrDefault(s => s.SupplierId == selectedSupplierId);
        _newSupplier.ItemsSource = _suppliers.Select(s => new SupplierChoice(s.SupplierId, s.Name)).ToList();
        _newSupplier.SelectedIndex = -1;
        _editSupplier.ItemsSource = new[] { new SupplierChoice(null, "Ingen leverantör") }
            .Concat(_suppliers.Select(s => new SupplierChoice(s.SupplierId, s.Name))).ToList();

        _rawMaterialList.ItemsSource = _rawMaterials;
        _rawMaterialList.SelectedItem = _rawMaterials.FirstOrDefault(r => r.SupplierIngredientId == selectedMaterialId);
        LoadSelectedRawMaterial();
        _supplierCount.Text = $"{_suppliers.Count} registrerade leverantörer";
        _materialCount.Text = $"{_rawMaterials.Count} råvaru-/leverantörsposter";
        _status.Text = "Ansluten till PostgreSQL. Listorna är uppdaterade.";
    }

    private async Task AddSupplierAsync()
    {
        await RunSafelyAsync(async () =>
        {
            await _supplierService.AddAsync(new SupplierDto
            {
                Name = _supplierName.Text ?? "",
                ContactPerson = _contact.Text ?? "",
                Phone = _phone.Text ?? "",
                Email = _email.Text ?? "",
                Street = _street.Text ?? "",
                PostalCode = _postalCode.Text ?? "",
                City = _city.Text ?? ""
            });
            Clear(_supplierName, _contact, _phone, _email, _street, _postalCode, _city);
            await RefreshAllAsync();
            _status.Text = "Leverantören har lagts till.";
        });
    }

    private async Task DeleteSelectedSupplierAsync()
    {
        if (_supplierList.SelectedItem is not SupplierDto supplier)
        {
            _status.Text = "Markera en leverantör först.";
            return;
        }
        await RunSafelyAsync(async () =>
        {
            await _supplierService.DeleteAsync(supplier.SupplierId);
            await RefreshAllAsync();
            _status.Text = $"{supplier.Name} har tagits bort. Råvarorna finns kvar utan denna leverantör.";
        });
    }

    private async Task AddRawMaterialAsync()
    {
        if (!TryPrice(_price.Text, out var price))
        {
            _status.Text = "Ange ett giltigt pris, exempelvis 12,50.";
            return;
        }
        if (_newSupplier.SelectedItem is not SupplierChoice choice || choice.Id is null)
        {
            _status.Text = "Välj en leverantör för den nya råvaran.";
            return;
        }
        await RunSafelyAsync(async () =>
        {
            await _rawMaterialService.AddAsync(_ingredientName.Text ?? "", _articleNumber.Text ?? "", price, choice.Id);
            Clear(_ingredientName, _articleNumber, _price);
            await RefreshAllAsync();
            _status.Text = "Råvaran har lagts till.";
        });
    }

    private void LoadSelectedRawMaterial()
    {
        if (_rawMaterialList.SelectedItem is not RawMaterialDto selected)
        {
            _newPrice.Text = "";
            _editSupplier.SelectedIndex = -1;
            return;
        }
        _newPrice.Text = selected.PricePerKg.ToString("0.00", CultureInfo.GetCultureInfo("sv-SE"));
        if (_editSupplier.ItemsSource is IEnumerable<SupplierChoice> choices)
            _editSupplier.SelectedItem = choices.FirstOrDefault(s => s.Id == selected.SupplierId);
    }

    private async Task UpdatePriceAsync()
    {
        var selected = GetSelectedRawMaterial();
        if (selected is null) return;
        if (!TryPrice(_newPrice.Text, out var price))
        {
            _status.Text = "Ange ett giltigt pris.";
            return;
        }
        await RunSafelyAsync(async () =>
        {
            await _rawMaterialService.UpdatePriceAsync(selected.SupplierIngredientId, price);
            await RefreshAllAsync();
            _status.Text = "Priset har uppdaterats.";
        });
    }

    private async Task UpdateSupplierAsync()
    {
        var selected = GetSelectedRawMaterial();
        if (selected is null) return;
        if (_editSupplier.SelectedItem is not SupplierChoice choice)
        {
            _status.Text = "Välj en ny leverantör eller Ingen leverantör.";
            return;
        }
        await RunSafelyAsync(async () =>
        {
            await _rawMaterialService.UpdateSupplierAsync(selected.SupplierIngredientId, choice.Id);
            await RefreshAllAsync();
            _status.Text = "Leverantören har uppdaterats.";
        });
    }

    private RawMaterialDto? GetSelectedRawMaterial()
    {
        if (_rawMaterialList.SelectedItem is RawMaterialDto selected) return selected;
        _status.Text = "Markera en råvara först.";
        return null;
    }

    private async Task RunSafelyAsync(Func<Task> action)
    {
        if (_busy) return;
        _busy = true;
        _status.Text = "Arbetar...";
        try { await action(); }
        catch (Exception ex) { _status.Text = $"Fel: {ex.Message}"; }
        finally { _busy = false; }
    }

    private static bool TryPrice(string? text, out decimal price)
    {
        return decimal.TryParse(text?.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out price) && price >= 0 && price <= 9999999999.99m
            && decimal.Round(price, 2) == price;
    }

    private static Control TwoColumns(Control left, Control right)
    {
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*, 355"), Margin = new Thickness(10) };
        var leftCard = Card(new ScrollViewer { Content = left });
        leftCard.Margin = new Thickness(0, 0, 10, 0);
        var rightCard = Card(new ScrollViewer { Content = right });
        Grid.SetColumn(rightCard, 1);
        grid.Children.Add(leftCard);
        grid.Children.Add(rightCard);
        return grid;
    }

    private static Border Card(Control child) => new()
    {
        Background = Cream, BorderBrush = Line, BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(14), Padding = new Thickness(14), Child = child
    };

    private static ListBox MakeList() => new()
    {
        Background = Brushes.White, BorderBrush = Line, BorderThickness = new Thickness(1),
        Foreground = Ink, FontSize = 15, Height = 300, SelectionMode = SelectionMode.Single,
        ItemTemplate = new FuncDataTemplate<object>((item, _) => new TextBlock
        {
            Text = item?.ToString() ?? "", FontSize = 15, Foreground = Ink,
            TextWrapping = TextWrapping.Wrap, Margin = new Thickness(5, 6)
        })
    };

    private static ComboBox MakeComboBox() => new()
    {
        Background = Brushes.White, Foreground = Ink, BorderBrush = Line,
        HorizontalAlignment = HorizontalAlignment.Stretch, MinHeight = 34, FontSize = 15
    };

    private static TextBox Input(string watermark) => new()
    {
        Watermark = watermark, Background = Brushes.White, BorderBrush = Line,
        Foreground = Ink, FontSize = 15, MinHeight = 34, CornerRadius = new CornerRadius(8)
    };

    private static TextBlock Label(string text) => new()
    {
        Text = text, Foreground = Ink, TextWrapping = TextWrapping.Wrap, FontSize = 15
    };

    private static TextBlock SectionTitle(string text) => new()
    {
        Text = "✿  " + text, FontSize = 19, FontWeight = FontWeight.SemiBold,
        Foreground = Berry, TextWrapping = TextWrapping.Wrap
    };

    private static Button ActionButton(string text, bool primary = true) => new()
    {
        Content = text, Background = primary ? Berry : Rose,
        Foreground = primary ? Brushes.White : Ink, CornerRadius = new CornerRadius(9),
        Padding = new Thickness(14, 8), HorizontalAlignment = HorizontalAlignment.Left,
        FontSize = 15, MinHeight = 36,
        FontWeight = FontWeight.SemiBold
    };

    private static void AddField(StackPanel panel, string caption, Control input)
    {
        panel.Children.Add(Label(caption));
        panel.Children.Add(input);
    }

    private static void Clear(params TextBox[] boxes)
    {
        foreach (var box in boxes) box.Text = string.Empty;
    }

    private sealed record SupplierChoice(int? Id, string Name)
    {
        public override string ToString() => Name;
    }
}
