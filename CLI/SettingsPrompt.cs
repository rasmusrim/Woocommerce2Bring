using Shopify2Bring.Types;
using Spectre.Console;

namespace CLI;

public static class SettingsPrompt
{
    public static void Edit(AppSettings settings)
    {
        AnsiConsole.MarkupLine("[bold]Innstillinger[/] (Enter beholder verdien i parentes)");

        settings.WooCommerce.StoreUrl = Ask("WooCommerce butikk-URL", settings.WooCommerce.StoreUrl, false);
        settings.WooCommerce.ConsumerKey = Ask("WooCommerce consumer key", settings.WooCommerce.ConsumerKey, true);
        settings.WooCommerce.ConsumerSecret = Ask("WooCommerce consumer secret", settings.WooCommerce.ConsumerSecret, true);

        settings.Bring.ApiUid = Ask("Bring API-bruker (e-post)", settings.Bring.ApiUid, false);
        settings.Bring.ApiKey = Ask("Bring API-nøkkel", settings.Bring.ApiKey, true);
        settings.Bring.ApiClientUrl = Ask("Bring client URL", settings.Bring.ApiClientUrl, false);
        settings.Bring.CustomerNumber = Ask("Bring kundenummer", settings.Bring.CustomerNumber, false);
        settings.Bring.DefaultProductId = Ask("Bring standard produkt-ID (brukes når ordren ikke har Bring-frakt)", settings.Bring.DefaultProductId, false);
        settings.Bring.TestMode = AnsiConsole.Confirm("Testmodus?", settings.Bring.TestMode);

        settings.Sender.Name = Ask("Avsender navn", settings.Sender.Name, false);
        settings.Sender.AddressLine = Ask("Avsender adresse", settings.Sender.AddressLine, false);
        settings.Sender.PostalCode = Ask("Avsender postnummer", settings.Sender.PostalCode, false);
        settings.Sender.City = Ask("Avsender sted", settings.Sender.City, false);
    }

    private static string Ask(string label, string currentValue, bool isSecret)
    {
        var shownValue = currentValue;
        if (isSecret && currentValue != "")
        {
            shownValue = "lagret";
        }

        var question = label;
        if (shownValue != "")
        {
            question = $"{label} [grey]({Markup.Escape(shownValue)})[/]";
        }

        while (true)
        {
            var prompt = new TextPrompt<string>(question + ":").AllowEmpty();
            if (isSecret)
            {
                prompt.Secret();
            }

            var answer = AnsiConsole.Prompt(prompt).Trim();
            if (answer != "")
            {
                return answer;
            }

            if (currentValue != "")
            {
                return currentValue;
            }

            AnsiConsole.MarkupLine("[red]Må fylles ut.[/]");
        }
    }
}
