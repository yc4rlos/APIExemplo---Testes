namespace Domain;

public class Documento(string nome, DateTime vencimento)
{
	public Guid Id { get; } = Guid.NewGuid();
	public string Nome { get; private set; } = nome;
	public DateTime Vencimento { get; private set; } = vencimento;
}
