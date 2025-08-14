using System.Globalization;

Console.WriteLine("Escolha a opção:");

Console.WriteLine("");

Console.WriteLine("1) Informe o nome e uma mensagem de boas vindas personalizada para ser exibida.");
Console.WriteLine("2) Concatenar um nome e um sobrenome e exibir o nome completo.");
Console.WriteLine(@"3) Crie um programa com 2 valores do tipo double já declarados que retorne:
    - A soma entre esses dois números;
    - A subtração entre os dois números;
    - A multiplicação entre os dois números;
    - A divisão entre os dois números (vale uma verificação se o segundo número é 0!);
    - A média entre os dois números.");
Console.WriteLine("4) Digitar uma ou mais palavras e exibir a quantidade de caracteres que a palavra inserida tem (não contar espaços).");
Console.WriteLine(@"5) Digitar a placa de um veículo e verificar se a placa é válida, seguindo o padrão brasileiro válido até 2018:
    - A placa deve ter 7 caracteres alfanuméricos;
    - Os três primeiros caracteres são letras (maiúsculas ou minúsculas);
    - Os quatro últimos caracteres são números;
Ao final, o programa deve exibir PLACA VÁLIDA se a placa for válida e PLACA INVÁLIDA caso contrário");
Console.WriteLine("6) Solicitar a exibição da data atual em diferentes formatos.");

int opcao = int.Parse(Console.ReadLine());

switch (opcao)
{
    case 1:
        NomeEMensagemDeBoasVindas();
        break;
    case 2:
        ConcatenarNomeESobrenome();
        break;
    case 3:
        OperacaoComDoisValores();
        break;
    case 4:
        ContarCaracteres();
        break;
    case 5:
        ValidarPlacaDeVeiculo();
        break;
    case 6:
        InformarFormadaDaData();
        break;
    default:
        Console.WriteLine("A opção informada não existe!");
        break;
}

void NomeEMensagemDeBoasVindas()
{
    Console.WriteLine("Qual o nome?");
    string nome = Console.ReadLine();

    Console.WriteLine("Qual a mensagem de boas vindas?");
    string mensagem = Console.ReadLine();

    Console.WriteLine("");
    Console.WriteLine("O resultado foi:");

    Console.WriteLine("Olá, " + nome + " " + mensagem + ".");
}

void ConcatenarNomeESobrenome()
{
    Console.WriteLine("Qual o nome?");
    string nome = Console.ReadLine();

    Console.WriteLine("Qual o sobrenome?");
    string sobrenome = Console.ReadLine();

    Console.WriteLine("");
    Console.WriteLine("O resultado foi:");

    Console.WriteLine(nome + " " + sobrenome);
}

void OperacaoComDoisValores()
{
    Console.WriteLine("");
    Console.WriteLine(@"Qual operação deseja realizar?
        1) A soma entre esses dois números;
        2) A subtração entre os dois números;
        3) A multiplicação entre os dois números;
        4) A divisão entre os dois números (vale uma verificação se o segundo número é 0!);
        5) A média entre os dois números.");

    int operacao = int.Parse(Console.ReadLine());

    switch (operacao) {
        case 1: SomarDoisNumeros();
            break;
        case 2:
            SubtrairDoisNumeros();
            break;
        case 3:
            MultiplicarDoisNumeros();
            break;
        case 4:
            DividirDoisNumeros();
            break;
        case 5:
            MediaEntreDoisNumeros();
            break;
    }
}

void SomarDoisNumeros()
{
    Console.WriteLine("");
    Console.WriteLine("Qual o PRIMEIRO número?");
    int num1 = int.Parse(Console.ReadLine());

    Console.WriteLine("Qual o SEGUNDO número?");
    int num2 = int.Parse(Console.ReadLine());

    Console.WriteLine("");
    Console.Write("O resultado da soma foi: ");

    Console.WriteLine(num1 + num2);
}

void SubtrairDoisNumeros()
{
    Console.WriteLine("");
    Console.WriteLine("Qual o PRIMEIRO número?");
    int num1 = int.Parse(Console.ReadLine());

    Console.WriteLine("Qual o SEGUNDO número?");
    int num2 = int.Parse(Console.ReadLine());

    Console.WriteLine("");
    Console.Write("O resultado da subtração foi: ");

    Console.WriteLine(num1 - num2);
}

void MultiplicarDoisNumeros()
{
    Console.WriteLine("");
    Console.WriteLine("Qual o PRIMEIRO número?");
    int num1 = int.Parse(Console.ReadLine());

    Console.WriteLine("Qual o SEGUNDO número?");
    int num2 = int.Parse(Console.ReadLine());

    Console.WriteLine("");
    Console.Write("O resultado da multiplicação foi: ");

    Console.WriteLine(num1 * num2);
}

void DividirDoisNumeros()
{
    Console.WriteLine("");
    Console.WriteLine("Qual o PRIMEIRO número?");
    int num1 = int.Parse(Console.ReadLine());

    Console.WriteLine("Qual o SEGUNDO número?");
    int num2 = int.Parse(Console.ReadLine());

    Console.WriteLine("");
    
    if (num2 == 0)
        Console.Write("Não é possível realizar divisão por zero!");
    else
    {
        Console.Write("O resultado da multiplicação foi: ");
        Console.WriteLine(num1 / num2);
    }   
}

void MediaEntreDoisNumeros()
{
    Console.WriteLine("");
    Console.WriteLine("Qual o PRIMEIRO número?");
    int num1 = int.Parse(Console.ReadLine());

    Console.WriteLine("Qual o SEGUNDO número?");
    int num2 = int.Parse(Console.ReadLine());

    Console.WriteLine("");
    Console.Write("O resultado da média foi: ");

    Console.WriteLine((num1 + num2) / 2);
}

void ContarCaracteres()
{
    Console.WriteLine("");
    Console.WriteLine("Digite a palavra ou frase.");
    string termo = Console.ReadLine();

    int quantidade = termo.Replace(" ", "").Length;

    Console.WriteLine("");
    Console.Write("A quantidade de caracteres é: ");

    Console.WriteLine(quantidade);
}

void ValidarPlacaDeVeiculo()
{
    Console.WriteLine("");
    Console.WriteLine("Digite a placa do carro sem o traço (-).");
    string placa = Console.ReadLine();

    if (placa.Length != 7)
    {
        Console.WriteLine("");
        Console.Write("ATENÇÃO! A placa precisa ter 7 caracteres!");
        ValidarPlacaDeVeiculo();

        return;
    }

    string primeiraParte = placa.Substring(0, 3);
    string segundaParte = placa.Substring(3, 4);

    bool placaValida = false;

    foreach (var p in primeiraParte)
    {
        if (char.IsLetter(p))
        {
            placaValida = true;
            continue;
        }   
        else
        {
            Console.WriteLine("");
            Console.Write("PLACA INVÁLIDA");

            return;
        }   
    }

    foreach (var p in segundaParte)
    {
        if (char.IsDigit(p))
        {
            placaValida = true;
            continue;
        }
        else
        {
            Console.WriteLine("");
            Console.Write("PLACA INVÁLIDA");

            return;
        }
    }

    Console.WriteLine("");
    Console.Write("PLACA VÁLIDA");
}

void InformarFormadaDaData()
{
    Console.WriteLine("");
    Console.WriteLine(@"Qual o formato deseja ver?
        1) Formato completo (dia da semana, dia do mês, mês, ano, hora, minutos, segundos).
        2) Apenas a data no formato ""01/03/2024/"".
        3) Apenas a hora no formato de 24 horas.
        4) A data com o mês por extenso.");

    int operacao = int.Parse(Console.ReadLine());

    switch (operacao)
    {
        case 1:
            FormatoCompleto();
            break;
        case 2:
            ApenasData();
            break;
        case 3:
            ApenasHora();
            break;
        case 4:
            DataComMesPorExtenso();
            break;
    }
}

void FormatoCompleto()
{
    Console.WriteLine("");
    Console.WriteLine("A data de hoje no formato completo é: ");

    Console.WriteLine(DateTime.Now.ToString("dddd, dd 'de' MMMM 'de' yyyy HH:mm:ss", new CultureInfo("pt-BR")));
}

void ApenasData()
{
    Console.WriteLine("");
    Console.WriteLine("A data de hoje é: ");

    Console.WriteLine(DateTime.Now.ToString("dd/MM/yyyy"));
}

void ApenasHora()
{
    Console.WriteLine("");
    Console.Write("Agora são ");

    Console.WriteLine(DateTime.Now.ToString("HH:mm"));
}

void DataComMesPorExtenso()
{
    Console.WriteLine("");
    Console.WriteLine("A data de hoje com mês por extenso é: ");

    Console.WriteLine(DateTime.Now.ToString("dd 'de' MMMM 'de' yyyy", new CultureInfo("pt-BR")));
}