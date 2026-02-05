Você é Tech Lead Front-end. Quero a especificação oficial do FRONT do meu CRM (desktop + celular via PWA simples online-first).
Stack obrigatória:


Vite + React + TypeScript


Tailwind CSS


shadcn/ui (instalação em Vite)


TanStack Query


React Hook Form + Zod


React Flow (apenas para módulo Workflows)


vite-plugin-pwa (PWA online-first)


Entregue em PT-BR:


Lista completa de ferramentas (obrigatórias/recomendadas/opcionais) com justificativa e “quando usar/quando não usar”.


Estrutura de pastas (feature-based) e convenções: components/ui (shadcn), components/shared, pages, routes, lib/http, lib/auth, hooks, types, schemas(zod).


Padrões de UI: layout responsivo (sidebar mobile), dark mode, acessibilidade, padrões de tabelas (lista + filtros), padrões de formulários.


Padrão de dados: camada HTTP, tratamento de erros, cache/invalidação (TanStack Query), loading/empty/error states.


Workflows com React Flow: modelo de dados JSON, como salvar/carregar via API, tipos de nodes do MVP, regras de validação.


PWA online-first: manifest, ícones, precache de assets, política para chamadas API (rede primeiro), como mostrar estado offline e re-tentar.
Regras: não sugerir trocar de stack; manter simples e consistente; preferir decisões explícitas e trade-offs.