using desafio_questionário;
Console.Clear();

Perfil perfil = new Perfil();


Console.WriteLine("QUESTIONÁRIO RIASEC");
Console.WriteLine("Para cada item, digite o quanto você se identifica: 0 - Nada a ver 1 - Pouco 2 - Parcialmente \n3 - Bastante 4 - Totalmente\n");

Console.WriteLine("Pressione enter para continuar");
string continuar = Console.ReadLine();

Console.Clear();

Console.WriteLine("R - Realista");

Console.WriteLine("1. Gosto de trabalhar com ferramentas, máquinas ou objetos.");
Console.Write("Resposta: ");
int r1 = int.Parse(Console.ReadLine());
while (r1 < 0 || r1 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    r1 = int.Parse(Console.ReadLine());
}

Console.WriteLine("2. Prefiro atividades práticas a discussões teóricas.");
Console.Write("Resposta: ");
int r2 = int.Parse(Console.ReadLine());
while (r2 < 0 || r2 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    r2 = int.Parse(Console.ReadLine());
}

Console.WriteLine("3. Gosto de consertar, montar ou construir coisas.");
Console.Write("Resposta: ");
int r3 = int.Parse(Console.ReadLine());
while (r3 < 0 || r3 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    r3 = int.Parse(Console.ReadLine());
}

Console.WriteLine("4. Prefiro ambientes organizados e tarefas manuais.");
Console.Write("Resposta: ");
int r4 = int.Parse(Console.ReadLine());
while (r4 < 0 || r4 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    r4 = int.Parse(Console.ReadLine());
}

int pontuacaoRealista = perfil.pontuacaoRealista(r1, r2, r3, r4);

Console.Clear();


Console.WriteLine("I - Investigativo");

Console.WriteLine("1. Gosto de resolver problemas complexos.");
Console.Write("Resposta: ");
int i1 = int.Parse(Console.ReadLine());
while (i1 < 0 || i1 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    i1 = int.Parse(Console.ReadLine());
}

Console.WriteLine("2. Tenho interesse em ciência, pesquisa ou experimentos.");
Console.Write("Resposta: ");
int i2 = int.Parse(Console.ReadLine());
while (i2 < 0 || i2 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    i2 = int.Parse(Console.ReadLine());
}

Console.WriteLine("3. Gosto de analisar informações e entender como as coisas funcionam.");
Console.Write("Resposta: ");
int i3 = int.Parse(Console.ReadLine());
while (i3 < 0 || i3 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    i3 = int.Parse(Console.ReadLine());
}

Console.WriteLine("4. Prefiro atividades que envolvam reflexão e lógica.");
Console.Write("Resposta: ");
int i4 = int.Parse(Console.ReadLine());
while (i4 < 0 || i4 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    i4 = int.Parse(Console.ReadLine());
}

int pontuacaoInvestigativo = perfil.pontuacaoInvestigativo(i1, i2, i3, i4);

Console.Clear();


Console.WriteLine("A - Artístico");

Console.WriteLine("1. Gosto de criar, desenhar, inventar ou expressar ideias.");
Console.Write("Resposta: ");
int a1 = int.Parse(Console.ReadLine());
while (a1 < 0 || a1 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    a1 = int.Parse(Console.ReadLine());
}

Console.WriteLine("2. Prefiro atividades com liberdade e sem regras rígidas.");
Console.Write("Resposta: ");
int a2 = int.Parse(Console.ReadLine());
while (a2 < 0 || a2 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    a2 = int.Parse(Console.ReadLine());
}

Console.WriteLine("3. Gosto de música, artes visuais, escrita ou atuação.");
Console.Write("Resposta: ");
int a3 = int.Parse(Console.ReadLine());
while (a3 < 0 || a3 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    a3 = int.Parse(Console.ReadLine());
}

Console.WriteLine("4. Sou imaginativo(a) e busco formas diferentes de fazer as coisas.");
Console.Write("Resposta: ");
int a4 = int.Parse(Console.ReadLine());
while (a4 < 0 || a4 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    a4 = int.Parse(Console.ReadLine());
}

int pontuacaoArtistico = perfil.pontuacaoArtistico(a1, a2, a3, a4);

Console.Clear();


Console.WriteLine("S - Social");

Console.WriteLine("1. Gosto de ajudar, orientar ou cuidar de pessoas.");
Console.Write("Resposta: ");
int s1 = int.Parse(Console.ReadLine());
while (s1 < 0 || s1 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    s1 = int.Parse(Console.ReadLine());
}

Console.WriteLine("2. Tenho facilidade para ouvir e compreender os outros.");
Console.Write("Resposta: ");
int s2 = int.Parse(Console.ReadLine());
while (s2 < 0 || s2 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    s2 = int.Parse(Console.ReadLine());
}

Console.WriteLine("3. Prefiro atividades que envolvem ensinar ou apoiar alguém.");
Console.Write("Resposta: ");
int s3 = int.Parse(Console.ReadLine());
while (s3 < 0 || s3 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    s3 = int.Parse(Console.ReadLine());
}

Console.WriteLine("4. Gosto de trabalhar em equipe e apoiar o bem-estar coletivo.");
Console.Write("Resposta: ");
int s4 = int.Parse(Console.ReadLine());
while (s4 < 0 || s4 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    s4 = int.Parse(Console.ReadLine());
}

int pontuacaoSocial = perfil.pontuacaoSocial(s1, s2, s3, s4);

Console.Clear();


Console.WriteLine("E - Empreendedor");

Console.WriteLine("1. Gosto de liderar, convencer ou motivar pessoas.");
Console.Write("Resposta: ");
int e1 = int.Parse(Console.ReadLine());
while (e1 < 0 || e1 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    e1 = int.Parse(Console.ReadLine());
}

Console.WriteLine("2. Tenho iniciativa e gosto de tomar decisões.");
Console.Write("Resposta: ");
int e2 = int.Parse(Console.ReadLine());
while (e2 < 0 || e2 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    e2 = int.Parse(Console.ReadLine());
}

Console.WriteLine("3. Prefiro desafios que envolvam resultados e metas.");
Console.Write("Resposta: ");
int e3 = int.Parse(Console.ReadLine());
while (e3 < 0 || e3 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    e3 = int.Parse(Console.ReadLine());
}

Console.WriteLine("4. Gosto de criar projetos e colocar ideias em prática.");
Console.Write("Resposta: ");
int e4 = int.Parse(Console.ReadLine());
while (e4 < 0 || e4 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    e4 = int.Parse(Console.ReadLine());
}

int pontuacaoEmpreendedor = perfil.pontuacaoEmpreendedor(e1, e2, e3, e4);

Console.Clear();


Console.WriteLine("C - Convencional");

Console.WriteLine("1. Gosto de ajudar, orientar ou cuidar de pessoas.");
Console.Write("Resposta: ");
int c1 = int.Parse(Console.ReadLine());
while (c1 < 0 || c1 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    c1 = int.Parse(Console.ReadLine());
}

Console.WriteLine("2. Tenho facilidade para ouvir e compreender os outros.");
Console.Write("Resposta: ");
int c2 = int.Parse(Console.ReadLine());
while (c2 < 0 || c2 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    c2 = int.Parse(Console.ReadLine());
}

Console.WriteLine("3. Prefiro atividades que envolvem ensinar ou apoiar alguém.");
Console.Write("Resposta: ");
int c3 = int.Parse(Console.ReadLine());
while (c3 < 0 || c3 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    c3 = int.Parse(Console.ReadLine());
}

Console.WriteLine("4. Gosto de trabalhar em equipe e apoiar o bem-estar coletivo.");
Console.Write("Resposta: ");
int c4 = int.Parse(Console.ReadLine());
while (c4 < 0 || c4 > 4)
{
    Console.Write("Resposta inválida, digite um número de 0 a 4: ");
    c4 = int.Parse(Console.ReadLine());
}

int pontuacaoConvencional = perfil.pontuacaoConvencional(c1, c2, c3, c4);

Console.Clear();


Console.WriteLine($"Pontuações: ");
Console.WriteLine($"R - Realista: {pontuacaoRealista}");
Console.WriteLine($"I - Investigativo: {pontuacaoInvestigativo}");
Console.WriteLine($"A - Artístico: {pontuacaoArtistico}");
Console.WriteLine($"S - Social: {pontuacaoSocial}");
Console.WriteLine($"E - Empreendedor: {pontuacaoEmpreendedor}");
Console.WriteLine($"C - Convencional: {pontuacaoConvencional}");

Console.WriteLine("");

Console.WriteLine("Perfil(is) com maior pontuação: ");

perfil.MaiorPontuacao(pontuacaoRealista, pontuacaoInvestigativo, pontuacaoArtistico,
pontuacaoSocial, pontuacaoEmpreendedor, pontuacaoConvencional);

Console.WriteLine("");