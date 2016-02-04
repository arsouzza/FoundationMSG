using System.Threading;
using System.Windows.Forms;

namespace SplashLoading
{
    public class SplashLoading : Form
    {
        public SplashLoading()
        {
            InitializeComponent();
        }

        private ProgressBar progressBar1;
        private Label label1;
        //Delegate for cross thread call to close
        private delegate void CloseDelegate();

        //The type of form to be displayed as the splash screen.
        private static SplashLoading _splashForm;

        static public void ShowSplashScreen()
        {
            // Make sure it is only launched once.

            if (_splashForm != null)
                return;
            var thread = new Thread(ShowForm) {IsBackground = true};
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
        }

        static private void ShowForm()
        {
            _splashForm = new SplashLoading();
            Application.Run(_splashForm);
        }

        static public void CloseForm()
        {
            _splashForm.Invoke(new CloseDelegate(CloseFormInternal));
        }

        static private void CloseFormInternal()
        {
            _splashForm.Close();
            _splashForm = null;
        }

        private void InitializeComponent()
        {
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(12, 46);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(260, 23);
            this.progressBar1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(75, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(132, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "EM PROCESSAMENTO...";
            // 
            // SplashLoading
            // 
            this.ClientSize = new System.Drawing.Size(284, 96);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.progressBar1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SplashLoading";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
