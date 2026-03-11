/*class Produto
{
    public string nome;
    public string descricao;
    public decimal preco;
    public int estoque;

    public bool estaDisponivel()
    {
        return estoque > 0;
    }

    public void alterarPrecoDesconto(decimal desconto)
    {
        preco = preco * (1 - desconto);
    }
}

public class Livro
{
    public string titulo;
    public string autor;
}

public class Passagem
{
    public string Passageiro { get; set; }
    public string Destino { get; set; }

    public Passagem(string passageiro, string destino)
    {
        Passageiro = passageiro;
        Destino = destino;
    }
}

class ContaBancaria
{
    public string NumeroConta;
    public double Saldo;

    // Construtor
    public ContaBancaria(string numeroConta, double saldoInicial)
    {
        NumeroConta = numeroConta;
        Saldo = saldoInicial;
    }

    // Método para depositar dinheiro
    public void Depositar(double valor)
    {
        if (valor > 0)
        {
            Saldo += valor;
            Console.WriteLine($"Depósito de R${valor:F2} realizado com sucesso!");
        } else
        {
            Console.WriteLine("Valor inválido para depósito.");
        }
    }
}

class Funcionario
{
    public string Nome { get; set; }
    public string Cargo { get; set; }

    public Funcionario(string nome, string cargo)
    {
        Nome = nome;
        Cargo = cargo;
    }

    public void Promover (string novoCargo)
    {
        if (novoCargo != Cargo)
        {
            Cargo = novoCargo;
            Console.WriteLine("Promoção realizada com sucesso!");
        } else
        {
            Console.WriteLine("Erro: O novo cargo deve ser diferente do cargo atual.");
        }
    }

} 

class Retangulo
{
    public double Altura { get; set; }
    public double Largura { get; set; }

    public double CalcularArea()
    {
        return Altura * Largura;
    }
} 

class Filme
{
    public string Titulo { get; set; }
    public int ClassificacaoEtaria { get; set; }

    public Filme(string titulo, int classificacaoEtaria)
    {
        Titulo = titulo;
        ClassificacaoEtaria = classificacaoEtaria;
    }

    public bool PodeAssistir(int idadeUsuario)
    {
        return idadeUsuario >= ClassificacaoEtaria;
    }

    public void ExibirResultado(int idadeUsuario)
    {
        if (PodeAssistir(idadeUsuario))
        {
           Console.WriteLine("Usuário com " + idadeUsuario + " anos pode assistir ao filme " + Titulo + ".");
        }else
        {
            Console.WriteLine("Usuário com " + idadeUsuario + " anos não pode assistir ao filme " + Titulo + ".");
        }
    }
}

class Produto
{
    public string Nome { get; set; }
    private int QuantidadeEstoque;

    public Produto (string nome, int quantidadeInicial)
    {
        Nome = nome;
        QuantidadeEstoque = quantidadeInicial;
    }

    public void Retirar(int quantidade)
    {
        if (quantidade <= QuantidadeEstoque)
        {
            QuantidadeEstoque -= quantidade;
            Console.WriteLine("Retirada de " + quantidade + " unidades realizada com sucesso.");
        } else
        {
            Console.WriteLine($"Erro: Estoque insuficiente para retirada de {quantidade} unidades.");
        }
    } 

    public void ExibirEstoque()
    {
        Console.WriteLine($"Produto: {Nome}");
        Console.WriteLine($"Estoque: {QuantidadeEstoque}");
    }
}

class Pedido
{
    public string NumeroPedido { get; set; }
    public string NomeCliente { get; set; }
    public string Status { get; set; }

    public Pedido(string numeroPedido, string nomeCliente, string status)
    {
        NumeroPedido = numeroPedido;
        NomeCliente = nomeCliente;
        Status = status;
    }

    public void AtualizarStatus(string novoStatus)
    {
        Status = novoStatus;
    }

    public void ExibirPedido()
    {
        Console.WriteLine($"Pedido número: {NumeroPedido}");
        Console.WriteLine($"Cliente: {NomeCliente}");
        Console.WriteLine($"Status: {Status}");
    }
}

class Consulta
{
    public string NomePaciente { get; set; }
    public string NomeMedico { get; set; }
    private DateTime DataConsulta { get; set; }
    private bool FoiReagendada { get; set; }

    public Consulta (string nomePaciente, string nomeMedico, DateTime data)
    {
        NomePaciente = nomePaciente;
        NomeMedico = nomeMedico;
        DataConsulta = data;
        FoiReagendada = false;
    }

    public void Reagendar(DateTime novaData)
    {
        DataConsulta = novaData;
        FoiReagendada = true;
    }

    public void ExibirResumo()
    {
        Console.WriteLine($"Consulta marcada com {NomeMedico} para o paciente {NomePaciente}.");
        if (FoiReagendada)
        {
            Console.WriteLine("Nova data: " + DataConsulta.ToString("dd/MM/yyyy"));
        } else
        {
            Console.WriteLine("Data: " + DataConsulta.ToString("dd/MM/yyyy"));
        }
        Console.WriteLine("");
    }
}

public class InformacaoTecnica
{
    public int TamanhoMB { get; set; }
    public string SistemaOperacional { get; set; }

    public InformacaoTecnica(int tamanhoMB, string sistemaOperacional)
    {
        TamanhoMB = tamanhoMB;
        SistemaOperacional = sistemaOperacional;
    }
}

public class ProdutoDigital
{
    public string Nome { get; set; }
    public double Preco { get; set; }
    public InformacaoTecnica InfoTecnica { get; set; }

    public ProdutoDigital(string nome, double preco, InformacaoTecnica info)
    {
        Nome = nome;
        Preco = preco;
        InfoTecnica = info;
    }

    public void ExibirDetalhes()
    {
        Console.WriteLine("Produto: " + Nome);
        Console.WriteLine("Preço: R$ " + Preco.ToString("F2"));
        Console.WriteLine("Tamanho: " + InfoTecnica.TamanhoMB + "MB");
        Console.WriteLine("Compatível com: " + InfoTecnica.SistemaOperacional);
    }
}*/