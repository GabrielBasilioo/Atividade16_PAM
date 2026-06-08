using AppCopaHas.Views.Jogos;

namespace AppCopaHas
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("tabela", typeof(TabelaView));
        }
    }
}
