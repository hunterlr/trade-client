# Trade client

> WinForms trading client: timed entry, quantity and price, live server feedback.

## What it does

A trading front-end for a job server: the operator sets the moment, the quantity and the price,
presses start, and watches the server's reply stream into the log pane.

| Field | Meaning |
|---|---|
| `comtimetb` | the moment to act |
| `valuetb` | quantity |
| `buymemtb` | account identifier |
| `newpriceLB` | price |
| `resulttb` | live server response |

## Notes

- The server address is one field in `Global.cs`; it ships as `127.0.0.1`.
- No credentials are stored in the repository.

## Tech

WinForms on .NET Framework 4.x, built with MSBuild only — no installer, no NuGet restore.
Third-party assemblies are vendored under `lib/` so the project compiles on a machine with no
package feed:

| Assembly | Licence |
|---|---|
| Newtonsoft.Json | MIT |
| websocket-sharp | MIT |
| Interop.MSHTML | ships with the .NET Framework |

## Build

```bat
%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe trade.csproj /p:Configuration=Release
```

Output goes to `bin\Release\`. There is no installer: copy the folder and run the exe.

## Configuration

The server address is a single field in `Global.cs` and ships pointing at `127.0.0.1`. Replace it
with your own endpoint before using the client. No credentials, tokens or keys are stored in this
repository — the client authenticates at runtime and keeps nothing on disk.
