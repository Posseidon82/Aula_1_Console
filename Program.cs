// See https://aka.ms/new-console-template for more information

while (true)
{
    Console.WriteLine("Menu de aplicações");
    Console.WriteLine("");
    Console.WriteLine("1 - Calculadora");
    Console.WriteLine("2 - Conversor de temperaturas");
    Console.WriteLine("3 - Classificador de Números");
    Console.WriteLine("4 - Cadastro de aluno");
    Console.WriteLine("0 - Sair");
    Console.WriteLine("");
    Console.WriteLine("Digite a opção desejada e tecle ENTER:");
    var opcao = Console.ReadLine();

    Console.Clear();

    switch (opcao)
    {
        case "1":

            Console.WriteLine("*******Calculadora*******");
            Console.WriteLine("");

            double num1, num2;

            // Validação do primeiro número
            while (true)
            {
                Console.WriteLine("Digite o primeiro número e tecle ENTER:");
                var input1 = Console.ReadLine();
                if (double.TryParse(input1, out num1))
                    break;
                Console.WriteLine("Erro: Digite um número válido!");
            }

            Console.WriteLine("");

            // Validação do segundo número
            while (true)
            {
                Console.WriteLine("Digite o segundo número e tecle ENTER:");
                var input2 = Console.ReadLine();
                if (double.TryParse(input2, out num2))
                    break;
                Console.WriteLine("Erro: Digite um número válido!");
            }

            Console.WriteLine("");
            Console.WriteLine($"Os dois número informados foram {num1} e {num2}");

            // Cálculos
            Console.WriteLine("A soma dos dois números é: " + (num1 + num2).ToString("F2"));
            Console.WriteLine("A subtração dos dois números é: " + (num1 - num2).ToString("F2"));
            Console.WriteLine("A multiplicação dos dois números é: " + (num1 * num2).ToString("F2"));

            // Validação para divisão por zero
            if (num2 != 0)
            {
                Console.WriteLine("A divisão dos dois números é: " + (num1 / num2).ToString("F2"));
            }
            else
            {
                Console.WriteLine("A divisão dos dois números é: Indefinida (divisão por zero)");
            }

            Console.WriteLine("");
            Console.WriteLine("*******FIM*******");
            Console.WriteLine("");
            Console.WriteLine("Pressione ENTER para voltar ao menu principal...");
            Console.ReadLine();

            Console.Clear();
            break;

        case "2":

            Console.WriteLine("*******Conversor de temperaturas*******");
            Console.WriteLine("");
            Console.WriteLine("Selecione a conversão desejada:");
            Console.WriteLine("");
            Console.WriteLine("1 - Celsius para Fahrenheit");
            Console.WriteLine("2 - Fahrenheit para Celsius");
            Console.WriteLine("");

            string conversao;

            // Validação da opção de conversão
            while (true)
            {
                Console.WriteLine("Digite a opção desejada e tecle ENTER:");
                conversao = Console.ReadLine();
                if (conversao == "1" || conversao == "2")
                    break;
                Console.WriteLine("Erro: Digite 1 ou 2!");
            }

            Console.WriteLine($"A opção escolhida foi: {(conversao == "1" ? "Celsius para Fahrenheit" : "Fahrenheit para Celsius")}");
            Console.WriteLine("");

            double temperatura;

            // Validação da temperatura
            while (true)
            {
                Console.WriteLine("Digite a temperatura que deseja converter e tecle ENTER:");
                var tempInput = Console.ReadLine();
                if (double.TryParse(tempInput, out temperatura))
                    break;
                Console.WriteLine("Erro: Digite um número válido!");
            }

            double temperatura_convertida = 0;
            temperatura_convertida = conversao == "1" ? (temperatura * 9 / 5) + 32 : (temperatura - 32) * 5 / 9;
            Console.WriteLine("");
            Console.WriteLine($"A temperatura convertida é: {temperatura_convertida.ToString("F2")} {(conversao == "1" ? "°F" : "°C")}");
            Console.WriteLine("");
            Console.WriteLine("*******FIM*******");
            Console.WriteLine("");

            Console.WriteLine("Pressione ENTER para voltar ao menu principal...");
            Console.ReadLine();

            Console.Clear();
            break;

        case "3":

            Console.WriteLine("*******Classificador de Números*******");
            Console.WriteLine("");

            int numero_int;

            // Validação do número
            while (true)
            {
                Console.WriteLine("Digite um número e tecle ENTER:");
                var numInput = Console.ReadLine();
                if (int.TryParse(numInput, out numero_int))
                    break;
                Console.WriteLine("Erro: Digite um número inteiro válido!");
            }

            Console.WriteLine("");

            if (numero_int > 0)
            {
                Console.WriteLine("O número é positivo");
            }
            else if (numero_int < 0)
            {
                Console.WriteLine("O número é negativo");
            }
            else
            {
                Console.WriteLine("O número é zero");
            }

            Console.WriteLine("");
            if (numero_int % 2 == 0)
            {
                Console.WriteLine("O número é par");
            }
            else
            {
                Console.WriteLine("O número é ímpar");
            }
            Console.WriteLine("");
            Console.WriteLine("*******FIM*******");
            Console.WriteLine("");

            Console.WriteLine("Pressione ENTER para voltar ao menu principal...");
            Console.ReadLine();

            Console.Clear();
            break;

        case "4":

            Console.WriteLine("*******Cadastro de aluno*******");
            Console.WriteLine("");

            // Validação do nome
            string nome;
            while (true)
            {
                Console.Write("Digite o nome do aluno e tecle ENTER: ");
                nome = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nome))
                    break;
                Console.WriteLine("Erro: O nome não pode estar vazio!");
            }

            // Validação da idade
            int idade;
            while (true)
            {
                Console.Write("Digite a idade do aluno e tecle ENTER: ");
                var idadeInput = Console.ReadLine();
                if (int.TryParse(idadeInput, out idade) && idade > 0 && idade <= 120)
                    break;
                Console.WriteLine("Erro: Digite uma idade válida (1-120)!");
            }

            // Validação das notas
            double nota1, nota2, nota3;

            while (true)
            {
                Console.Write("Digite a nota 1 e tecle ENTER: ");
                var notaInput = Console.ReadLine();
                if (double.TryParse(notaInput, out nota1) && nota1 >= 0 && nota1 <= 10)
                    break;
                Console.WriteLine("Erro: Digite uma nota válida (0-10)!");
            }

            while (true)
            {
                Console.Write("Digite a nota 2 e tecle ENTER: ");
                var notaInput = Console.ReadLine();
                if (double.TryParse(notaInput, out nota2) && nota2 >= 0 && nota2 <= 10)
                    break;
                Console.WriteLine("Erro: Digite uma nota válida (0-10)!");
            }

            while (true)
            {
                Console.Write("Digite a nota 3 e tecle ENTER: ");
                var notaInput = Console.ReadLine();
                if (double.TryParse(notaInput, out nota3) && nota3 >= 0 && nota3 <= 10)
                    break;
                Console.WriteLine("Erro: Digite uma nota válida (0-10)!");
            }

            // Cálculo da média
            double media = (nota1 + nota2 + nota3) / 3;

            // Determinação da situação
            string situacao = media switch
            {
                >= 7 => "Aprovado",
                >= 5 => "Recuperação",
                _ => "Reprovado"
            };

            // Exibição do resultado
            Console.WriteLine("");
            Console.WriteLine("--- RESULTADO ---");
            Console.WriteLine("");
            Console.WriteLine($"Aluno: {nome} ({idade} anos) - Média: {media:F2} - {situacao}");

            Console.WriteLine("");
            Console.WriteLine("*******FIM*******");
            Console.WriteLine("");
            Console.WriteLine("Pressione ENTER para voltar ao menu principal...");
            Console.ReadLine();

            Console.Clear();
            break;

        case "0":
            Console.WriteLine("");
            Console.WriteLine("Saindo...");
            Console.WriteLine("");
            return;

        default:
            Console.WriteLine("");
            Console.WriteLine("Digite uma opção válida!");
            Console.WriteLine("Pressione ENTER para tentar novamente...");
            Console.ReadLine();
            Console.Clear();
            break;
    }
}

