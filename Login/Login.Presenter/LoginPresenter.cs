using ApplicationConfiguration;
using ApplicationInfrastructure;
using Dominio.Funcacao.Entidades;

namespace Login.Presenter
{
    public class LoginPresenter : AbstractPresenter<Interface.ILoginView>
    {
        #region Public Constructors

        public LoginPresenter(Interface.ILoginView pView)
        {
            _view = pView;
            _view.Autenticar += ViewAutenticar;
            ConfigurarTela();
        }

        #endregion

        #region Public Properties

        public Usuario Usuario
        {
            get { return _usuario; }
            set { _usuario = value; }
        }

        #endregion

        #region Private Fields

        private readonly Interface.ILoginView _view;
        private Usuario _usuario;

        #endregion

        #region Private Methods

        private void ConfigurarTela()
        {
            _view.CarregarTituloForm(Configuration.TitleForm);
            _view.CarregarLogo(Configuration.SystemLogo);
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

        private void ViewAutenticar()
        {
            var usuario = ObterUsuario();
            if (usuario.Username != "MSG" || usuario.Password != "MSG" || !usuario.Ativo)
            {
                _usuario = null;
                return;
            }

            _usuario = usuario;
        }

        #endregion
    }
}