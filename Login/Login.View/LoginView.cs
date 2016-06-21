using Login.Interface;
using Login.Presenter;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Login.View
{
    public partial class LoginView : Form, ILoginView
    {

        #region Public Constructors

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

        #endregion

        #region Public Events

        public event Action Autenticar;

        #endregion

        #region Public Properties

        public string Password { get { return txtUsername.Text; } }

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

        public string Username { get { return txtUsername.Text; } }

        #endregion

        #region Public Methods

        public void CarregarLogo(Image pImage)
        {
            //pbSystemLogo.Image = pImage;
        }

        public void CarregarTituloForm(string pTitulo)
        {
            Text = pTitulo;
        }

        public void ExibirView()
        {
            Show();
        }

        public void FecharView()
        {
            Hide();
        }

        #endregion

        #region Private Fields

        private LoginPresenter _loginPresenter;

        #endregion

        #region Private Methods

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

        #endregion

    }
}