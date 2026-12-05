# Trade client

> WinForms trading client: timed entry, quantity and price, live server feedback.

**English** | [中文](#中文)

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

## Tech

WinForms on .NET Framework 4.x, built with MSBuild only — no installer, no NuGet restore.
Third-party assemblies are vendored under `lib/` so the project compiles on a machine with no
package feed: Newtonsoft.Json (MIT), websocket-sharp (MIT), Interop.MSHTML (ships with .NET).

## Build

```bat
%WINDIR%\Microsoft\NET\Framework64\v4.0.30319\MSBuild.exe trade.csproj /p:Configuration=Release
```

Output goes to `bin\Release\`. There is no installer — copy the folder and run the exe.

## Configuration

**No server address is stored in the code or in this repository.** At startup the client reads
`server.txt` next to the exe: line 1 is the HTTP endpoint, line 2 the WebSocket endpoint. Copy
`server.txt.example` and fill in your own. If the file is missing both values stay empty and the
client simply cannot connect — nothing falls back to a built-in address.

No credentials, tokens or keys are stored here either; the client authenticates at runtime and
keeps nothing on disk.

## 中文

WinForms 客户端，.NET Framework 4.x，只用 MSBuild 构建，不依赖 NuGet 还原。三方 DLL 放在
`lib/` 里，所以在一台没有包源的机器上也能编译：Newtonsoft.Json（MIT）、websocket-sharp
（MIT）、Interop.MSHTML（.NET 自带）。

**构建**：`MSBuild.exe trade.csproj /p:Configuration=Release`，产物在 `bin\Release\`，绿色免安装。

**配置（重要）**：代码和仓库里都**不含任何服务器地址**。程序启动时读 exe 同目录的
`server.txt`——第一行是 http 接口地址，第二行是 websocket 地址。把 `server.txt.example`
复制成 `server.txt` 自己填。文件不存在时两个值都是空字符串，程序就只是连不上，不会回退到
某个写死的地址。

同样不含账号、令牌或密钥；登录在运行时完成，不在本地留存。

