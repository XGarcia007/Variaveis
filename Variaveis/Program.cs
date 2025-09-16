
// atalho de comentario : Ctrl + k + C
//string para armazenar texto
string nome = "Leonardo Garcia";

//Tipo de variavel para valores inteiros: 1,2 e Etc
int idade = 16;

//Tipo de variavel para valores decimais: 1.5, 2.5 e etc
//float  nao pode ser utilizado para instituiçoes financeiras ou em lugares que precisam de precisao, entao se usa o double ou decimal
float altura = 1.75f;
double preco = 17.5;
decimal saldo = 1000.50m;

//Tipo de variavel para valores logicos; true ou false
bool estudante = true;

// Tipo de variavel para valores unicos: 'A', 'B', e etc 
char genero = 'M';

// tipo de variavel para valores constantes: PI = 3.14
const double PI = 3.14;

//forma 1 de puxar as variaveis
Console.WriteLine(nome);
Console.WriteLine(idade);
Console.WriteLine(altura);
Console.WriteLine(preco);
Console.WriteLine(saldo);
Console.WriteLine(estudante);
Console.WriteLine(genero);
Console.WriteLine(PI);

//forma 2 - interpolção de strings
Console.WriteLine($"O {nome} Tem {idade} anos ");
//forma 3 - concatenação de strings
Console.WriteLine("O " + nome + " Tem " + idade + " anos");

// utilizando barra + N (\N) para pular uma linha
//Semelhante ao <br> do html que ja utilizamos
Console.WriteLine($"\n O valor de pi é: {PI}");