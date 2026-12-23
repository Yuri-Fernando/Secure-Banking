# 🏦 Secure Banking — app bancário PJ em .NET MAUI 10, do painel sintético ao transporte com pinning SPKI

### C# · .NET 10 · .NET MAUI · XAML/MVVM · Android/iOS · SecureStorage · SPKI pinning · xUnit · GitHub Actions

[![ci](https://github.com/Yuri-Fernando/Secure-Banking/actions/workflows/ci.yml/badge.svg)](https://github.com/Yuri-Fernando/Secure-Banking/actions/workflows/ci.yml)
![testes](https://img.shields.io/badge/testes-10%2F10-0a8a0a)
![build android](https://img.shields.io/badge/build%20android-0%20erros-0a8a0a)
![versão](https://img.shields.io/badge/vers%C3%A3o-v0.2.0-4a5563) ![license](https://img.shields.io/badge/license-MIT-4a5563)

## Status

> 🟡 **Em desenvolvimento — build Android validado, execução em dispositivo pendente.**
> Domínio, serviço demo e pinning SPKI têm 10 testes xUnit aprovados; o app compila para Android
> (0 erros, 0 avisos). **Ainda não** foi executado em emulador/dispositivo, nem compilado para iOS,
> nem publicado em loja.

---

## Descrição / Contexto

Laboratório técnico independente para estudar a modernização de um aplicativo financeiro de pessoa jurídica
em .NET MAUI 10. O usuário vê um painel de conta com movimentações **sintéticas**, oculta/mostra o saldo e executa
uma **simulação local de Pix** com valor configurável — sem rede, autenticação ou transação real.

Demonstra arquitetura mobile: MVVM, injeção de dependência, segurança de transporte e de armazenamento.
Não é um app de produção nem processa operações bancárias reais.

---

## 🧭 Origem do Projeto

O código-fonte inicial (v0.1.0) foi escrito sem ambiente com .NET SDK: nada havia sido compilado ou testado. A v0.2.0 é a **primeira execução real** do projeto. Conclusões que
definiram esta versão:

1. Executar os testes revelou que o projeto de testes **não compilava** (faltava `using Xunit`).
2. Compilar o app revelou que o **namespace XAML `x` estava inválido** nos 5 arquivos `.xaml`; o check de CI da v0.1.0
   só fazia parse XML e não detectava isso.
3. Com isso corrigido, o app compila para Android e o CI passou a **compilar o app**, não só validar XML.

O histórico completo dos defeitos está em [docs/TEST_MATRIX.md](docs/TEST_MATRIX.md).

---

## 🎯 Objetivo

- Painel de conta com saldo ocultável e lista de movimentações sintéticas (MVVM testável).
- Simulação local de Pix com regras de validação (positivo, 2 casas decimais, saldo suficiente).
- Cliente HTTPS com **pinning SPKI SHA-256** (≥ 2 pins), sem nunca relaxar a validação TLS da plataforma.
- Armazenamento de token via `SecureStorage`, desacoplado da demo.
- Plano documentado de migração MAUI 8/9 → 10 e mapeamento de ameaças vs OWASP MASVS.

---

## 🔬 Linha de Pesquisa / Desenvolvimento

Arquitetura mobile em .NET MAUI · segurança de transporte (pinning, rotação de pins) · armazenamento seguro de
credenciais · testabilidade de ViewModels e serviços · modelagem de ameaças (MASVS) · planejamento de migração.

---

## 🏗️ Arquitetura

```mermaid
flowchart TB
    subgraph demo["Demo (ligada à UI)"]
        direction LR
        x["XAML<br/>DashboardPage"] ~~~ vm["DashboardViewModel"] ~~~ ds["DemoBankingService"] ~~~ core["MauiSecureBanking.Core<br/>modelos e regras Pix"]
    end
    subgraph integ["Trilha de integração (não conectada à UI)"]
        direction LR
        ss["ISecureStorage"] ~~~ tv["SecureStorage<br/>TokenVault"] ~~~ ab["Authenticated<br/>BankingApi"]
        pf["PinnedApi<br/>ClientFactory"] ~~~ tls["HTTPS / TLS / SPKI"]
    end
    demo ~~~ integ
```

| Módulo | Função | Teste |
|---|---|---|
| `Core/Models/BankingModels.cs` | modelos e `PixRules.Validate` | `BankingTests` (4 casos + 1) |
| `Core/Security/SpkiPinValidator.cs` | cálculo/comparação de pin SPKI SHA-256 em tempo constante | `BankingTests` |
| `Services/DemoBankingService.cs` | saldo/transações in-memory, `SemaphoreSlim` | `DemoBankingServiceTests` (4) |
| `Security/PinnedApiClientFactory.cs` | `HttpClient` HTTPS com TLS padrão **e** pin | não testado (requer endpoint TLS) |
| `Services/SecureStorageTokenVault.cs` | token no `SecureStorage` | não testado (requer dispositivo) |
| `ViewModels/DashboardViewModel.cs` | estado da tela, comandos | não testado (depende de `Command` do MAUI) |

---

## ⚙️ Funcionamento

1. `MauiProgram` registra serviços, ViewModel e página no contêiner de DI e customiza o `EntryHandler` por plataforma.
2. `DashboardViewModel.RefreshAsync` pede o `AccountSnapshot` ao `IBankingService` e popula as linhas formatadas em pt-BR.
3. O saldo começa oculto (`R$ ••••••`); `ToggleBalanceCommand` alterna a exibição.
4. `SimulatePixCommand` converte o valor, chama `SendPixAsync`; `PixRules` valida e `DemoBankingService` debita sob mutex.
5. O resultado vira mensagem de status ("SIMULADO. Nenhum dinheiro foi enviado.") e a lista é recarregada.

```mermaid
flowchart LR
    n0["Entrada do usuário"]
    n1["ViewModel"]
    n2["IBankingService"]
    n3["PixRules"]
    n4["Saldo/transação<br/>in-memory"]
    n5["Status + refresh"]
    n0 --> n1
    n1 --> n2
    n2 --> n3
    n3 --> n4
    n4 --> n5
```

---

## 🧠 Verificação / Modelagem

| Camada | O que prova | Resultado |
|---|---|---|
| `PixRules` | rejeita valor ≤ 0, > 2 casas decimais, > saldo; aceita valor válido | aprovado |
| `SpkiPinValidator` | pin estável para a mesma chave, distinto para outra, pin malformado não casa | aprovado |
| `DemoBankingService` | débito correto, estado intacto em erro, ordenação, **200 envios concorrentes nunca deixam saldo negativo** | aprovado |
| Compilação MAUI/XAML | XAML válido para o compilador MAUI (SourceGen) em Android | 0 erros, 0 avisos |

O oráculo da concorrência é independente do serviço: com saldo 6.842,35 e envios de 100,00, exatamente
`floor(6842,35 / 100) = 68` devem ter sucesso e o saldo final deve ser `inicial − 100·sucessos`.

---

## 🧪 Desenvolvimento Experimental

**Achados reais (não plantados)** — todos encontrados ao executar a v0.1.0 pela primeira vez:

| Sintoma | Causa real | Correção |
|---|---|---|
| `error CS0246: TheoryAttribute não encontrado` | xunit 2.9.3 não injeta `using Xunit` | `<Using Include="Xunit" />` no csproj de testes |
| `MAUIX2002 ... "Class"` e `InitializeComponent` inexistente | `xmlns:x` apontava para `.../2009/x` em vez de `.../2009/xaml` | corrigido nos 5 `.xaml`; CI agora compila o app |
| `AddDebug` não existe em `ILoggingBuilder` | pacote `Microsoft.Extensions.Logging.Debug` ausente | pacote adicionado |
| versões desencontradas (Controls 10.0.120 × Maui SDK 10.0.20) | `MauiVersion` fixado manualmente | pin removido; usa a versão do SDK |

Método: build do template oficial (`dotnet new maui`) no mesmo ambiente como controle — compilou sem erros,
o que isolou o defeito no projeto e não no ambiente.

---

## 🛠️ Tecnologias

**Linguagens:** C# 14 · XAML  
**Frameworks:** .NET 10 · .NET MAUI 10 (Android/iOS) · MVVM manual (`INotifyPropertyChanged`)  
**Segurança:** `SecureStorage` · pinning SPKI SHA-256 · TLS da plataforma · OWASP MASVS (referência)  
**Testes/CI:** xUnit 2.9.3 · GitHub Actions (testes + build Android)

---

## 📊 Resultados

| Métrica | Valor | Origem |
|---|---|---|
| Testes xUnit | 10 aprovados / 0 falhas | `dotnet test -c Release`, 2026-11-04 |
| Build Android (Debug) | 0 erros, 0 avisos | `dotnet build -f net10.0-android`, 1º build com restore ≈ 7m45s |
| Build iOS | não executado | exige macOS + Xcode |
| Execução em emulador/dispositivo | não executada | — |

Limites: o tempo de build inclui restore de pacotes e é de uma máquina só; não é benchmark. "Aprovado" nos
testes cobre domínio, serviço demo e pinning, não a UI nem a rede.

---

## 🖼️ Evidências

Ainda não há capturas de tela nem vídeo: o app não foi executado em emulador/dispositivo. Evidências textuais
(saída de build/teste) estão resumidas em [docs/TEST_MATRIX.md](docs/TEST_MATRIX.md).

---

## 🚀 Aplicações

Base de estudo para apps financeiros móveis em MAUI: padrão de transporte com pinning e rotação, armazenamento
de token, separação UI/serviço/domínio testável. Não é um produto.

---

## 🔭 Visão de Longo Prazo

```mermaid
flowchart LR
    n0["Demo sintética<br/>(hoje)"] -->|"build iOS +<br/>dispositivo"| n1["App verificado<br/>em plataformas"]
    n1 -->|"OAuth2/OIDC + PKCE<br/>mock API · TLS"| n2["Integração<br/>ponta a ponta"]
    n2 -->|"MASVS dinâmicos<br/>rotação de pin"| n3["Postura de<br/>segurança medida"]
```

| Passo | Detalhe |
|---|---|
| Demo → plataformas | Build iOS + execução em emulador/dispositivo |
| Plataformas → integração | OAuth2/OIDC + PKCE, mock API versionada, TLS staging |
| Integração → postura | Testes MASVS dinâmicos, rotação de pin testada |

---

## 🗺️ Roadmap

- **F0 — Código-fonte inicial (v0.1.0)** ✅ Concluída — modelos, MVVM, pinning, docs.
- **F1 — Primeira execução real (v0.2.0)** ✅ Concluída — 10 testes aprovados, build Android 0 erros, 4 defeitos corrigidos.
- **F2 — Execução em Android** ⏳ Planejada — emulador, capturas e vídeo.
- **F3 — iOS** ⏳ Planejada — exige macOS + Xcode.
- **F4 — Autenticação e API** ⏳ Planejada — OAuth2/OIDC com PKCE, mock API, testes sob TLS staging.
- **F5 — Segurança medida** ⏳ Planejada — MASVS/MASTG dinâmico, rotação de pin, acessibilidade.

---

## 🕓 Histórico e Mudanças

| Versão | Data | O que mudou |
|---|---|---|
| v0.1.0 | — | código-fonte inicial; nada compilado/testado |
| v0.2.0 | 2026-11-04 | testes e build executados; correção de 4 defeitos; testes do serviço demo; CI compila Android; documentação revisada |

---

## 🔮 Próximos Passos

**Concluídos nesta versão ✅** — testes executados; build Android; CI com job Android; testes de concorrência.

**Dependem de terceiros / hardware:** macOS + Xcode (iOS); emulador/dispositivo Android; endpoint HTTPS de staging com pins reais.

**Próximos técnicos ("o que eu faria numa v2"):** executar no emulador e registrar evidências; mover a lógica do
`DashboardViewModel` para testes sem dependência de `Command`; fluxo OAuth2/OIDC com PKCE; teste de interceptação
TLS (mitmproxy) validando que o pin rejeita a CA do proxy.

---

## ▶️ Como rodar localmente

**Pré-requisitos:** .NET SDK 10; para o app, workload `android` (e JDK 17 + Android SDK); iOS exige macOS + Xcode.

```powershell
# testes de domínio/serviço/segurança (sem workload mobile) — verificado
dotnet test tests/MauiSecureBanking.Core.Tests/MauiSecureBanking.Core.Tests.csproj -c Release

# build Android — verificado (0 erros)
dotnet workload install android
dotnet build src/MauiSecureBanking/MauiSecureBanking.csproj -f net10.0-android

# build iOS — NÃO verificado (requer macOS/Xcode)
dotnet build src/MauiSecureBanking/MauiSecureBanking.csproj -f net10.0-ios
```

| Ambiente | Testes | Build Android | Build iOS |
|---|---|---|---|
| Windows 11 (local) | ✅ verificado | ✅ verificado | ❌ não aplicável |
| Linux (GitHub Actions) | ✅ job `test-domain-security` | ✅ job `build-android` (CI verde) | — (TFM iOS só fora do Linux) |
| macOS | não verificado | não verificado | não verificado |

> Em pasta sincronizada (Google Drive/OneDrive), compile em diretório local: `bin/`/`obj/` geram milhares de
> arquivos pequenos.

---

## 📁 Estrutura do repositório

```text
Secure-Banking/
├── src/
│   ├── MauiSecureBanking/           # app MAUI (Android e iOS)
│   │   ├── Views/ · ViewModels/     # telas e lógica de apresentação
│   │   ├── Services/ · Security/    # serviços e proteção no dispositivo
│   │   └── Platforms/ · Resources/  # código por plataforma, ícones e estilos
│   └── MauiSecureBanking.Core/      # modelos, regras Pix e SpkiPinValidator, sem UI
├── tests/                           # MauiSecureBanking.Core.Tests: xUnit (10 testes)
├── docs/                            # SECURITY, MIGRATION e TEST_MATRIX
├── .github/workflows/               # ci.yml: testes e build Android
└── LICENSE · README.md
```

Não versionado (ver [`.gitignore`](.gitignore)): `bin/`, `obj/`, keystores, certificados, `.env` e `secrets.json`.

---

## 📚 Documentação

| Documento | Conteúdo |
|---|---|
| [docs/SECURITY.md](docs/SECURITY.md) | ameaças e controles vs OWASP MASVS (demonstração) |
| [docs/MIGRATION.md](docs/MIGRATION.md) | plano de migração MAUI 8/9 → 10 e gates |
| [docs/TEST_MATRIX.md](docs/TEST_MATRIX.md) | o que foi verificado, o que falta e os defeitos achados |

---

## ⚠️ Limitações

- **Não verificado nesta revisão:** execução em emulador/dispositivo, build iOS, `SecureStorage` real,
  pinning contra um servidor TLS, acessibilidade, performance, release assinado.
- `PinnedApiClientFactory`, `AuthenticatedBankingApi` e `SecureStorageTokenVault` não estão ligados à UI nem testados.
- O Pix é uma simulação in-memory; não há autenticação, antifraude nem integração com banco.
- Sem auditoria, pentest ou certificação MASVS. `docs/MIGRATION.md` é um plano, não uma migração real executada.

---

## Status

🟡 Em desenvolvimento — v0.2.0. 10 testes xUnit aprovados e build Android com 0 erros; execução em
dispositivo, iOS e publicação em loja pendentes.

---

## Contexto / Observações

Projeto independente, sem afiliação a empresa ou banco. Não há clientes reais, código proprietário, credenciais,
contas reais ou processamento bancário, nem publicação em lojas. Pins e endpoints de exemplo não são reais.

---

## 🔗 Projetos Relacionados

| Projeto | Relação |
|---|---|
| [Pix-Fraud-Decisioning-Lab](https://github.com/Yuri-Fernando/Pix-Fraud-Decisioning-Lab) | regras antifraude Pix; sem integração automática com este repo |
| [CyberLab](https://github.com/Yuri-Fernando/CyberLab) | segurança aplicada, separado deste laboratório mobile |
| [Transfer_Android](https://github.com/Yuri-Fernando/Transfer_Android) | automação ADB/Python; não é app Xamarin/MAUI |

---

## 🤖 Autor

**Yuri Fernando Dubbern**

Engenharia Elétrica · Ciência da Computação · Inteligência Artificial ·
Sistemas Embarcados · Projeto de Hardware · Pesquisa e Desenvolvimento

[LinkedIn](https://www.linkedin.com/in/yuridubbern) · [GitHub](https://github.com/Yuri-Fernando) · [Lattes](http://lattes.cnpq.br/7151392692642166) · [Linktree](https://linktr.ee/yuri.f.dubbern)

---

## Licença

MIT — ver [LICENSE](LICENSE).
