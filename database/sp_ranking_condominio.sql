SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE dbo.sp_ranking_condominio
    @dt_inicio smalldatetime,
    @dt_termino smalldatetime
AS
BEGIN
    SET NOCOUNT ON;

    IF @dt_inicio IS NULL OR @dt_termino IS NULL
        THROW 50001, 'Informe as datas inicial e final do período.', 1;

    IF @dt_inicio > @dt_termino
        THROW 50002, 'A data inicial deve ser anterior ou igual à data final.', 1;

    IF OBJECT_ID('tempdb.dbo.#tbl_cidades') IS NOT NULL
        DROP TABLE #tbl_cidades;

    SELECT
        C.CODIGO_CIDADE,
        C.NOME_CIDADE,
        C.ESTADO
    INTO #tbl_cidades
    FROM TABELA_CIDADE AS C;

    IF OBJECT_ID('tempdb.dbo.#tbl_edificios') IS NOT NULL
        DROP TABLE #tbl_edificios;

    SELECT
        E.CODIGO_EDIFICIO,
        E.NOME_EDIFICIO,
        E.ANDARES,
        E.CODIGO_CIDADE,
        C.NOME_CIDADE,
        C.ESTADO
    INTO #tbl_edificios
    FROM TABELA_EDIFICIO AS E
    INNER JOIN #tbl_cidades AS C
        ON E.CODIGO_CIDADE = C.CODIGO_CIDADE;

    IF OBJECT_ID('tempdb.dbo.#tbl_apartamentos') IS NOT NULL
        DROP TABLE #tbl_apartamentos;

    SELECT
        A.CODIGO_APARTAMENTO,
        A.CODIGO_EDIFICIO,
        E.NOME_EDIFICIO,
        A.METRAGEM,
        A.ANDAR,
        A.NUMERO_QUARTOS,
        E.NOME_CIDADE,
        E.ESTADO
    INTO #tbl_apartamentos
    FROM TABELA_APARTAMENTO AS A
    INNER JOIN #tbl_edificios AS E
        ON A.CODIGO_EDIFICIO = E.CODIGO_EDIFICIO;

    IF OBJECT_ID('tempdb.dbo.#tbl_pagamentos_condominios') IS NOT NULL
        DROP TABLE #tbl_pagamentos_condominios;

    SELECT
        P.CODIGO_APARTAMENTO,
        SUM(P.VALOR_PAGAMENTO) AS VALOR_PAGAMENTO
    INTO #tbl_pagamentos_condominios
    FROM TABELA_PAGAMENTOS_CONDOMINIO AS P
    WHERE P.DATA_PAGAMENTO >= @dt_inicio
      AND P.DATA_PAGAMENTO < DATEADD(DAY, 1, CAST(@dt_termino AS date))
    GROUP BY P.CODIGO_APARTAMENTO;

    SELECT TOP (3)
        A.CODIGO_APARTAMENTO AS CodigoApartamento,
        A.CODIGO_EDIFICIO AS CodigoEdificio,
        A.NOME_EDIFICIO AS NomeEdificio,
        A.METRAGEM AS Metragem,
        A.ANDAR AS Andar,
        A.NUMERO_QUARTOS AS NumeroQuartos,
        A.NOME_CIDADE AS NomeCidade,
        A.ESTADO AS Estado,
        CAST(P.VALOR_PAGAMENTO AS decimal(18,2)) AS TotalPago
    FROM #tbl_pagamentos_condominios AS P
    INNER JOIN #tbl_apartamentos AS A
        ON P.CODIGO_APARTAMENTO = A.CODIGO_APARTAMENTO
    ORDER BY
        P.VALOR_PAGAMENTO DESC,
        A.CODIGO_APARTAMENTO ASC;
END
GO
