using System.Collections.ObjectModel;

namespace Domain;

public class Funcionario(string nome, string cpf, string cep)
{
	public Guid Id { get; private set; } = Guid.NewGuid();
	public string Nome { get; private set; } = nome;
	public string Cpf { get; private set; } = cpf;
	public string Cep { get; private set; } = cep;

	private readonly List<Documento> _documentos = new();
	public ReadOnlyCollection<Documento> Documentos => _documentos.AsReadOnly();

	public void AdicionarDocumento(Documento documento)
	{
		if (documento.Vencimento < DateTime.Now)
		{
			throw new ArgumentException("O vencimento do documento não pode ser no passado.", nameof(documento));
		}

		_documentos.Add(documento);
	}
}
