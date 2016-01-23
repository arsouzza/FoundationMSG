using System;
using System.Drawing;

namespace Login.Interface
{
    public interface ILoginView
    {
        #region Eventos

        event Action Autenticar;

        #endregion Eventos

        #region Propriedades

        string Username { get; }
        string Password { get; }

        #endregion Propriedades

        #region Métodos

        void CarregarLogo(Image pImage);
        void CarregarTituloForm(string pTitulo);
        void ExibirView();
        void FecharView();

        #endregion Métodos
    }
}
