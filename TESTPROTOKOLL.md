# Manuelle Prüfschritte

Das Repository enthält kein separates automatisiertes Testprojekt. Die folgenden Beispiele können über das Konsolenmenü geprüft werden:

| Bereich | Eingabe | Erwartetes Ergebnis |
|---|---|---|
| Einzelnetz | `192.168.10.15/24` | Netz `.0`, Broadcast `.255`, Hosts `.1` bis `.254`, 254 Hosts |
| Mindestnetz | `192.168.10.15 255.255.255.0` | Präfix `/24` und dieselbe Netzwerkadresse |
| Ungültige Eingaben | Oktett `300`, Präfix `/0`, `/31`, `/33`, nicht zusammenhängende Maske | Eingabe abgewiesen und Fehlermeldung vorhanden |
| Subnetzanzahl | `/24` mit 4 bzw. 3 gewünschten Subnetzen | Vier fortlaufende `/26`-Netze, auch bei gewünschter Anzahl 3 |
| Hostbedarf | `/24` mit 50 Hosts je Subnetz | Vier `/26`-Netze mit je 62 nutzbaren Hosts |
| Kapazitätsgrenzen | Zu viele Subnetze/Hosts in `/30`, Berechnung eines `/1`-Netzes | Unmögliche Anforderungen werden abgewiesen; große IPv4-Werte bleiben korrekt |
| Menü | Ungültige Auswahl und IP, danach gültige Aktionen | Programm läuft weiter, berechnet Ergebnisse und beendet erst bei Auswahl 4 |

Zum Prüfen, ob die Lösung kompiliert, führen Sie aus:

```bash
dotnet build SubnetCalc_NetGen.slnx
```