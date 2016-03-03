using System;
using System.Drawing;
using System.Windows.Forms;
using Login.Presenter;
using Login.Interface;

namespace Login.View
{
    public partial class LoginView : Form, ILoginView
    {

        #region Variáveis

        private LoginPresenter _loginPresenter;

        #endregion Variáveis

        #region Eventos

        public event Action Autenticar;

        #endregion Eventos

        #region Propriedades

        public string Username { get { return txtUsername.Text; } }
        public string Password { get { return txtUsername.Text; } }

        #endregion Propriedades

        public LoginView()
        {
            InitializeComponent();
            _loginPresenter = new LoginPresenter(this);
        }
        public LoginView(String pIcon)
        {
            InitializeComponent();
            _loginPresenter = new LoginPresenter(this);
            this.Icon = new Icon(pIcon);
        }

        public LoginPresenter Presenter
        {
            get
            {
                return _loginPresenter;
            }
            set
            {
                if (value == null) return;
                _loginPresenter = value;
                _loginPresenter.View = this;
            }
        }

            
        private void btnAutenticacao_Click(object sender, EventArgs e)
        {
            Autenticar();
            Dispose();
        }
        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                btnAutenticacao_Click(null, null);
        }

        #region Métodos Públicos

        public void CarregarLogo(Image pImage)
        {
            pbSystemLogo.Image = pImage;
        }

        public void CarregarTituloForm(string pTitulo)
        {
            Text = pTitulo;
        }

        public void FecharView()
        {
            Hide();
        }

        public void ExibirView()
        {
            Show();
        }

        #endregion Métodos Públicos

        
    }
}
