namespace FaceDetectionApp
{
	partial class Form3
	{
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.PictureBox pictureBox;
		private System.Windows.Forms.Button btnLoad;
		private System.Windows.Forms.Button btnFindContours;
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
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.pictureBox = new System.Windows.Forms.PictureBox();
			this.btnLoad = new System.Windows.Forms.Button();
			this.btnFindContours = new System.Windows.Forms.Button();
			this.selectedLanguage = new System.Windows.Forms.ComboBox();
			this.textBox = new System.Windows.Forms.TextBox();
			this.buttonClear = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
			this.SuspendLayout();
			// 
			// pictureBox
			// 
			this.pictureBox.BackColor = System.Drawing.Color.LightGray;
			this.pictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.pictureBox.Location = new System.Drawing.Point(20, 40);
			this.pictureBox.Name = "pictureBox";
			this.pictureBox.Size = new System.Drawing.Size(596, 520);
			this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.pictureBox.TabIndex = 0;
			this.pictureBox.TabStop = false;
			// 
			// btnLoad
			// 
			this.btnLoad.Location = new System.Drawing.Point(20, 10);
			this.btnLoad.Name = "btnLoad";
			this.btnLoad.Size = new System.Drawing.Size(188, 24);
			this.btnLoad.TabIndex = 2;
			this.btnLoad.Text = "Загрузить изображение";
			this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
			// 
			// btnFindContours
			// 
			this.btnFindContours.Location = new System.Drawing.Point(341, 10);
			this.btnFindContours.Name = "btnFindContours";
			this.btnFindContours.Size = new System.Drawing.Size(130, 24);
			this.btnFindContours.TabIndex = 3;
			this.btnFindContours.Text = "Найти контуры";
			this.btnFindContours.Click += new System.EventHandler(this.btnFindContours_Click);
			// 
			// selectedLanguage
			// 
			this.selectedLanguage.FormattingEnabled = true;
			this.selectedLanguage.Items.AddRange(new object[] {
            "rus",
            "rus+eng",
            "eng"});
			this.selectedLanguage.Location = new System.Drawing.Point(214, 10);
			this.selectedLanguage.Name = "selectedLanguage";
			this.selectedLanguage.Size = new System.Drawing.Size(121, 24);
			this.selectedLanguage.TabIndex = 4;
			this.selectedLanguage.SelectedIndexChanged += new System.EventHandler(this.selectedLanguage_SelectedIndexChanged);
			// 
			// textBox
			// 
			this.textBox.BackColor = System.Drawing.SystemColors.ButtonHighlight;
			this.textBox.Location = new System.Drawing.Point(22, 572);
			this.textBox.Multiline = true;
			this.textBox.Name = "textBox";
			this.textBox.ReadOnly = true;
			this.textBox.Size = new System.Drawing.Size(594, 168);
			this.textBox.TabIndex = 5;
			// 
			// buttonClear
			// 
			this.buttonClear.Location = new System.Drawing.Point(477, 12);
			this.buttonClear.Name = "buttonClear";
			this.buttonClear.Size = new System.Drawing.Size(139, 23);
			this.buttonClear.TabIndex = 6;
			this.buttonClear.Text = "Очистить";
			this.buttonClear.UseVisualStyleBackColor = true;
			this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
			// 
			// Form3
			// 
			this.BackColor = System.Drawing.Color.White;
			this.ClientSize = new System.Drawing.Size(628, 752);
			this.Controls.Add(this.buttonClear);
			this.Controls.Add(this.textBox);
			this.Controls.Add(this.selectedLanguage);
			this.Controls.Add(this.pictureBox);
			this.Controls.Add(this.btnLoad);
			this.Controls.Add(this.btnFindContours);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.MaximizeBox = false;
			this.Name = "Form3";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Form3";
			((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.ComboBox selectedLanguage;
		private System.Windows.Forms.TextBox textBox;
		private System.Windows.Forms.Button buttonClear;
	}
}