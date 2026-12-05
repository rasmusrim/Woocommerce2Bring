using System.Diagnostics;
using CLI;
using Woocommerce2Bring;
using Woocommerce2Bring.Types;
using Spectre.Console;

if (args.Contains("--glemt-pin"))
{
    SettingsStore.Delete();
}

AppSettings settings;
var pin = "";
if (SettingsStore.HasEncryptedSettings())
{
    settings = SettingsPrompt.Unlock(out pin);
}
else
{
    settings = SettingsStore.LoadUnencryptedOrDefault();
}

if (pin == "" || args.Contains("--innstillinger"))
{
    SettingsPrompt.Edit(settings);
    pin = SettingsPrompt.AskNewPin(pin);
    SettingsStore.Save(settings, pin);
}

if (settings.Bring.TestMode)
{
    AnsiConsole.MarkupLine("[bold red]TESTMODUS[/] (bestillinger sendes som test til Bring)");
}

var allOrders = await AnsiConsole.Status().StartAsync("Henter ordre fra WooCommerce...",
    _ => new WooCommerceClient(settings.WooCommerce).GetUnfulfilledOrders());

var showBooked = args.Contains("--vis-bestilte");
var visibleOrders = new List<Order>();
foreach (var order in allOrders)
{
    if (order.IsVisible(showBooked))
    {
        visibleOrders.Add(order);
    }
}

if (visibleOrders.Count == 0)
{
    AnsiConsole.WriteLine("Ingen ordre venter på etikett.");
    return;
}

var prompt = new MultiSelectionPrompt<Order>()
    .Title($"{visibleOrders.Count} ordre. Velg hvilke som skal bestilles:")
    .PageSize(20)
    .NotRequired()
    .InstructionsText("[grey](Mellomrom velger/fjerner, Enter bestiller)[/]")
    .UseConverter(order => DescribeOrder(order, settings.Bring.DefaultProductId))
    .AddChoices(visibleOrders);

foreach (var order in visibleOrders)
{
    if (!order.IsBooked)
    {
        prompt.Select(order);
    }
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
    if (order.IsBooked)
    {
        return $"[bold yellow]ALLEREDE BESTILT {order.LabelBookedAt:dd.MM HH:mm}[/]  " + Markup.Escape(line);
    }

    return Markup.Escape(line);
}
