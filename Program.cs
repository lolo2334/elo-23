/*int n = 0;
int maximo;

Console.Write("Digite o valor máximo: ");
maximo = Convert.ToInt32(Console.ReadLine());
while (n <= maximo)
 
{
    Console.ForegroundColor = (ConsoleColor)(n % 16);
    Console.Write ($"{n} ");
    n = n + 1;

}

Console.ResetColor();//


//int n = 1;
while(n<=10)
{
    Thread.Sleep(300);
    Console.Write($"{n} ");
    n = n + 1 ;

}*/ 



int n = 1;
int x = 3; 

Console.Write("Altere para que o usuário forneça o valor ");
x = Convert.ToInt32(Console.ReadLine());

while (n <= 10)

{
    Console.WriteLine($"{x} x {n} = {x*n}");
    n = n + 1;
}




