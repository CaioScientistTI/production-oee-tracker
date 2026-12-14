# Rastreador de Qualidade de Linha de Produção — OEE (C#)

> **Disclaimer:** projeto independente de estudo, criado para portfólio. Não é afiliado, patrocinado ou endossado pela Bosch.

## Problema
Na indústria 4.0, o OEE (Overall Equipment Effectiveness) resume a
eficiência de uma linha em um número: quanto do tempo planejado virou
peças boas, na velocidade ideal. Gestores usam o OEE para priorizar
onde atacar perdas (paradas, lentidão ou refugo).

## O que demonstra
- C# moderno em .NET 8: records, pattern matching, nullable reference types
- Modelagem de domínio com validação de entradas e exceções claras
- Cálculo de Disponibilidade × Performance × Qualidade, com
  performance limitada a 100% (decisão de domínio documentada no código)
- Sem pacotes externos: autoteste embutido com `--self-test`

## Como rodar
```bash
dotnet run                 # relatório das linhas de exemplo
```

## Como testar
```bash
dotnet run -- --self-test
```

## Próximos passos
- Ler turnos de um CSV/JSON e gerar relatório por linha e por dia
- Persistir histórico (SQLite) e expor uma API ASP.NET Core mínima
- Testes com xUnit e integração contínua no GitHub Actions
