using System.Diagnostics;
using CLI;
using Shopify2Bring;
using Spectre.Console;

var settings = SettingsStore.Load();
if (!SettingsStore.IsComplete(settings) || args.Contains("--innstillinger"))
{
    SettingsPrompt.Edit(settings);
    SettingsStore.Save(settings);
}

if (settings.Bring.TestMode)
{
    AnsiConsole.MarkupLine("[bold red]TESTMODUS[/] (bestillinger sendes som test til Bring)");
}

var allOrders = await AnsiConsole.Status().StartAsync("Henter ordre fra WooCommerce...",
    _ => new WooCommerceClient(settings.WooCommerce).GetUnfulfilledOrders());

var ordersWithoutLabel = new List<Order>();
foreach (var order in allOrders)
{
    if (order.LabelBookedAt == null)
    {
        ordersWithoutLabel.Add(order);
    }
}

if (ordersWithoutLabel.Count == 0)
{
    AnsiConsole.WriteLine("Ingen ordre venter på etikett.");
    return;
}

var prompt = new MultiSelectionPrompt<Order>()
    .Title($"{ordersWithoutLabel.Count} ordre venter på etikett. Velg hvilke som skal bestilles:")
    .PageSize(20)
    .NotRequired()
    .InstructionsText("[grey](Mellomrom velger/fjerner, Enter bestiller)[/]")
    .UseConverter(order => DescribeOrder(order, settings.Bring.DefaultProductId))
    .AddChoices(ordersWithoutLabel);

foreach (var order in ordersWithoutLabel)
{
    prompt.Select(order);
}

var selectedOrders = AnsiConsole.Prompt(prompt);
if (selectedOrders.Count == 0)
{
    AnsiConsole.WriteLine("Ingen ordre valgt.");
    return;
}

var pdfFile = await new LabelBooker(settings).BookLabels(selectedOrders, message => AnsiConsole.WriteLine(message));
if (pdfFile != null)
{
    Process.Start(new ProcessStartInfo(pdfFile) { UseShellExecute = true });
}

static string DescribeOrder(Order order, string defaultProductId)
{
    var name = order.ShippingName;
    if (!string.IsNullOrWhiteSpace(order.ShippingCompany))
    {
        name = $"{order.ShippingCompany} ({order.ShippingName})";
    }

    var shipping = $"{order.ShippingMethod} ({order.BringProductIdOrDefault(defaultProductId)})";
    var line = $"#{order.Number}  {order.DateCreated:dd.MM}  {name}, {order.ShippingAddress1}, {order.ShippingZip} {order.ShippingCity}  {shipping}  [{order.StatusText}]";
    return Markup.Escape(line);
}
