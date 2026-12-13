using System;
using System.Collections.Generic;

namespace SistemaBiblioteca.src;

public class Aluno : Membro
{
    // atributo exclusivo de Aluno
    public string Curso { get; protected set; }

    // o construdor de Aluno repassa (matricula, nome e email) para a classe base Membro
    public Aluno(string matricula, string nome, string email, string curso)
        : base(matricula, nome, email)
    {
        Curso = curso;
    }

    // regra do contrato: sobreescrita do método abstrato --> polimorfismo
    public override int ObterLimiteEmprestimos()
    {
        return 3; // a regra de limite de empréstimos para aluno
    }
}
