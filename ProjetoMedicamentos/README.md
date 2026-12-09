# Projeto Controle de Medicamentos por Lotes — C# Console Application (.NET 8)

## Diagrama de Classes (Mermaid)

```mermaid
classDiagram
    class Medicamentos {
        -List~Medicamento~ listaMedicamentos
        +Medicamentos()
        +Adicionar(Medicamento medicamento) void
        +Deletar(Medicamento medicamento) bool
        +Pesquisar(Medicamento medicamento) Medicamento
    }

    class Medicamento {
        -int id
        -string nome
        -string laboratorio
        -Queue~Lote~ lotes
        +Medicamento()
        +Medicamento(int id, string nome, string laboratorio)
        +QtdeDisponivel() int
        +Comprar(Lote lote) void
        +Vender(int qtde) bool
        +ToString() string
        +Equals(object? obj) bool
    }

    class Lote {
        -int id
        -int qtde
        -DateTime venc
        +Lote()
        +Lote(int id, int qtde, DateTime venc)
        +ToString() string
    }

    Medicamentos "1" *-- "0..*" Medicamento : gerencia
    Medicamento "1" *-- "0..*" Lote : controla em fila FIFO (Queue)
```

## Como abrir no Visual Studio
1. Extraia o arquivo `ProjetoMedicamentos.zip`.
2. Abra o arquivo `ProjetoMedicamentos.sln` diretamente no Visual Studio.
3. Pressione `F5` ou `Ctrl + F5` para compilar e executar.
