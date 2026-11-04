# .NET MAUI 8/9 -> 10: plano de migração reproduzível

> Este repositório é uma implementação **greenfield .NET MAUI 10**. Não contém
> uma aplicação Xamarin/MAUI antiga de produção nem comprova migração publicada.
> Abaixo estão o plano, os testes e os artefatos que seriam necessários para
> **executar e comprovar** uma migração real.

## 1. Inventário antes de alterar a aplicação

- Registrar `dotnet --info`, `dotnet workload list`, SDKs Android/iOS e versão de Xcode.
- Registrar dependências NuGet, versões Android API/target SDK, iOS deployment target.
- Mapear API breaks, APIs obsoletas, handlers personalizados, renderers legados e permissões.
- Medir tempo de cold start, CPU/memória, crash-free sessions e tempo de navegação.
- Registrar builds, assinaturas, certificados, publicação e rollback existentes.

## 2. Portabilidade

- Migrar TFM para `net10.0-android` / `net10.0-ios` e MAUI Controls >= 10.0.110.
- Atualizar e verificar pacotes/handlers; revisar mudanças de comportamento no `CollectionView` iOS.
- Revisar `CreateWindow` em vez da inicialização antiga baseada em `MainPage`.
- Validar configurações de lançamento iOS (scene lifecycle) segundo a versão de Xcode.
- Verificar armazenamento seguro: chaves Xamarin.Essentials não são automaticamente
  as mesmas do .NET MAUI (`Keychain` / `EncryptedSharedPreferences`).
- Atualizar design tokens, XAML, templates, componentes e customizações de `EntryHandler`.
- Analisar trimming, linking, AOT, reflection, serialização e permissões por plataforma.

## 3. Portas de qualidade antes da publicação

| Gate | Evidência obrigatória |
|---|---|
| Código | build Android e iOS, zero erro, warnings classificados |
| Funcional | login, logout, refresh, retry, perda de conexão, back/restore |
| Segurança | transporte TLS, pin ativo/backup, rotação, secure storage, MASVS |
| UX | VoiceOver/TalkBack, fontes dinâmicas, contraste, touch targets, loading |
| Performance | relatório antes/depois de startup, latência p95, memória e crash |
| Lojas | build assinado, testes de distribuição, staging/rollback e aprovações |

## 4. Rollback e rollout

Submeter em canal interno primeiro, depois cohorts de usuários. Monitorar crash,
falha de login, erros 4xx/5xx, rejeição por pin e volume transacional.
Documentar procedimento de rollback de release e compatibilidade do esquema local.
Rollback de App Store/Google Play não é instantâneo: planejar mitigação por feature flag
no backend e suporte ao cliente.

Referências: https://learn.microsoft.com/dotnet/maui/whats-new/dotnet-10
https://learn.microsoft.com/dotnet/maui/migration/secure-storage?view=net-maui-10.0
