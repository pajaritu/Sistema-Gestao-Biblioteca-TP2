using System;

namespace SistemaBiblioteca.src;

public abstract class Membro
{
    // propriedades comuns a todos os membros
    public string Matricula { get; protected set; }
    public string Nome { get; protected set; }
    public string Email { get; protected set; }

    // construtor base para iniciar os dados essenciais
    protected Membro(string matricula, string nome, string email)
     {
        Matricula = matricula;
        Nome = nome;
        Email = email;
     }

    // contrato polimórfico para o limite de empréstimos
    public abstract int ObterLimiteEmprestimos();
}
