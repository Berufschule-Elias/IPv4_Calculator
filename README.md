# IPv4-Subnetz-Rechner

Eine C#-Konsolenanwendung zur Analyse von IPv4-Netzen und zur Planung gleich großer Subnetze.

## Voraussetzungen und Start

- .NET SDK 10.0
- Im Repository-Verzeichnis ausführen:

```bash
dotnet run --project SubnetCalc_NetGen/SubnetCalc_NetGen.csproj
```

Im Menü stehen die Netzwerkanalyse, die Generierung nach Subnetzanzahl, die Generierung nach Hostbedarf sowie das Beenden zur Verfügung. Nach jeder Aktion wird das Menü erneut angezeigt. Eine ungültige Auswahl beendet das Programm nicht.

## Eingaben und Berechnungsregeln

Netze werden entweder als `192.168.10.15/24` oder als `192.168.10.15 255.255.255.0` eingegeben. Unterstützt werden IPv4-Präfixe von `/1` bis `/30`; ungültige Oktette, Präfixe und nicht zusammenhängende Masken werden abgewiesen. Netz- und Broadcast-Adresse werden durch IPv4-Bitoperationen berechnet. Die Hostanzahl ist `2^(32 - Präfix) - 2`.

Bei der Generierung nach Anzahl wird die gewünschte Mindestanzahl auf die nächstgrößere Zweierpotenz aufgerundet. Bei der Generierung nach Hostbedarf wird das spezifischste passende Präfix ermittelt und das Ausgangsnetz vollständig in gleich große Subnetze dieses Präfixes aufgeteilt. Eine Aufteilung, die nicht in das Ausgangsnetz passt, wird mit einer Fehlermeldung abgebrochen.

## Klassenübersicht

Die Aufteilung von Eingabe, Validierung, Berechnung und Ausgabe sowie die zentralen Methoden sind in [KLASSENSKIZZE.md](KLASSENSKIZZE.md) beschrieben.

## Prüfung

Das Projekt enthält kein separates automatisiertes Testprojekt. Zum Bauen der Lösung führen Sie aus:

```bash
dotnet build SubnetCalc_NetGen.slnx
```

Manuelle Prüfschritte und erwartete Ergebnisse stehen in [TESTPROTOKOLL.md](TESTPROTOKOLL.md).