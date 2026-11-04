# Matriz de testes

Última verificação: 2026-11-04 · .NET SDK 10.0.201 · Microsoft.Maui.Sdk 10.0.20 · workload `android` 36.1.30 (Windows 11).

| Teste | Android | iOS | Estado |
|---|---|---|---|
| Regras Pix de exemplo, valores inválidos (`PixRules`) | não depende de device | não depende de device | **executado: aprovado** (xunit) |
| Pin SPKI estável/distinto com dois certificados (`SpkiPinValidator`) | não depende de device | não depende de device | **executado: aprovado** (xunit) |
| `DemoBankingService`: ordenação, débito, estado inalterado em erro, concorrência sem saldo negativo | não depende de device | não depende de device | **executado: aprovado** (xunit, 4 testes) |
| Total da suíte `MauiSecureBanking.Core.Tests` | — | — | **10/10 aprovados**, 0 falhas |
| Compilação MAUI + XAML (SourceGen) | `dotnet build -f net10.0-android`: **0 erros, 0 avisos** (Debug, 1º build com restore ≈ 7m45s) | **não compilado** (exige macOS + Xcode) | Android verificado; iOS pendente |
| Inicialização + interface | emulador/dispositivo necessário | simulador/Mac necessário | pendente |
| SecureStorage reinício/backup restore | dispositivo necessário | dispositivo necessário | pendente |
| TLS pin rotation/backup pin | ambiente HTTPS staging | ambiente HTTPS staging | pendente |
| Handler `Entry` nativo | Android | iOS | pendente (compila no Android; comportamento visual não verificado) |
| TalkBack/VoiceOver | Android | iOS | pendente |
| Build e assinatura de release | Keystore | certificados Apple | pendente |
| App Store e Google Play | Play Console | App Store Connect | não publicado |

## Defeitos encontrados ao executar pela primeira vez (v0.1.0 → v0.2.0)

Na v0.1.0 nenhum teste e nenhum build tinham sido executados. Executá-los revelou:

1. **Projeto de testes não compilava** — faltava `using Xunit` (xunit 2.9.3 não o injeta). Corrigido com `<Using Include="Xunit" />`.
2. **Namespace XAML `x` inválido** — os 5 arquivos `.xaml` declaravam `http://schemas.microsoft.com/winfx/2009/x` em vez de `.../2009/xaml`. O compilador MAUI não resolvia `x:Class`/`x:Key` (erro `MAUIX2002`, `InitializeComponent` inexistente). O check do CI antigo só fazia *parse XML*, que passava; por isso o erro não era detectado. Agora o CI compila o app Android.
3. **`AddDebug` sem pacote** — faltava `Microsoft.Extensions.Logging.Debug`.
4. **`MauiVersion` fixado em 10.0.120** enquanto o Maui SDK instalado era 10.0.20; removido o pin (usa a versão do SDK) e `MauiXaml Update` redundantes.
