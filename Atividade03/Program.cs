//entrada na balada
/*
Console.WriteLine("Digite sua idade: ");
int.TryParse(Console.ReadLine(), out idade);

char sexo;
Console.WriteLine("Digite seu sexo (M/F): ");
char.TryParse(Console.ReadLine().ToUpper(), out sexo);
// TryParse tenta converter o valor, se não conseguir,
// atribui o valor padrão do tipo (0 para int, '\0' para char, etc)

// Estrutura condicional if-else
Console.WriteLine("\n Verificação com if-else:");

//Exemplo 1: Verificação de maioridade
//OU || - pelo menos uma condição deve ser verdadeira
// && - todas as condições devem ser verdadeiras

if (idade >= 18 || sexo == 'F')
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Olá, você pode entrar na festa!");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Desculpe, você não pode entrar na festa.");
}

bool temIngresso = true;
// Exemplo 02
if (temIngresso && idade >= 18 || sexo == 'F' && idade >= 18)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Olá, você pode entrar na festa!");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Desculpe, você não pode entrar na festa.");
}




//desconto no cinema

Console.WriteLine("Digite sua idade: ");
int idade = int.Parse(Console.ReadLine());

Console.WriteLine("Você é estudante? (S/N): ");
bool estudante;
bool.TryParse(Console.ReadLine(), out estudante);

if (idade <= 12)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Paga meia entrada.");
}
else if (estudante || idade >= 60)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Paga meia entrada.");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Paga inteira.");
}
*/



// acesso ao jogo online
/*
Console.WriteLine("Digite sua idade: ");
int idade = int.Parse(Console.ReadLine());
Console.WriteLine("Você é assinante? (S/N): ");
bool assinatura;
bool.TryParse(Console.ReadLine(), out assinatura);

if (idade >= 16 || assinatura )
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Pode jogar.");
}
else if (assinatura || idade > 18)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Pode jogar.");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Não pode jogar.");
}
*/



// aprovado, recuperação ou reprovado
/*
int nota1, nota2, nota3;
Console.WriteLine("Digite a primeira nota: ");
int.TryParse(Console.ReadLine(), out nota1);
Console.WriteLine("Digite a segunda nota: ");
int.TryParse(Console.ReadLine(), out nota2);
Console.WriteLine("Digite a terceira nota: ");
int.TryParse(Console.ReadLine(), out nota3);
double media = (nota1 + nota2 + nota3) / 3;

if (media >= 7)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(" Aluno Aprovado!");
}
else if (media >= 5 && media <= 6.9)
{
    Console.ForegroundColor = ConsoleColor.Blue;
    Console.WriteLine("Aluno em recuperação.");
}
else 
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Aluno reprovado.");
}
*/
