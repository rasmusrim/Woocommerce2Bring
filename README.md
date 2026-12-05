Henter ubehandlede ordre (status *Behandles* og *På vent*) fra WooCommerce, bestiller Bring-frakt for de du krysser av, og åpner alle etikettene i én PDF.

## Oppsett

1. I WordPress: WooCommerce → Innstillinger → Avansert → REST API → Legg til nøkkel, med tilgang **Les/Skriv**.
2. Start GUI-prosjektet (Windows, .NET 10). Første gang åpnes Innstillinger: fyll inn WooCommerce-nøklene, Bring API-bruker/-nøkkel, kundenummer, produkt og avsender.
   Innstillingene lagres i `%APPDATA%\Shopify2Bring\settings.json`.
3. Slå på **Testmodus** for å prøve uten å lage ekte sendinger.

## Hva skjer med ordren

Ordrestatusen endres ikke. Programmet skriver et privat ordrenotat med dato og sporingsnummer, og setter metafeltet `bring_label_booked_at`, som vises i kolonnen «Etikett bestilt». I testmodus skrives bare notatet (merket «TEST:»).
