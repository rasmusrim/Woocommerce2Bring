# Woocommerce2Bring

Henter ordre fra WooCommerce (status *Behandles* og *På vent*), bestiller Bring-frakt for de du velger, og åpner alle etikettene i én PDF.

Kjører på Windows, macOS og Linux (.NET 10). Har både et vindusprogram (GUI) og en terminalversjon (CLI) for svake maskiner.

## Oppsett

1. Lag en innlogging for WooCommerce, enten:
   - et applikasjonspassord i WordPress (Brukere → Profil → Applikasjonspassord). Skriv brukernavnet som «Consumer key» og passordet som «Consumer secret», eller
   - en REST-nøkkel: WooCommerce → Innstillinger → Avansert → REST API → Legg til nøkkel, med tilgang **Les/Skriv**.
2. Start programmet. Første gang blir du bedt om innstillingene: WooCommerce-innloggingen, Bring API-bruker/-nøkkel, kundenummer, standard produkt, avsender og pakkens vekt og mål.
   Du velger også en PIN-kode (minst 4 tegn). Innstillingene krypteres med den og lagres i `%APPDATA%\Woocommerce2Bring\settings.json` (Windows) eller `~/.config/Woocommerce2Bring/settings.json` (Linux), og deles av GUI og CLI.
   PIN-koden spørres om ved hver oppstart. Glemmer du den, må innstillingene legges inn på nytt («Glemt PIN» i GUI, `--glemt-pin` i CLI).
   Lagrede nøkler vises aldri igjen, men kan erstattes.
3. Slå på **Testmodus** for å prøve uten å lage ekte sendinger.

## Bring-produkt

Bruker butikken Bring Fraktguiden, bestilles den tjenesten kunden valgte i kassen (inkludert valgt hentested). «Standard produkt-ID» brukes for ordre uten Bring-frakt, f.eks. fri frakt.

## GUI

`dotnet run --project GUI`. Viser ordre som ikke har fått etikett, alle avkrysset. «Vis allerede bestilte» viser også de som har fått etikett (ordre lagt inn de siste 7 dagene), uten kryss og tydelig merket. Trykk «Lag etiketter (PDF)».

## CLI

`dotnet run --project CLI` (eller `bring-etiketter` etter publisering). Viser ordre som ikke har fått etikett, alle forhåndsvalgt. Mellomrom fjerner/velger, Enter bestiller og åpner PDF-en.

- `--vis-bestilte` tar også med ordre som har fått etikett (lagt inn de siste 7 dagene), uten kryss.
- `--innstillinger` endrer innstillingene og PIN-koden.
- `--glemt-pin` sletter innstillingene og starter oppsettet på nytt.

## Hva skjer med ordren

Ordrestatusen endres ikke. Programmet skriver et privat ordrenotat med dato og sporingsnummer, og setter metafeltet `bring_label_booked_at`, som vises som «Allerede bestilt» i listen. I testmodus skrives bare notatet (merket «TEST:»).
