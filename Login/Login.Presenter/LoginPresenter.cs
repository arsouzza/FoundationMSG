using ApplicationConfiguration;
using ApplicationInfrastructure;
using Dominio.Funcacao.Entidades;
using Login.Interface;

namespace Login.Controller
{
    public class LoginPresenter : AbstractPresenter<ILoginView>
    {
        #region Construtores

        public LoginPresenter(ILoginView pView)
        {
            _view = pView;
            _view.Autenticar += ViewAutenticar;
            ConfigurarTela();
        }

        #endregion Construtores

        #region Variáveis

        private readonly ILoginView _view;
        private Usuario _usuario;

        #endregion Variáveis

        #region Propriedades

        public Usuario Usuario
        {
            get { return _usuario; }
            set { _usuario = value; }

        }

        #endregion Propriedades

        #region Eventos


        #endregion Eventos

        #region Métodos Privates

        private void ConfigurarTela()
        {
            _view.CarregarTituloForm(Configuration.TitleForm);
            _view.CarregarLogo(Configuration.SystemLogo);
        }

        private void ViewAutenticar()
        {
            var usuario = ObterUsuario();
            if (usuario.Username != "msg" || usuario.Password != "msg" || !usuario.Ativo) return;

            _usuario = usuario;
        }

        private Usuario ObterUsuario()
        {
            return new Usuario
            {
                Username = _view.Username, 
                Password = _view.Password,
                Ativo = true
            };
        }

        #endregion Métodos Privates
    }
}
