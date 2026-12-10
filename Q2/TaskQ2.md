# M320 – Q2 Code kommentieren und Dokumentation erzeugen

## Alternative zu JavaDoc in C#

In C# gibt es **XML-Dokumentationskommentare** (`///`). Sie sind das Gegenstück zu JavaDoc (`/** */`).

| Java | C# |
|---|---|
| `/** ... */` | `/// <summary> ... </summary>` |
| `@param name` | `<param name="name">` |
| `@return` | `<returns>` |
| `{@link Klasse}` | `<see cref="Klasse"/>` |
| `javadoc` erzeugt HTML | **DocFX** erzeugt HTML |

Zusätzlich erzeugt der Compiler mit `GenerateDocumentationFile` eine XML-Datei und warnt bei fehlenden Kommentaren (CS1591). So bleibt alles vollständig kommentiert.

## HTML-Dokumentation erzeugen und zeigen

```
cd Q2
dotnet tool restore
dotnet docfx docfx.json --serve
```

Danach im Browser `http://localhost:8080` öffnen und oben auf **API** klicken.

## Programm starten

```
cd Q2/Hospital
dotnet run
```

## Wann ergibt ein Kommentar Sinn?

- **Ja:** Jede öffentliche Klasse, Methode und Property (`///`): Was macht es, was bedeuten Parameter und Rückgabewert, welche Einheit (CHF, Stunden).
- **Ja:** Wenn der Grund nicht aus dem Code sichtbar ist, z. B. «polymorphism: the Print() of the real type runs».
- **Nein:** Wenn der Kommentar nur den Code wiederholt (`i++ // add one`). Dafür sind gute Namen besser.

## Code-Konventionen

- Namen auf Englisch: Klassen und Methoden `PascalCase`, private Felder `_camelCase`, lokale Variablen `camelCase`.
- Eine Klasse pro Datei, Dateiname gleich Klassenname.
- Kommentare in einfachem Englisch.

## Ablauf

```
Code + /// Kommentare
        │  docfx metadata
        ▼
   api/*.yml        (Beschreibung jeder Klasse als Daten)
        │  docfx build
        ▼
   _site/*.html     (Webseite)
        │  --serve
        ▼
   http://localhost:8080

```
