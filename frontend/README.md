# Frontend - ControleGastos (Vue 3 + Vite)

Este repositório contém o frontend em Vue 3 para o backend de ControleGastos.

## Objetivo
- Fornecer uma interface segura e moderna para consumir as APIs do backend.
- Implementar melhores práticas: separação de responsabilidades, comentários JSDoc, configuração via variáveis de ambiente e atenção a segurança.

## Comandos principais
```bash
# Instalar dependências
npm install

# Rodar em modo desenvolvimento
npm run dev

# Build para produção
npm run build

# Pré-visualizar build
npm run preview
```

## Estrutura criada
- `package.json` - manifesto do projeto com scripts
- `vite.config.js` - configuração do Vite
- `index.html` - ponto de entrada
- `src/main.js` - bootstrap da aplicação e router
- `src/App.vue` - componente raiz
- `src/services/expenseService.js` - serviço para chamar APIs (axios)
- `src/components/DataGrid.vue` - grid genérico com ordenação e filtragem
- `src/views/ExpensesList.vue` - tela de listagem de despesas
- `docs/` - documentação adicional

## Componentes usados e instruções de implementação/customização

### DataGrid.vue
- Props:
  - `data` (Array): dados a exibir.
  - `columns` (Array): colunas com objetos `{ key, label, type? }`. `type` pode ser `date` ou `currency`.
  - `showFilter` (Boolean): exibe campo de filtro global.
- Ordenação: clique no cabeçalho alterna entre asc/desc.
- Filtragem: campo global que filtra todos os campos das colunas.
- Customização recomendada:
  - Para trocar o formato de `currency`, ajustar `Intl.NumberFormat` no método `formatCell`.
  - Para paginação, ajustar `pageSize` select no cabeçalho do grid. O `DataGrid` já suporta paginação e filtros por coluna.

### Autenticação (Fluxo Google + JWT)

Este frontend integra-se ao backend que expõe endpoints de autenticação em `/api/auth`.

- Para login com email/senha: POST `/api/auth/login` com `{ email, password }`. Retorna `{ token }`.
- Para login com Google: o frontend abre `/api/auth/google-login` em um popup. Após autenticação o backend retorna um pequeno HTML que envia o JWT ao `window.opener` via `postMessage`. O frontend captura a mensagem e salva o token em `sessionStorage` (via `authService`).

Recomendações de segurança:
- Ideal: backend definiu cookie HttpOnly seguro com o token para evitar armazenamento no client. Aqui usamos `sessionStorage` para simplicidade.
- Sempre proteger rotas do frontend usando checagem de autenticação (o projeto já inclui um guard de rota simples em `src/main.js`).

### ExpenseFormModal.vue

- `ExpenseFormModal` é um modal simples para criar/editar despesas. Possui validação básica (descrição, data, valor > 0).
- Emits:
  - `save` com o objeto despesa para persistência.
  - `close` fecha o modal.

Customização:
- Substitua validação por bibliotecas como Vuelidate ou vee-validate para regras avançadas.
- Troque o modal por um componente de UI (Bootstrap, Vuetify, etc.) para aparência profissional.

## Como usar os novos recursos (resumo rápido)

1. Rodar backend (aspnetcore) e apontar `VITE_API_BASE_URL` para a URL do backend.
2. No frontend, instalar dependências e rodar em dev:

```bash
cd frontend
npm install
npm run dev
```

3. Acessar `http://localhost:5173` (ou porta que o vite iniciar). Ao acessar a home, se não autenticado será redirecionado para `/login`.
4. Para login com Google clique em "Entrar com Google" — um popup abrirá e, ao concluir o login, o token será enviado ao frontend automaticamente.

## Referências adicionais (autenticação e segurança)
- Como implementar login via popup e postMessage: https://developer.mozilla.org/en-US/docs/Web/API/Window/postMessage
- Boas práticas para JWT: https://auth0.com/docs/security
- Armazenamento de tokens em SPAs: https://owasp.org/www-project-cheat-sheets/cheatsheets/JSON_Web_Token_Cheat_Sheet_for_Java.html

### ExpensesList.vue
- Usa `DataGrid` e `expenseService`.
- Substitua o `demo-user` por um usuário autenticado via JWT quando integrar com autenticação real.
- Ações (editar/remover) estão previstas como slots; implemente navegação/modal conforme a UI escolhida.

## Segurança e melhores práticas
- Nunca comite credentials (client secrets, JWT keys) em arquivos.
- Use `VITE_API_BASE_URL` para apontar para a URL da API em produção.
- Ao integrar autenticação, armazene tokens de forma segura (preferir HttpOnly cookies) para evitar XSS.
- Habilite CORS apenas para origens necessárias no backend.

## Links de referência
- Vite: https://vitejs.dev/
- Vue 3: https://vuejs.org/
- Vue Router: https://router.vuejs.org/
- Axios: https://axios-http.com/
- Segurança: OWASP Cheat Sheet Series - https://cheatsheetseries.owasp.org/
- Autenticação JWT best practices: https://auth0.com/learn/json-web-tokens/

## Como integrar com o backend
- Defina a variável de ambiente `VITE_API_BASE_URL` apontando para o endereço onde a API está rodando (por exemplo `http://localhost:5000`).
- Atualize chamadas no `expenseService.js` caso seus endpoints diferirem.

## Próximos passos sugeridos
- Implementar autenticação com Google/JWT no frontend (ex.: botão de login, gerenciar tokens).
- Criar tela de formulário para criação/edição de despesas com validação.
- Adicionar testes unitários para componentes com Vitest ou Jest.

---
README criado em formato compatível com o backend. Para mais detalhes de cada componente, consulte os JSDoc presentes nos arquivos em `src/`.
