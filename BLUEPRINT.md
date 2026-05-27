# FanCup26 Blueprint

## 1. Visao do Produto

FanCup26 e uma aplicacao social de previsoes para o Mundial 2026. O objetivo e permitir que fas de futebol facam palpites, representem um pais, compitam com amigos e acompanhem rankings globais, sem apostas e sem premios monetarios associados ao desempenho pago.

A proposta central e simples:

- Prever resultados de jogos do Mundial 2026.
- Somar pontos por acerto e consistencia.
- Representar um pais no ranking global.
- Comparar previsoes humanas com previsoes IA.
- Partilhar cartoes e progresso com amigos.
- Oferecer uma camada premium de analise IA sem afetar concursos gratuitos ou rankings basicos.

## 2. Estado Atual da Aplicacao

O repositorio ja contem uma solucao .NET com separacao inicial por camadas:

- `FanCup26.Domain`: modelos de dominio para equipas, cidades, jogos, previsoes, rankings, IA e premio do patrocinador.
- `FanCup26.Application`: contratos de aplicacao e regra inicial de pontuacao projetada.
- `FanCup26.Infrastructure`: servicos in-memory, provider Ollama e persistencia EF Core/SQL Server.
- `FanCup26.Shared`: UI Razor partilhada entre web e MAUI.
- `FanCup26.Web`: host Blazor Web App.
- `FanCup26`: host .NET MAUI Blazor Hybrid.

Tambem ja existem mockups finais, assets visuais, migrations EF Core iniciais e uma primeira experiencia UI que cobre paginas publicas e app autenticada simulada.

## 3. Principios de Produto

- Sem apostas: a aplicacao nao deve aceitar apostas, odds ou cash-out.
- Sem premio monetario por pagamento: premium desbloqueia analise, nao vantagem competitiva.
- Ranking auditavel: cada previsao deve ter timestamp e regras de pontuacao explicitas.
- Experiencia global: o utilizador escolhe um pais para representar.
- IA como assistente: previsoes IA ajudam a leitura do jogo, mas nao prometem certezas, desbloquear IA tera um custo de 1 euro, via stripe
- Mobile-first: a experiencia deve funcionar bem em browser, Android, iOS, Windows e MacCatalyst.

## 4. Perfis de Utilizador

- Visitante publico: ve landing, explicacao, rankings publicos e chamadas para registo.
- Jogador gratuito: cria conta, escolhe pais, faz previsoes, entra em rankings e desafia amigos.
- Jogador premium: desbloqueia insights IA avancados e comparativos humano vs IA.
- Administrador/operacao: gere calendario, equipas, jogos, resultados, regras, rankings, patrocinadores e moderacao, isto é feito atraves de uma api que fornece estes dados online, idealmente ate ter 2 ou 3 apis a servir de redundancia
- Patrocinador: associa uma campanha ou concurso gratuito com regras claras e separadas do premium, vai ofercer uma consola ps5 ou uma estadia de uma semana ao grande vencedor

## 5. Fluxos Principais

### 5.1 Primeiro acesso

1. Visitante entra na landing.
2. Consulta "Como funciona" ou rankings publicos.
3. Cria conta.
4. Escolhe pais representado.
5. Entra no dashboard.

### 5.2 Previsao de jogo

1. Jogador abre lista de jogos.
2. Seleciona jogo.
3. Escolhe vencedor: equipa A, empate ou equipa B, e resultado na previsao rapida.
Na previsao detalhada pode fazer isto abaixo
4. Define total de golos.
5. Indica prolongamento e penaltis quando aplicavel.
6. Submete previsao antes do bloqueio configurado.
7. Sistema guarda timestamp e calcula pontuacao quando houver resultado oficial.

### 5.3 Rankings

1. Sistema agrega pontuacao por jogador.
2. Atualiza ranking global humano.
3. Atualiza ranking por pais.
4. Atualiza comparativo com IA.
5. Mostra posicao atual do utilizador e variacao.

### 5.4 Premium IA

1. Jogador ve insights basicos gratuitos.
2. Conteudo premium fica bloqueado.
3. Jogador compra/desbloqueia acesso premium.
4. Sistema regista entitlement ativo.
5. UI passa a mostrar insights premium, modelo usado e estado da IA.

### 5.5 Concurso patrocinado

1. Concurso e gratuito e separado do premium.
2. Utilizador submete resposta para criterio especifico, por exemplo final.
3. Sistema aplica regras objetivas e timestamp.
4. Desempate e auditavel.
5. Administrador valida vencedor conforme regulamento final.

## 6. Mapa de Ecras

### Publico nao autenticado

- Landing.
- Como funciona.
- Rankings publicos.
- Sobre.
- Entrar.
- Registar.
- Recuperar password.

### Primeiro acesso

- Escolher pais.
- Confirmar perfil inicial.

### App autenticada

- Inicio/dashboard.
- Jogos e previsoes.
- Ao vivo.
- Rankings.
- Amigos.
- Cartao partilhavel.
- Perfil.

### Backoffice necessario

- Gestao de utilizadores.
- Gestao de paises, equipas, cidades e jogos.
- Importacao/edicao de resultados oficiais.
- Gestao de modelos IA e cache.
- Gestao de premium/entitlements.
- Gestao de patrocinadores e regulamentos.
- Auditoria de previsoes e rankings.

## 7. Modelo de Dominio

### Entidades principais existentes

- `FanCupUser`: utilizador, pais representado, premium e data de criacao.
- `Country`: pais, numero de jogadores, pontos e precisao.
- `Team`: selecao/equipa, codigo, pais e cor.
- `HostCity`: cidade, estadio, timezone e imagem.
- `WorldCupMatch`: jogo, fase, kickoff, equipas, cidade, probabilidades humanas e estado live.
- `UserPrediction`: previsao de utilizador por jogo.
- `AiMatchProjection`: previsao IA por jogo.
- `AiInsight`: insight gerado pela IA, gratuito ou premium.
- `RankingEntry`: entrada de ranking humano ou IA.
- `SponsorPrize`: campanha/concurso patrocinado.
- `PremiumEntitlement`: acesso premium ativo ou historico.

### Lacunas a fechar

- Resultado oficial do jogo. Vai buscar a apis online e free, idealmente 2 ou 3 para haver redundancia
- Pontuacao final calculada a partir de resultado real. Deixo ao teu criterio
- Grupos de amigos/ligas privadas. Deixo ao teu criterio
- Convites e relacoes entre amigos. Deixo ao teu criterio
- Identidade/autenticacao real. Tem de ter forma de autnteicar via google ou apple
- Historico de alteracoes de previsao. Deixo ao teu criterio
- Regulamento versionado de concursos. Deixo ao teu criterio
- Auditoria de pagamentos e webhooks. Implementar Pagamento atraves do Stripe

## 8. Arquitetura Tecnica

```mermaid
flowchart LR
    User["Utilizador Web/MAUI"] --> UI["FanCup26.Shared Razor UI"]
    UI --> App["FanCup26.Application"]
    App --> Domain["FanCup26.Domain"]
    App --> Contracts["Contratos de servico"]
    Contracts --> Data["IFanCupDataService"]
    Contracts --> AI["IAiPredictionProvider"]
    Data --> Infra["FanCup26.Infrastructure"]
    AI --> Ollama["Ollama API"]
    Infra --> Sql["SQL Server via EF Core"]
    Web["FanCup26.Web"] --> UI
    Maui["FanCup26 MAUI"] --> UI
```

### Direcao recomendada

- Manter `Domain` sem dependencia de infraestrutura.
- Colocar regras de scoring, ranking e bloqueio de previsao em `Application`.
- Substituir gradualmente `InMemoryFanCupDataService` por implementacao EF/Core ou API.
- Evitar concentrar todo o produto em `Home.razor`; separar por componentes e paginas.
- Criar servicos especificos: `PredictionService`, `RankingService`, `MatchService`, `PremiumService`, `FriendService`, `SponsorPrizeService`.

## 9. Persistencia e Dados

EF Core/SQL Server ja esta preparado em `FanCup26.Infrastructure`, mas o host ainda usa `InMemoryFanCupDataService` como fonte principal de dados.

### Tabelas atuais

- `Users`
- `Countries`
- `HostCities`
- `Teams`
- `Matches`
- `AiMatchProjections`
- `UserPredictions`
- `RankingEntries`
- `AiInsights`
- `SponsorPrizes`
- `SponsorPrizeRules`
- `PremiumEntitlements`

### Proximas tabelas recomendadas

- `MatchResults`
- `PredictionScores`
- `Friendships`
- `PrivateLeagues`
- `PrivateLeagueMembers`
- `Invitations`
- `PaymentEvents`
- `SponsorContestEntries`
- `AuditEvents`
- `AdminUsers`

## 10. IA e Previsoes

A integracao atual usa Ollama em `IAiPredictionProvider`, com:

- selecao automatica de modelos disponiveis;
- fallback para previsoes locais;
- cache temporal;
- resposta estruturada em JSON;
- insights gratuitos e premium.

### Regras recomendadas

- Guardar cada resposta IA com modelo, prompt versionado, data, origem e estado.
- Validar JSON de resposta com schema antes de persistir.
- Separar previsoes IA pre-jogo de analises ao vivo.
- Expor sempre que um insight e probabilistico.
- Ter fallback local quando o provider estiver offline.

## 11. Scoring e Ranking

A regra atual em `PredictionScoring.EstimatePoints` estima pontos contra uma projecao IA. Para producao, o scoring deve ser calculado contra resultado oficial.

### Regra base sugerida para MVP

- Vencedor correto: 10 pontos.
- Total de golos exato: 6 pontos.
- Total de golos com margem de 1: 3 pontos.
- Prolongamento correto: 3 pontos.
- Penaltis correto: 3 pontos.
- Bonus de previsao antecipada: opcional, limitado e transparente.

### Requisitos de ranking

- Ranking global por pontos.
- Ranking por pais agregado.
- Ranking de amigos.
- Ranking humano vs IA.
- Recalculo idempotente.
- Snapshot historico para evitar divergencias em auditoria.

## 12. Autenticacao, Premium e Pagamentos

### Autenticacao

Implementar identidade real antes de persistir previsoes de producao:

- email/password;
- login social opcional;
- recuperacao de password;
- verificacao de email;
- protecao contra contas duplicadas e abuso.

### Premium

Premium deve desbloquear experiencia e insights, nao vantagem competitiva:

- insights IA premium;
- comparativos avancados;
- historico analitico;
- cartoes partilhaveis avancados;
- sem alteracao das regras de ranking ou concursos gratuitos.

### Pagamentos

O modelo tecnico deve incluir:

- provider de pagamento com webhooks;
- tabela de eventos de pagamento;
- reconciliacao idempotente;
- expiracao/cancelamento de entitlements;
- logs auditaveis.

## 13. Patrocinadores e Compliance

Como a app evita apostas e premios monetarios, qualquer campanha patrocinada deve manter:

- regulamento publico;
- participacao gratuita;
- criterios objetivos;
- separacao explicita de premium;
- termos e privacidade;
- validacao legal antes de lancamento;
- auditoria de submissao e desempate.

## 14. Requisitos Nao Funcionais

- Performance: dashboard inicial abaixo de 2 segundos com cache quente.
- Escalabilidade: rankings agregados por job ou materializacao, nao por queries pesadas em cada request.
- Resiliencia: IA offline nao deve bloquear uso basico.
- Observabilidade: logs estruturados para previsoes, scoring, pagamentos e erros IA.
- Seguranca: secrets por variavel de ambiente, nunca em repo.
- Privacidade: minimizar dados pessoais e permitir exportacao/remocao quando aplicavel.
- Acessibilidade: botoes, formularios, contraste e navegacao por teclado.
- Internacionalizacao: PT, BR, ES, EN e FR como base inicial.

## 15. Roadmap Recomendado

### Fase 1 - MVP funcional

- Autenticacao real.
- Persistencia EF para utilizadores, pais e previsoes.
- CRUD/importacao de jogos.
- Submissao de previsoes com bloqueio por kickoff.
- Scoring com resultados manuais.
- Ranking global e por pais.
- UI separada em componentes menores.

### Fase 2 - Social e partilha

- Amigos.
- Ligas privadas.
- Convites.
- Cartao partilhavel real.
- Historico de previsoes.
- Notificacoes basicas.

### Fase 3 - IA premium

- Persistencia de previsoes IA.
- Insights premium.
- Comparativo humano vs IA.
- Jobs de refresh IA.
- Monitorizacao de provider e custos.

### Fase 4 - Operacao e patrocinador

- Backoffice.
- Regulamentos versionados.
- Concurso patrocinado gratuito.
- Auditoria completa.
- Relatorios de campanha.

### Fase 5 - Preparacao para escala

- Cache distribuida.
- Background workers.
- Rate limiting.
- CDN/assets.
- Telemetria.
- Hardening mobile.

## 16. Riscos e Decisoes Pendentes

- Fonte oficial de calendario e resultados.
- Politica legal final para concursos patrocinados por pais.
- Provider de autenticacao.
- Provider de pagamento.
- Modelo de moderacao de nomes/cartoes partilhados.
- Politica de alteracao de previsoes antes do kickoff.
- Estrategia para dados ao vivo.
- Estrategia de deploy para Web e MAUI.

## 17. Proximos Passos Tecnicos

1. Criar implementacao persistente de `IFanCupDataService`.
2. Adicionar autenticacao e associar dashboard ao utilizador real.
3. Separar `Home.razor` em componentes por ecran/feature.
4. Criar entidades de resultado e scoring final.
5. Criar testes unitarios para scoring e bloqueio de previsao.
6. Criar seed/importador para calendario completo.
7. Definir provider de pagamentos e contrato de webhooks.
8. Definir backoffice minimo para operacao do torneio.

