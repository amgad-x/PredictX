# PredictX
****
**PredictX** ist eine Windows Forms Desktop-Anwendung zur Anzeige, Analyse und Vorhersage von Aktienkursen. Sie verbindet Echtzeitdaten mit Visualisierung in Candlestick-Charts und ermöglicht grundlegende Benutzerverwaltung sowie eine Watchlist-Funktion für ausgewählte Aktien.

## Funktionen

- **Benutzerverwaltung**
  - Registrierung mit sicherer Passwortverschlüsselung 
  - Login mit Validierung und persönlicher Begrüßung
  - Passwortänderung
  - Konto löschen

- **Aktienkursanalyse**
  - Abfrage aktueller Aktienkurse über die Alpha Vantage API
  - Darstellung historischer Kursdaten als Candlestick-Chart
  - Zeitbereich-Auswahl: 1 Tag, 7 Tage, 30 Tage, 100 Tage

- **Watchlist**
  - Auswahl mehrerer Symbole zur gleichzeitigen Kursabfrage
  - Anzeige aktueller Kurse mit Zeitstempel des letzten Abrufs

- **Dashboard-Navigation**
  - Steuerung der App über ein zentrales Dashboard
  - Verwendung von modularen UserControls für Übersicht und Erweiterbarkeit

## Technischer Überblick

- **Sprache**: C# (.NET Framework)
- **Oberfläche**: Windows Forms
- **Diagramme**: `System.Windows.Forms.DataVisualization.Charting`
- **Datenbank**: Lokale SQL-Datenbank (MSSQL LocalDB `.mdf`)
- **Sicherheit**: Passwort-Hashing mit SHA256
- **APIs**:
  - Alpha Vantage (mehrere API-Keys für getrennte Funktionen)
  - Optional erweiterbar um externe Vorhersage- oder News-APIs


## Einrichtung & Start

1. Projekt in Visual Studio öffnen
2. API-Keys in `ApiService.cs`, `PredictionService.cs`und `StockApiClient.cs` eintragen
3. Sicherstellen, dass die `.mdf`-Datenbank lokal verfügbar ist (ggf. Pfad anpassen)
4. Anwendung starten mit **F5**

## API-Nutzung

PredictX verwendet derzeit bis zu **drei verschiedene API-Keys**, um:
- aktuelle Aktienkurse abzurufen,
- historische Daten zu analysieren,
- und gegebenenfalls ML-Vorhersagen zu erweitern.

Bitte achte auf etwaige Beschränkungen (Rate Limits) des Anbieters(25 Abfrage pro Tag).

## Lizenz

Dieses Projekt ist zu Lern- und Demonstrationszwecken gedacht und nicht für den produktiven Einsatz bestimmt.

## Autor

**Team alligator**  
Projektleiter und Entwickler  
https://gitlab.rz.htw-berlin.de/programmierprojekt/sose2025/team-alligator.git



