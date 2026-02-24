// See https://aka.ms/new-console-template for more information
int idade;
Console.WriteLine("Digite a sua idade: ");
idade = Convert.ToInt32(Console.ReadLine());
if (idade >= 18)
{
    Console.WriteLine("Voce é maior de idade.")
}
else
{
    Console.WriteLine("Voce e maior de idade.");
}