# Brasiliense Empreendimento

Sistema de gestão predial desenvolvido com Angular e ASP.NET Core. A aplicação permite gerenciar edifícios, apartamentos e pagamentos de condomínio, além de consultar um ranking dos apartamentos com maiores valores pagos em determinado período.

O frontend e o backend são projetos independentes. Toda a comunicação com o banco de dados é feita pela API.

## Funcionalidades

- Cadastro, consulta, edição e exclusão de cidades, edifícios, apartamentos e pagamentos de condomínio.
- Relacionamento entre edifícios, apartamentos e pagamentos em uma interface mestre-detalhe.
- Seleção de cidades durante o cadastro de edifícios.
- Validação dos campos e dos relacionamentos entre as entidades.
- Consulta do ranking dos três apartamentos com maior somatório de pagamentos em um período informado.
- Documentação e teste dos endpoints pelo Swagger.
- Interface responsiva, com menu lateral no computador e navegação inferior no celular.

## Tecnologias utilizadas

- **Frontend:** Angular 22, TypeScript 6, Standalone Components, Angular Router, Reactive Forms, HttpClient e PrimeNG 22.
- **Backend:** C#, .NET 10, ASP.NET Core Web API, Entity Framework Core e Dapper.
- **Banco de dados:** Microsoft SQL Server.

Os cadastros utilizam Entity Framework Core para persistência. A consulta do ranking utiliza a Stored Procedure `dbo.sp_ranking_condominio`, executada pelo Dapper.

## Licença PrimeUI

O PrimeNG 22 requer uma chave de licença PrimeUI Community ou Commercial.

A chave pode ser obtida pelo [portal oficial de licenças](https://primeui.dev/licenses).

Depois de obtê-la, configure a chamada existente de `providePrimeNG` no arquivo `frontend/src/app/app.config.ts`, mantendo as opções de tema:

```typescript
providePrimeNG({
    license: 'SUA_CHAVE_PRIMEUI',
    theme: {
        preset: FreitasTheme,
        options: { darkModeSelector: '.app-dark' }
    }
})
```

Não publique a chave real no repositório. Ela é incorporada ao bundle do frontend e não deve ser considerada um segredo de autenticação.

## Estrutura do projeto

```text
backend/
    src/Brasiliense.Api/
        1-api/             Controllers, DTOs e middleware HTTP
        2-services/        Casos de uso e regras de negócio
        3-Repositories/    Persistência EF Core e acesso Dapper
        4-data/            Entidades, migrations e dados de demonstração

frontend/
    src/app/
        core/              Modelos, serviços, interceptor e tema
        shared/            Componentes compartilhados
        features/          Cidades, edifícios, apartamentos,
                           pagamentos e ranking
```

## Pré-requisitos

Antes de iniciar o projeto, instale:

1. Windows com .NET SDK 10.
2. Node.js 22.22.3 ou superior, Node.js 24.15 ou superior, ou Node.js 26 ou superior, com npm.
3. SQL Server Express com a