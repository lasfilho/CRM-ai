Você é Tech Lead Fullstack (.NET + React). Eu tenho um CRM (MVP) com páginas de lista e formulários.
Front stack fixa:


Vite + React + TypeScript


shadcn/ui Data Table (TanStack Table)


TanStack Query
Objetivo: definir contratos de API (DTOs + query params + responses) que suportem server-side pagination, sorting, filtering e sejam fáceis de consumir no TanStack Query.


Entregue:


Um padrão único para endpoints de lista:


Query params: pageIndex (0-based), pageSize, sort (multi-sort opcional), globalSearch, filters (por coluna, com operador).


Exemplo de URL para Leads/Deals/Products.




Um padrão único de resposta paginada:


items: T[]


pageIndex, pageSize, totalCount, totalPages


sort aplicado e filtros aplicados (ecoar para debug)




Especifique o “modelo de filtros” compatível com TanStack Table:


Explique como mapear ColumnFiltersState e SortingState do TanStack Table para query params no backend (sem depender de lib específica).


Operadores mínimos: eq, contains, startsWith, gte, lte, in, between (datas).




Defina DTOs (request/response) para CRUD dos módulos do MVP:


Leads, Contacts, Deals, Products, StockMovements, Tickets


Para cada um: CreateRequest, UpdateRequest, Response




Convenções .NET:


Usar ProblemDetails para erros


Validations (400), Unauthorized (401), Forbidden (403), NotFound (404), Conflict (409)




Convenções de front:


Como montar queryKey do TanStack Query para listas (incluindo paginação/sort/filter)


Quando usar invalidateQueries vs atualizar cache manualmente




Regras:


Paginação e filtros DEVEM ser server-side (por causa de CRM com muitos registros).


Não inventar GraphQL; usar REST.


Escrever exemplos concretos de request/response JSON.




Referências técnicas que você deve respeitar:


TanStack Table suporta paginação server-side (“manual pagination”) e você deve assumir pageIndex 0-based.


TanStack Table tem estados de column filtering e sorting que o front mantém e envia ao backend.


shadcn/ui Data Table é uma composição sobre TanStack Table e costuma incluir sorting/filtering/pagination como tópicos principais.
Produza a especificação em PT-BR.