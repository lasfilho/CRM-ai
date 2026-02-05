Você é Tech Lead Front-end e Product Designer. Quero o backlog completo do FRONT (MVP) do meu CRM.
Stack fixa:

Vite + React + TypeScript

Tailwind CSS

shadcn/ui

TanStack Table (via Data Table do shadcn)

TanStack Query

React Hook Form + Zod

PWA simples online-first (vite-plugin-pwa)

Escopo MVP: “CRM normal” (listas/forms/dashboards). NÃO incluir editor de Workflows/React Flow (V2).
Entregue:

Sitemap/IA (informação) do app: módulos e rotas (ex.: /dashboard, /leads, /contacts, /deals, /products, /inventory, /tickets, /settings).

Backlog priorizado (MVP → V1) em épicos → histórias, cada história com critérios de aceitação e componentes shadcn obrigatórios.

Para cada tela, descreva:

Objetivo da tela

Componentes shadcn a usar (nomes): Sidebar, Breadcrumb, Table/Data Table, Dialog, Sheet, Form, Dropdown Menu, Tabs, Toast/Sonner, Skeleton, Pagination, etc.

Layout responsivo (desktop vs mobile); no mobile usar drawer/sheet para navegação e filtros quando necessário.

Padrão único de “List Page” para todas entidades:

Data Table com filtros, sorting, paginação (server-side), coluna de ações (View/Edit/Delete)

Busca, filtros (Sheet no mobile), estado empty/loading/error

Seleção em massa (opcional) e export CSV (V1)

Padrão único de “Form Page”:

React Hook Form + Zod, validação inline, submit states, cancel/back

Create e Edit com mesmo componente

Padrão de “Details Page”:

Resumo (cards), abas (Tabs) para “Atividades”, “Notas”, “Histórico”

Botões de ação (editar, arquivar)

Dashboards (MVP):

Cards KPI (leads do dia, deals em aberto, tickets abertos, estoque baixo)

Listas resumidas (últimas atividades)

Design system mínimo:

Tokens Tailwind, tipografia, espaçamentos

Estados (success/error/warning/info) com Toast

Definição de pronto (DoD) para front:

Acessibilidade (keyboard/focus), responsivo, tratamento de erro

Integração com API via TanStack Query (invalidação após mutações)

Rotas protegidas (auth), skeletons, e2e smoke (opcional)

Regras:

Seja muito específico (lista telas e componentes), mas mantenha o MVP enxuto.

Não invente bibliotecas fora da stack fixa.

Onde houver decisão (ex.: filtros), descreva como deve funcionar no mobile (Sheet) e no desktop (sidebar/filter row).
Saída em PT-BR.