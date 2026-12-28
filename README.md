# LinkedIn Custom Connector für Power Automate

Dieser Custom Connector ermöglicht das Erstellen von LinkedIn Posts direkt aus Power Automate heraus.

Der C#-Code ist mit Unterstützung von Claude entstanden.

## Inhalt

| Datei | Beschreibung |
|---|---|
| `swagger.yaml` | Swagger Definition des Connectors |
| `code.cs` | C# Code für die Simple-Aktion |
| `solution/` | Fertige Power Apps Solution als ZIP |

## Voraussetzungen

- Power Platform Umgebung
- LinkedIn Developer Account
- Registrierte LinkedIn App mit folgenden Berechtigungen:
  - Share on LinkedIn
  - Sign In with LinkedIn using OpenID Connect
- LinkedIn Unternehmensseite

> ⚠️ Client ID und Secret der LinkedIn App werden benötigt aber sind nicht Teil dieses Repositories. Diese müssen selbst in der LinkedIn Developer Console erstellt werden.

## Installation

### Option A – Solution importieren (empfohlen)
1. ZIP aus dem `solution/` Ordner herunterladen
2. In Power Apps unter **Solutions** → **Import** importieren
3. Client ID und Secret der eigenen LinkedIn App eintragen
4. Redirect URL des Connectors in der LinkedIn App eintragen

> ⚠️ Der Beispiel-Flow `LinkedInPostDemo` postet beim Start öffentlich. Vorher Text und Artikel-Link ändern und **Lifecycle State** auf `DRAFT` stellen.

### Option B – Manuell aufbauen
1. Neuen Custom Connector in einer Solution erstellen
2. Swagger aus `swagger.yaml` in den Swagger-Editor kopieren
3. C# Code aus `code.cs` in den Code-Editor kopieren
4. Client ID und Secret der eigenen LinkedIn App eintragen

## Anleitung

Die vollständige Schritt-für-Schritt-Anleitung gibt es hier:
👉 [LinkedIn Custom Connector – Blogartikel](https://the-raccoon-way.de/posts/linkedin-customconnector/)

## Hinweise

- LinkedIn erkennt Duplikate auch nach dem Löschen – Text minimal ändern bei erneutem Senden
- Bilder können aktuell nicht direkt hochgeladen werden – nur Artikel-Links mit Vorschaukarte oder normale Posts
- Für den Open Graph Vorschau-Test: [LinkedIn Post Inspector](https://www.linkedin.com/post-inspector/)

## Lizenz

MIT License – frei verwendbar, anpassbar und weiterteilbar.
