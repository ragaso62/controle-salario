Funcionario pessoa1 = new Funcionario(12,"Lucas", 12000);
Console.WriteLine($"o funcionario: {pessoa1.Nome}\ncom o numero de matricula:{pessoa1.Matricula}\ne com o salario de {pessoa1.Salario}\nfoi adicionada com sucesso!!");

pessoa1.AumentarSalario(200);
pessoa1.AumentarSalario(-200);
pessoa1.ReduzirSalario(-200);
pessoa1.ReduzirSalario(2000);