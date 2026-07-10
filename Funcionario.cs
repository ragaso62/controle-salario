public class Funcionario
{
    private double _salario;
    public int Matricula { get; set; }
    public string Nome { get; set; }
    public double Salario
    {
        get
        {
            return _salario;
        }
        set
        {
            if (value < 0)
            {
                _salario = 0;
            }
            else
            {
                _salario = value;
            }
        }
    }
    public Funcionario(int matricula, string nome, double salario)
    {
        Matricula = matricula;
        Nome = nome;
        Salario = salario;
    }

    public void AumentarSalario(double valor)
    {
        if (valor < 0)
        {
            Console.WriteLine("Não é possivel aumentar o salario em valores negativos, por favor adicione um valor valido");
        }
        else
        {
            Salario += valor;
            Console.WriteLine($"o {Nome} agora tem um salario de {Salario}");
        }
    }

    public void ReduzirSalario(double valor)
    {
        if (valor < 0 || Salario < valor)
        {
            Console.WriteLine("Não é possivel reduzir o salario mais que o valor inicial ou usar valores negativo");
        }
        else
        {
            Salario -= valor;
            Console.WriteLine($"o {Nome} agora tem um salario de {Salario}");
        }
    }


}