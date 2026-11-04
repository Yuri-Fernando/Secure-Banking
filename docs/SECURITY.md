# Modelo de ameaças e mapeamento OWASP MASVS (demonstração)

**Escopo real:** aplicativo educacional com dados sintéticos. Sem banco, credenciais
reais, integração Pix ou emissão de tokens. Não foi auditado, pentestado ou
certificado em OWASP MASVS.

| Ameaça | Controle / estado | Validação ainda necessária |
|---|---|---|
| Token em storage comum | `SecureStorageTokenVault` usa SecureStorage | device físico Android/iOS, backup/restore, migração de chave |
| MITM / CA comprometida | `PinnedApiClientFactory` verifica cadeia TLS padrão E SPKI SHA-256, com >=2 pins | simulação de interceptação, rotação e pinos expirados |
| Exfiltração por HTTP | Android `usesCleartextTraffic=false`; factory HTTPS only | ATS iOS e proxy/testes instrumentados |
| Replay e fraude | Sem transferência real; validação local ilustrativa | autenticação server-side, nonce/idempotency, limites e antifraude |
| Root/jailbreak | Não implementado | threat model, Play Integrity/App Attest e respostas graduadas |
| Engenharia reversa | Sem ofuscação/obfuscação validada | teste de linker/R8, symbols, mapping, secret scanning |
| Dados na tela e logs | saldo inicialmente oculto, sem token em log | screenshots/recents, acessibilidade e analytics no release |
| Controle de sessão | Adapter de token preparado; fluxo de autenticação real ausente | refresh token seguro, logout, expiração, MFA, biometria |

**Regras:** Nunca inserir segredos/pinos reais no GitHub. Nunca aceitar
`SslPolicyErrors` diferente de `None` para "fazer funcionar". Não usar
pinning com apenas um pin ou impedir rotação. Não considerar SecureStorage
uma defesa suficiente contra dispositivo comprometido. Fazer análise com
OWASP MASVS/MASTG e testes dinâmicos.

Referências:
- https://mas.owasp.org/MASVS/
- https://mas.owasp.org/MASTG/
- https://mas.owasp.org/MASWE/MASVS-NETWORK/MASWE-0028/
