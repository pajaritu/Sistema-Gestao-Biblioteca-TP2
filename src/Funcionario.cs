using System;
using System.Collections.Generic;

namespace SistemaBiblioteca.src;

public class Funcionario : Membro
{
    public string Setor { get; protected set; }

    public Funcionario(string matricula, string nome, string email, string setor)
        : base(matricula, nome, email)
    {
        Setor = setor;
    }

    public override int ObterLimiteEmprestimos()
    {
        return 4;
    }
}
