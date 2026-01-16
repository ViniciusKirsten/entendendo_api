using ExercicioUm.Models;

namespace ExercicioUm.Services;

public class SaudacaoServices
{
    public string CriarSaudacao(Pessoa pessoa)
    {
        if (string.IsNullOrEmpty(pessoa.Nome))
        {
            return "Nome inválido!";
        }
        return pessoa.Nome;
    }
}