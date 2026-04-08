using System.Reflection.Metadata.Ecma335;
using System.Threading.Channels;

class Funcionario
{
    public string? nome;
    public double salarioBase;

    public double CalcularSalarioBase()
    {
        return salarioBase;
    }
}

class Gerente : Funcionario
{
    public double bonus;
    public double CalcularSalarioBase()
    {
        return salarioBase += bonus;
    }
}

class Desenvolvedor : Funcionario
{
    public double horasExtras;
    public double CalcularSalarioBase()
    {
        return salarioBase + (horasExtras * 50);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Gerente gerente = new Gerente();

        gerente.nome = "iago";
        gerente.salarioBase = 6000;
        gerente.bonus = 1000;

        Desenvolvedor desenvolvedorUm = new Desenvolvedor();

        desenvolvedorUm.nome = "yuri";
        desenvolvedorUm.salarioBase = 3000;
        desenvolvedorUm.horasExtras = 50;

        Desenvolvedor desenvolvedorDois = new Desenvolvedor();

        desenvolvedorDois.nome = "olivia";
        desenvolvedorDois.salarioBase = 3000;
        desenvolvedorDois.horasExtras = 65;

        TelaPrincipal tela = new TelaPrincipal();
        tela.ApresentarTelaFuncionarios(gerente, desenvolvedorUm, desenvolvedorDois);
    }
}