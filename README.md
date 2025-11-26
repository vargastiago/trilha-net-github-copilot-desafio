# Validador de Cartão de Crédito

Este é um simples aplicativo de console em C# para validar e identificar a bandeira de números de cartão de crédito. A validação é feita utilizando o [algoritmo de Luhn](https://en.wikipedia.org/wiki/Luhn_algorithm) e regras de prefixo e comprimento específicas de cada bandeira.

## Funcionalidades

- Valida o número do cartão de crédito usando o algoritmo de Luhn.
- Identifica a bandeira do cartão com base em seu número.
- Suporta uma variedade de bandeiras de cartão de crédito.

## Como Executar

1.  **Clone o repositório:**
    ```bash
    git clone <url-do-repositorio>
    cd trilha-net-github-copilot-desafio/CardValidator
    ```

2.  **Execute o projeto:**
    Você precisará do SDK do .NET instalado. Execute o seguinte comando no diretório `CardValidator`:
    ```bash
    dotnet run
    ```

3.  **Use o programa:**
    O programa solicitará que você insira um número de cartão de crédito. Após a inserção, ele exibirá a bandeira correspondente ou "Unknown" se o número for inválido ou a bandeira não for reconhecida. Digite `exit` para sair.

    ```
    Enter credit card number (or 'exit' to quit): 4024 0071 7909 3074
    Output: Visa
    ```

## Bandeiras Suportadas

- American Express
- Aura
- Discover
- Diners Club
- enRoute
- HiperCard
- JCB
- MasterCard
- Visa
- Voyager

## Estrutura do Projeto

-   `Program.cs`: Ponto de entrada do aplicativo. Lida com a entrada e saída do console.
-   `Services/`: Contém a lógica de negócio.
    -   `CardValidatorService.cs`: Serviço principal para identificar a bandeira do cartão com base em um conjunto de regras.
    -   `LuhnService.cs`: Implementa o algoritmo de Luhn para validar a soma de verificação do número do cartão.
-   `CardValidator.csproj`: Arquivo de projeto do C#.
