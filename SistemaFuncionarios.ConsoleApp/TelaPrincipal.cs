class TelaPrincipal
{
    public void ApresentarTelaFuncionarios(Gerente gerente, Desenvolvedor desenvolvedorUm, Desenvolvedor desenvolvedorDois)
    {
        Console.Clear(); 

        double salarioGerente = gerente.CalcularSalarioBase();
        double salarioDesenvolvedorUm = desenvolvedorUm.CalcularSalarioBase();
        double salarioDesenvolvedorDois = desenvolvedorDois.CalcularSalarioBase();

        System.Console.WriteLine("-----------------------------------");
        System.Console.WriteLine("         Empresa CodeStorm");
        System.Console.WriteLine("-----------------------------------");

        System.Console.WriteLine($"Gerente: {gerente.nome}. Salário: {salarioGerente}");
        System.Console.WriteLine($"Desenvolvedor: {desenvolvedorUm.nome}. Salário: {salarioDesenvolvedorUm}");
        System.Console.WriteLine($"Desenvolvedor: {desenvolvedorDois.nome}. Salário: {salarioDesenvolvedorDois}");

        Console.ReadLine();
    }
}
