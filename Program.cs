Console.Clear();
Console.Write("Digite seu nome: ");
string Nome = Console.ReadLine();
Console.Write("Digite seu sobrenome: ");
string Sobrenome = Console.ReadLine();
Console.Clear();

Console.BackgroundColor = ConsoleColor.DarkYellow;
Console.WriteLine("Olá " + Nome.ToUpper() + " " + Sobrenome.ToUpper() + ", tenha um bom dia!!!");
Console.ResetColor();