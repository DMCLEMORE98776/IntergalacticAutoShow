namespace Intergalactic_Galaxy_Auto_Show
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblWalletCredits = new Label();
            lblWelcome = new Label();
            CMBNavigation = new ComboBox();
            BTNSubmit = new Button();
            MTBSubmit = new MaskedTextBox();
            lblSubmit = new Label();
            SuspendLayout();
            // 
            // lblWalletCredits
            // 
            lblWalletCredits.AutoSize = true;
            lblWalletCredits.Location = new Point(383, 457);
            lblWalletCredits.Name = "lblWalletCredits";
            lblWalletCredits.Size = new Size(44, 15);
            lblWalletCredits.TabIndex = 1;
            lblWalletCredits.Text = "Credits";
            lblWalletCredits.Click += WalletCredits_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(12, 426);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(60, 15);
            lblWelcome.TabIndex = 2;
            lblWelcome.Text = "Welcome!";
            lblWelcome.Click += LblWelcome_Click;
            // 
            // CMBNavigation
            // 
            CMBNavigation.FormattingEnabled = true;
            CMBNavigation.Location = new Point(348, 351);
            CMBNavigation.Name = "CMBNavigation";
            CMBNavigation.Size = new Size(121, 23);
            CMBNavigation.TabIndex = 3;
            CMBNavigation.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // BTNSubmit
            // 
            BTNSubmit.Location = new Point(370, 389);
            BTNSubmit.Name = "BTNSubmit";
            BTNSubmit.Size = new Size(75, 23);
            BTNSubmit.TabIndex = 4;
            BTNSubmit.Text = "SUBMIT";
            BTNSubmit.UseVisualStyleBackColor = true;
            BTNSubmit.Click += button1_Click;
            // 
            // MTBSubmit
            // 
            MTBSubmit.Location = new Point(357, 322);
            MTBSubmit.Name = "MTBSubmit";
            MTBSubmit.Size = new Size(100, 23);
            MTBSubmit.TabIndex = 5;
            MTBSubmit.MaskInputRejected += MTBSubmit_MaskInputRejected;
            // 
            // lblSubmit
            // 
            lblSubmit.AutoSize = true;
            lblSubmit.Location = new Point(356, 299);
            lblSubmit.Name = "lblSubmit";
            lblSubmit.Size = new Size(108, 15);
            lblSubmit.TabIndex = 6;
            lblSubmit.Text = "Submit your name!";
            lblSubmit.Click += lblSubmit_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.HOME;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(834, 508);
            Controls.Add(lblSubmit);
            Controls.Add(MTBSubmit);
            Controls.Add(BTNSubmit);
            Controls.Add(CMBNavigation);
            Controls.Add(lblWelcome);
            Controls.Add(lblWalletCredits);
            Name = "MainForm";
            Text = "Intergalactic Galaxy Auto Show!";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }




        #endregion
        private Label lblWalletCredits;
        private Label lblWelcome;
        private ComboBox CMBNavigation;
        private Button BTNSubmit;
        private MaskedTextBox MTBSubmit;
        private Label lblSubmit;
    }
}
