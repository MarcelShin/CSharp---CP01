using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CheckPoint1;

internal static class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("=== CHECKPOINT 1 - FUNDAMENTOS C# - Turma  3ESPR ===\n");

        // ENTREGA ATÉ DIA 08/09 AS 23:59
        // Você deve criar um repositório público ou branch no github e me enviar o link pelo
        // teams antes do fim do prazo.
        // IMPORTANTE:
        // - Não haverá reposição do checkpoint.
        // - Fique atento ao prazo, nenhum trabalho será aceito após a data e vou me basear
        // - O link do seu git deve ser enviado no teams. A data e hora do recebimento do git será utilizada para verificar se foi enviado no prazo.
        // 

        // TODO: Implemente as chamadas de teste para demonstrar funcionamento
        // NÃO é obrigatório testar todos os caminhos/casos - apenas mostrar que funciona
        // Use valores de teste simples para validar cada implementação

        //  Treinem rodar o debugger.
        //  F9 - Coloca o breakpoint
        //  F10 - Passa sobre o método no passo a passo
        //  F11 - Entra nos métodos no passo a passo
        //  shift  + F11 - Volta do método



        Console.WriteLine("1. Testando DemonstrarTiposDados...");
        Console.WriteLine(DemonstrarTiposDados());

        Console.WriteLine("\n2. Testando CalculadoraBasica (SWITCH)...");
        Console.WriteLine(CalculadoraBasica(10, 5, '+'));
        Console.WriteLine(CalculadoraBasica(10, 5, '-'));
        Console.WriteLine(CalculadoraBasica(10, 5, '*'));
        Console.WriteLine(CalculadoraBasica(10, 5, '/'));
        Console.WriteLine(CalculadoraBasica(10, 5, '@'));

        Console.WriteLine("\n3. Testando ValidarIdade (IF/ELSE)...");
        Console.WriteLine(ValidarIdade(6));
        Console.WriteLine(ValidarIdade(16));
        Console.WriteLine(ValidarIdade(40));
        Console.WriteLine(ValidarIdade(91));

        Console.WriteLine("\n4. Testando ConverterString...");
        Console.WriteLine(ConverterString("123", "int"));
        Console.WriteLine(ConverterString("3.14", "double"));
        Console.WriteLine(ConverterString("true", "bool"));
        Console.WriteLine(ConverterString("abc", "int"));

        Console.WriteLine("\n5. Testando ClassificarNota (SWITCH)...");
        Console.WriteLine(ClassificarNota(9.1));
        Console.WriteLine(ClassificarNota(5.6));
        Console.WriteLine(ClassificarNota(3.0));
        Console.WriteLine(ClassificarNota(7.5));
        Console.WriteLine(ClassificarNota(14.7));

        Console.WriteLine("\n6. Testando GerarTabuada (FOR)...");
        Console.WriteLine(GerarTabuada(5));
        Console.WriteLine("\n");
        Console.WriteLine(GerarTabuada(7));

        Console.WriteLine("\n7. Testando JogoAdivinhacao (WHILE)...");
        Console.WriteLine(JogoAdivinhacao(50, new int[]{25, 75, 50}));

        Console.WriteLine("\n8. Testando ValidarSenha (DO-WHILE)...");
        Console.WriteLine(ValidarSenha("SenhaSegura@123"));
        Console.WriteLine(ValidarSenha("validarTeste"));

        Console.WriteLine("\n9. Testando AnalisarNotas (FOREACH)...");
        Console.WriteLine(AnalisarNotas(new double[]{8.5, 7.0, 9.2, 6.5, 10.0}));

        Console.WriteLine("\n10. Testando ProcessarVendas (FOREACH múltiplo)...");
        double[] vendas = { 500, 300, 700, 400, 200 };
        string[] categorias = { "A", "B", "A", "C", "B" };
        double[] comissoes = { 10, 7, 5 };
        string[] nomesCategorias = { "A", "B", "C" };
        string relatorio = ProcessarVendas(vendas, categorias, comissoes, nomesCategorias);
        Console.WriteLine(relatorio);

        Console.WriteLine("\n=== RESUMO: TODAS AS ESTRUTURAS FORAM TESTADAS ===");
        Console.WriteLine("✅ IF/ELSE: Testado na validação de idade");
        Console.WriteLine("✅ SWITCH: Testado na calculadora e classificação de notas");
        Console.WriteLine("✅ FOR: Testado na tabuada");
        Console.WriteLine("✅ WHILE: Testado no jogo de adivinhação");
        Console.WriteLine("✅ DO-WHILE: Testado na validação de senha");
        Console.WriteLine("✅ FOREACH: Testado na análise de notas e processamento de vendas");

        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }

    // =====================================================================
    // QUESTÃO 1 - VARIÁVEIS E TIPOS DE DADOS (10 pontos)
    // =====================================================================
    private static string DemonstrarTiposDados()
    {
        int inteiro = 42;
        double nDecimal = 3.14;
        bool nBooleano = true;
        char caracter = 'A';
        string texto = "Olá";

        return $"Inteiro: {inteiro}, Decimal: {nDecimal}, Booleano: {nBooleano}, Caractere: {caracter}, Texto: {texto}";

        //throw new NotImplementedException("Implementar DemonstrarTiposDados");
    }

    // =====================================================================
    // QUESTÃO 2 - OPERADORES ARITMÉTICOS (10 pontos)
    // =====================================================================
    private static double CalculadoraBasica(double num1, double num2, char operador)
    {
        // TODO: Implementar OBRIGATORIAMENTE usando SWITCH

        switch (operador)
        {
            case '+':
                return num1 + num2;
            case '-':
                return num1 - num2;
            case '*':
                return num1 * num2;
            case '/':
                return num1 / num2;
            default:
                return -1;
        }

        //throw new NotImplementedException("Implementar CalculadoraBasica com SWITCH");
    }

    // =====================================================================
    // QUESTÃO 3 - OPERADORES RELACIONAIS E LÓGICOS (10 pontos)  
    // =====================================================================
    private static string ValidarIdade(int idade)
    {
        if (idade < 0 || idade > 120)
            return "Idade inválida";
        else if (idade < 12)
            return "Criança";
        else if (idade >=12 && idade < 18)
            return "Adolescente";
        else if (idade >= 18 && idade <= 65)
            return "Adulto";
        else
            return "Idoso";

        //throw new NotImplementedException("Implementar ValidarIdade com IF/ELSE");
    }

    // =====================================================================
    // QUESTÃO 4 - CONVERSÃO DE TIPOS (10 pontos)
    // =====================================================================
    private static string ConverterString(string valor, string tipoDesejado)
    {
        if (tipoDesejado == "int")
        {
            if (int.TryParse(valor, out int resultadoInt))
            {
                return $"int: {resultadoInt}";
            }
            else
            {
                return $"Conversão impossível para {tipoDesejado}";
            }
        }
        else if (tipoDesejado == "double")
        {
            if (double.TryParse(valor, out double resultadoDouble))
            {
                return $"double: {resultadoDouble}";
            }
            else
            {
                return $"Conversão impossível para {tipoDesejado}";
            }
        }
        else if (tipoDesejado == "bool")
        {
            if (bool.TryParse(valor, out bool resultadoBool))
            {
                return $"bool: {resultadoBool}";
            }
            else
            {
                return $"Conversão impossível para {tipoDesejado}";
            }
        }
        else
        {
            return $"Tipo desconhecido: {tipoDesejado}";
        }

        //throw new NotImplementedException("Implementar ConverterString");
    }


    // =====================================================================
    // QUESTÃO 5 - ESTRUTURA CONDICIONAL SWITCH (10 pontos)
    // =====================================================================
    private static string ClassificarNota(double nota)
    {
        // TODO: Implementar usando switch (pode usar switch expression se conhecer)
        switch (nota)
        {
            case >= 9.0 and <= 10.0:
                return "Excelente";
            case >= 7.0 and < 8.9:
                return "Bom";
            case >= 5.0 and < 6.9:
                return "Regular";
            case >= 0.0 and < 4.9:
                return "Insuficiente";
            default:
                return "Nota inválida";
        }

        //throw new NotImplementedException("Implementar ClassificarNota");
    }

    // =====================================================================
    // QUESTÃO 6 - ESTRUTURA FOR (10 pontos)
    // =====================================================================
    private static string GerarTabuada(int numero)
    {
        if (numero < -0) return "Numero Inválido";

        string linhasTabuada = "";

        for (int i = 1; i <= 10; i++)
        {
            linhasTabuada += $"{numero} x {i} = {numero * i}\n";
        }

        return linhasTabuada.TrimEnd();

        //throw new NotImplementedException("Implementar GerarTabuada com FOR");
    }


    // =====================================================================
    // QUESTÃO 7 - ESTRUTURA WHILE (15 pontos)
    // =====================================================================

    private static string JogoAdivinhacao(int numeroSecreto, int[] tentativas)
    {
        int i = 0;
        string historico = "";
        bool acertou = false;

        while (i < tentativas.Length && !acertou) //Considerei 3 tentativas, dado o parametro da função.
        {
            int palpite = tentativas[i];
            historico += $"Tentativa {i + 1}: ";

            if (palpite < numeroSecreto)
            {
                historico += $"{palpite} está muito baixo";
            }
            else if (palpite > numeroSecreto)
            {
                historico += $"{palpite} está muito alto";
            }
            else
            {
                historico += $"{palpite} está correto!";
                acertou = true;
            }

            historico += "\n";
            i++;
        }

        return historico.TrimEnd();

        //throw new NotImplementedException("Implementar JogoAdivinhacao com WHILE");
    }

    // =====================================================================
    // QUESTÃO 8 - ESTRUTURA DO-WHILE (15 pontos)
    // =====================================================================
    private static string ValidarSenha(string senha)
    {
        if (senha == null)
            return "senha inválida";

        bool temCharNumero = false;
        bool temCharMaiscula = false;
        bool temCharEspecial = false;

        int idx = 0;
        if (senha.Length > 0)
        {
            do
            {
                char c = senha[idx];
                if (char.IsDigit(c)) temCharNumero = true;
                if (char.IsUpper(c)) temCharMaiscula = true;
                if ("!@#$%&*".IndexOf(c) >= 0) temCharEspecial = true;
                idx++;
            } while (idx < senha.Length);
        }

        var faltas = new System.Collections.Generic.List<string>();
        if (senha.Length < 8) faltas.Add("mínimo 8 caracteres");
        if (!temCharNumero) faltas.Add("ao menos 1 número");
        if (!temCharMaiscula) faltas.Add("ao menos 1 maiúscula");
        if (!temCharEspecial) faltas.Add("ao menos 1 caractere especial");

        return faltas.Count == 0 ? "Senha válida" : "Faltou: " + string.Join(",", faltas);

        //throw new NotImplementedException("Implementar ValidarSenha com DO-WHILE");
    }

    // =====================================================================
    // QUESTÃO 9 - ESTRUTURA FOREACH (15 pontos)
    // =====================================================================
    private static string AnalisarNotas(double[] notas)
    {
        if (notas == null || notas.Length == 0)
            return "Nenhuma nota para analisar";

        double 
        soma = 0, 
        maior = double.MinValue, 
        menor = double.MaxValue;

        int 
        aprovados = 0, 
        faA = 0, 
        faB = 0, 
        faC = 0, 
        faD = 0, 
        faF = 0;

        foreach (var n in notas)
        {
            soma += n;
            if (n > maior) maior = n;
            if (n < menor) menor = n;
            if (n >= 7.0) aprovados++;

            if (n >= 9.0 && n <= 10.0) 
                faA++;
            else if (n >= 8.0 && n < 9.0) 
                faB++;
            else if (n >= 7.0 && n < 8.0) 
                faC++;
            else if (n >= 5.0 && n < 7.0) 
                faD++;
            else 
                faF++;
        }

        double media = soma / notas.Length;

        return $"Média: {media:F2}\nAprovados: {aprovados}\nMaior: {maior:F1}\nMenor: {menor:F1}\nA: {faA}, B: {faB}, C: {faC}, D: {faD}, F: {faF}";

        //throw new NotImplementedException("Implementar AnalisarNotas com FOREACH");
    }

    // =====================================================================
    // QUESTÃO 10 - MULTIPLE FOREACH (DESAFIO) (20 pontos)
    // =====================================================================
    private static string ProcessarVendas(double[] vendas, string[] categorias, double[] comissoes, string[] nomesCategorias)
    {
        // Dicionários para acumular total de vendas e comissões por categoria
        var totalVendas = new Dictionary<string, double>();
        var totalComissoes = new Dictionary<string, double>();

        // Inicializa os dicionários com zero
        foreach (var categ in nomesCategorias)
        {
            totalVendas[categ] = 0;
            totalComissoes[categ] = 0;
        }

        // Percorre vendas e categorias simultaneamente
        for (int i = 0; i < vendas.Length; i++)
        {
            string categoria = categorias[i];
            double venda = vendas[i];

            // Adiciona ao total da categoria
            totalVendas[categoria] += venda;

            // Procura a comissão correspondente à categoria
            double percentualComissao = 0;
            int j = 0;
            foreach (var nomeCat in nomesCategorias)
            {
                if (nomeCat == categoria)
                {
                    percentualComissao = comissoes[j];
                    break;
                }
                j++;
            }

            totalComissoes[categoria] += venda * (percentualComissao / 100);
        }
        string relatorio = "";
        foreach (var categ in nomesCategorias)
        {
            relatorio += $"Categoria {categ}: Vendas R$ {totalVendas[categ]:F2}, Comissão R$ {totalComissoes[categ]:F2}\n";
        }

        return relatorio.TrimEnd();
    }


    // =====================================================================
    // MÉTODOS AUXILIARES (NÃO ALTERAR - APENAS PARA REFERÊNCIA)
    // =====================================================================

    /// <summary>
    /// Método de exemplo demonstrando diferença entre estático e de instância
    /// ESTÁTICO: Pertence à classe, não precisa criar objeto para usar
    /// </summary>
    private static void ExemploMetodoEstatico()
    {
        Console.WriteLine("Sou um método estático - chamado direto da classe");
    }

    /// <summary>
    /// Método de exemplo de instância (comentado pois não pode ser chamado do Main estático)
    /// DE INSTÂNCIA: Pertence ao objeto, precisa criar instância da classe
    /// </summary>
    /*
    void ExemploMetodoInstancia()
    {
        Console.WriteLine("Sou um método de instância - preciso de um objeto para ser chamado");
    }
    */
}