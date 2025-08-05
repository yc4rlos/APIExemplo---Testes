using Domain;

namespace Testes;

public class FuncionarioTest
{
	[Fact]
	public void Deve_Conseguir_Adicionar_Documento_Valido()
	{
		var funcionario = new Funcionario("Carlos", "555.111.222.12", "14621-300");

		var documento = new Documento("Certificado", DateTime.Now.AddDays(30));

		funcionario.AdicionarDocumento(documento);

		Assert.Single(funcionario.Documentos);
	}

	[Fact]
	public void Deve_Lancar_Erro_Ao_Adicionar_Documento_Vencido()
	{
		var funcionario = new Funcionario("Carlos", "555.111.222.12", "14621-300");

		var documento = new Documento("Certificado", DateTime.Now.AddDays(-30));

		Assert.Throws<ArgumentException>(() => funcionario.AdicionarDocumento(documento));
	}
}
