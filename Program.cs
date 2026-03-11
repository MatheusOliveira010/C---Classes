/*Produto item1 = new Produto();
item1.nome = "Teclado";
item1.descricao = "Modelo compacto e silencioso, perfeito para produtividade diária.";
item1.preco = 80.00m;
item1.estoque = 15;

Console.WriteLine($@"Dados item 1: 
Nome: {item1.nome};
Descrição: {item1.descricao};
Preço: {item1.preco};
Estoque: {item1.estoque}
");

if (item1.estaDisponivel())
{
    Console.WriteLine("O produto está disponivel");
}

item1.alterarPrecoDesconto(0.2m);

Console.WriteLine($@"Dados item 1: 
Nome: {item1.nome};
Descrição: {item1.descricao};
Preço: {item1.preco};
Estoque: {item1.estoque}
");

Livro livro1 = new Livro();
livro1.titulo = "Dom Casmurro";
livro1.autor = "Machado de Assis";

Console.WriteLine($@"Livro: {livro1.titulo}
Autor: {livro1.autor}");

Passagem passagem = new Passagem("Matheus Oliveira", "Japão");

Console.WriteLine("Passageiro: " + passagem.Passageiro);
Console.WriteLine("Destino: " + passagem.Destino);

// Criando a conta com número e saldo inicial
ContaBancaria conta = new ContaBancaria("78901-2", 1000.00);

// Fazendo um depósito
conta.Depositar(500.00);

// Exibindo saída formatada
Console.WriteLine($"\nConta: {conta.NumeroConta}");
Console.WriteLine($"Saldo atual: R$ {conta.Saldo:F2}");

Funcionario funcionario = new Funcionario("Carlos Pereira", "Assistente Administrativo");

Console.WriteLine($@"Funcionário: {funcionario.Nome}
Cargo atual: {funcionario.Cargo}");

funcionario.Promover("Assistente Administrativo");
funcionario.Promover("Analista de Projetos");

Console.WriteLine("--- Após promoção ---");
Console.WriteLine($@"Funcionário: {funcionario.Nome}
Cargo Atual: {funcionario.Cargo}");

Retangulo retangulo = new Retangulo();
retangulo.Altura = 5;
retangulo.Largura = 8;
Console.WriteLine($"Área do retângulo: {retangulo.CalcularArea()}");

Filme filme = new Filme("Matrix", 16);
filme.ExibirResultado(14);
filme.ExibirResultado(20);

Produto produto = new Produto("Caneta Azul", 20);
produto.Retirar(5);
produto.ExibirEstoque();
produto.Retirar(30); 

Pedido pedido = new Pedido("001", "Ana Silva", "Pendente");
pedido.ExibirPedido();
Console.WriteLine("");
pedido.AtualizarStatus("Enviado");
pedido.ExibirPedido();

Consulta consulta = new Consulta("João Lima", "Dra. Renata", new DateTime(2025, 5, 20));
consulta.ExibirResumo();
consulta.Reagendar(new DateTime(2025, 5, 25));
consulta.ExibirResumo();

InformacaoTecnica info = new InformacaoTecnica(1500, "Windows/Mac");
ProdutoDigital produto = new ProdutoDigital("Photoshop", 89.99, info);
produto.ExibirDetalhes();*/