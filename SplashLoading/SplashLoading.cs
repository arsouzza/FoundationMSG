using System.Threading;
using System.Windows.Forms;

namespace SplashLoading
{
    public class SplashLoading : Form
    {

        #region Public Constructors

        public SplashLoading()
        {
            InitializeComponent();
            BringToFront();
            TopMost = true;
            this.Icon = new System.Drawing.Icon(@"Icone.ico");
        }

        #endregion

        #region Public Methods

        static public void ExibirSplashLoading()
        {
            if (_splashLoading != null)
                return;
            var thread = new Thread(SplashScreen) { IsBackground = true };
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
        }

        static public void FecharSplashLoading()
        {
            if (_splashLoading != null)
                _splashLoading.Invoke(new DelegateFechar(FecharSplashLoadingInternamente));
        }

        #endregion

        #region Private Fields

        private static SplashLoading _splashLoading;
        private Label _label1;
        private PictureBox _pictureBox1;

        #endregion

        #region Private Delegates

        //Delegate usado para fechar o form que está em thread
        private delegate void DelegateFechar();

        #endregion

        #region Private Methods

        static private void FecharSplashLoadingInternamente()
        {
            _splashLoading.Close();
            _splashLoading = null;
        }

        static private void SplashScreen()
        {
            _splashLoading = new SplashLoading();
            Application.Run(_splashLoading);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SplashLoading));
            this._label1 = new System.Windows.Forms.Label();
            this._pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this._pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // _label1
            // 
            this._label1.AutoSize = true;
            this._label1.Location = new System.Drawing.Point(39, 9);
            this._label1.Name = "_label1";
            this._label1.Size = new System.Drawing.Size(132, 13);
            this._label1.TabIndex = 1;
            this._label1.Text = "EM PROCESSAMENTO...";
            // 
            // _pictureBox1
            // 
            this._pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("_pictureBox1.Image")));
            this._pictureBox1.Location = new System.Drawing.Point(26, 35);
            this._pictureBox1.Name = "_pictureBox1";
            this._pictureBox1.Size = new System.Drawing.Size(158, 23);
            this._pictureBox1.TabIndex = 2;
            this._pictureBox1.TabStop = false;
            // 
            // SplashLoading
            // 
            this.ClientSize = new System.Drawing.Size(207, 70);
            this.Controls.Add(this._pictureBox1);
            this.Controls.Add(this._label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SplashLoading";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.TopMost = true;
            ((System.ComponentModel.ISupportInitialize)(this._pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

    }
}