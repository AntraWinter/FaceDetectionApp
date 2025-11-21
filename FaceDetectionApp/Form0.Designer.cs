namespace FaceDetectionApp
{
	partial class Form0
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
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
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.lab1 = new System.Windows.Forms.Button();
			this.lab2 = new System.Windows.Forms.Button();
			this.lab3 = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lab1
			// 
			this.lab1.Location = new System.Drawing.Point(12, 12);
			this.lab1.Name = "lab1";
			this.lab1.Size = new System.Drawing.Size(493, 98);
			this.lab1.TabIndex = 0;
			this.lab1.Text = "Лабораторная работа 1";
			this.lab1.UseVisualStyleBackColor = true;
			this.lab1.Click += new System.EventHandler(this.lab1_Click);
			// 
			// lab2
			// 
			this.lab2.Location = new System.Drawing.Point(12, 157);
			this.lab2.Name = "lab2";
			this.lab2.Size = new System.Drawing.Size(493, 98);
			this.lab2.TabIndex = 1;
			this.lab2.Text = "Лабораторная работа 2";
			this.lab2.UseVisualStyleBackColor = true;
			this.lab2.Click += new System.EventHandler(this.lab2_Click);
			// 
			// lab3
			// 
			this.lab3.Location = new System.Drawing.Point(12, 310);
			this.lab3.Name = "lab3";
			this.lab3.Size = new System.Drawing.Size(493, 98);
			this.lab3.TabIndex = 2;
			this.lab3.Text = "Лабораторная работа 3";
			this.lab3.UseVisualStyleBackColor = true;
			this.lab3.Click += new System.EventHandler(this.lab3_Click);
			// 
			// Form0
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(517, 450);
			this.Controls.Add(this.lab3);
			this.Controls.Add(this.lab2);
			this.Controls.Add(this.lab1);
			this.Name = "Form0";
			this.Text = "Form0";
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button lab1;
		private System.Windows.Forms.Button lab2;
		private System.Windows.Forms.Button lab3;
	}
}