using AppCopaHas.ViewModels.Jogos;

namespace AppCopaHas.Views.Jogos;

public partial class CadastroJogoView : ContentPage
{
	JogoViewModel viewModel;
	public CadastroJogoView()
	{
		InitializeComponent();

        viewModel = new JogoViewModel();
		BindingContext= viewModel;
		Title = "Jogos";
    }
}