// See https://aka.ms/new-console-template for more information
int idade;
bool idadeValida = false;
while(!idadeValida)
{
    Console.WriteLine("Digite a sua idade: ");
    try
    {
        idade = Convert.ToInt32(Console.ReadLine());
        idadeValida = true;
        if (idade >= 18)
        {
            Console.WriteLine("Voce é maior de idade.");
        }
        else
        {
            Console.WriteLine("Voce e maior de idade.");
        }
    }
    catch (FormatException)
    {
        Console.WriteLine("O valor informado deve ser em algarismos albéricos. NÚMEROS!");
    }
}