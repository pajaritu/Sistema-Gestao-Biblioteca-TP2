using System;
using System.Collections.Generic;

namespace SistemaBiblioteca.src;

public class Emprestimo
{
    public Membro Solicitante { get; private set; }
    public Exemplar Item {  get; private set; }
    public DateTime DataEmprestimo { get; private set; }

    public Emprestimo(Membro solicitante, Exemplar item)
    {
        Solicitante = solicitante;
        Item = item;
        DataEmprestimo = DateTime.Now;
    }
}
