Henter ubehandlede ordre (status *Behandles* og *På vent*) fra WooCommerce, bestiller Bring-frakt for de du velger, og åpner alle etikettene i én PDF.

Kjører på Windows, macOS og Linux (.NET 10).

## Oppsett

1. I WordPress: WooCommerce → Innstillinger → Avansert → REST API → Legg til nøkkel, med tilgang **Les/Skriv**.
2. Start programmet. Første gang blir du bedt om innstillingene: WooCommerce-nøklene, Bring API-bruker/-nøkkel, kundenummer, produkt og avsender.
   Du velger også en PIN-kode (minst 4 tegn). Innstillingene krypteres med den og lagres i `%APPDATA%\Shopify2Bring\settings.json` (Windows) eller `~/.config/Shopify2Bring/settings.json` (Linux), og deles av GUI og CLI.
   PIN-koden spørres om ved hver oppstart. Glemmer du den, må innstillingene legges inn på nytt («Glemt PIN» i GUI, `--glemt-pin` i CLI).
3. Slå på **Testmodus** for å prøve uten å lage ekte sendinger.

## GUI

`dotnet run --project GUI`. Viser ordre som ikke har fått etikett, alle avkrysset. «Vis allerede bestilte» viser også de som har fått etikett (ordre lagt inn de siste 7 dagene), uten kryss og tydelig merket. Trykk «Lag etiketter (PDF)».

## CLI (for svake maskiner)

`dotnet run --project CLI` (eller `bring-etiketter` etter publisering). Viser ordre som ikke har fått etikett, alle forhåndsvalgt. `--vis-bestilte` tar med de som har fått etikett, for ordre lagt inn de siste 7 dagene, uten kryss.
Mellomrom fjerner/velger, Enter bestiller og åpner PDF-en. `--innstillinger` endrer innstillingene og PIN-koden.

## Hva skjer med ordren

Ordrestatusen endres ikke. Programmet skriver et privat ordrenotat med dato og sporingsnummer, og setter metafeltet `bring_label_booked_at`, som vises i kolonnen «Etikett bestilt». I testmodus skrives bare notatet (merket «TEST:»).
