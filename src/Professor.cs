using System;
using System.Collections.Generic;

namespace SistemaBiblioteca.src;

public class Professor : Membro
{
    // atributo exclusivo da classe
    public string Departamento { get; protected set; }

    // método construtor com herança
    public Professor(string matricula, string nome, string email, string departamento)
            : base(matricula, nome, email)
    {
        Departamento = departamento;
    }

    // polimorfismo - sobrescrita para assegurar a regra do limite
    public override int ObterLimiteEmprestimos()
    {
        return 5;
    }
}
