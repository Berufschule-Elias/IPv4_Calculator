# Klassen- und Ablaufskizze

## Klassen

- `Program` startet `MenuManager.Run()`.
- `MenuManager` zeigt das Menü, liest Benutzereingaben und delegiert die drei Aktionen. Die Ausgabe der Netzdetails erfolgt über `PrintNetworkDetails`.
- `IPv4NetworkParser.TryParse` validiert die beiden Eingabeformate und wandelt die Subnetzmaske in ein Präfix um.
- `IPv4Network` hält IPv4-Adresse und Präfix und berechnet Subnetzmaske, Netzwerkadresse, Broadcast, Hostbereich und nutzbare Hostanzahl.
- `SubnetGenerator` bestimmt das passende Präfix und liefert gleich große Subnetze nach Mindestanzahl oder Hostbedarf.

## Ablauf

```text
Program
  -> MenuManager.Run
     -> Auswahl 1: IPv4NetworkParser.TryParse -> IPv4Network -> Netzdaten ausgeben
     -> Auswahl 2: IPv4NetworkParser.TryParse -> SubnetGenerator nach Anzahl -> Subnetze ausgeben
     -> Auswahl 3: IPv4NetworkParser.TryParse -> SubnetGenerator nach Hostbedarf -> Subnetze ausgeben
     -> Auswahl 4: Menüschleife beenden
```