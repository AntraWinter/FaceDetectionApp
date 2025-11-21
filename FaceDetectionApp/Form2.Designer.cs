namespace FaceDetectionApp
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox pictureBoxObject;
        private System.Windows.Forms.PictureBox pictureBoxScene;
        private System.Windows.Forms.PictureBox pictureBoxResult;
        private System.Windows.Forms.Button btnLoadObject;
        private System.Windows.Forms.Button btnLoadScene;
        private System.Windows.Forms.Button btnProcess;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
			this.pictureBoxObject = new System.Windows.Forms.PictureBox();
			this.pictureBoxScene = new System.Windows.Forms.PictureBox();
			this.pictureBoxResult = new System.Windows.Forms.PictureBox();
			this.btnLoadObject = new System.Windows.Forms.Button();
			this.btnLoadScene = new System.Windows.Forms.Button();
			this.btnProcess = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.pictureBoxObject)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBoxScene)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBoxResult)).BeginInit();
			this.SuspendLayout();
			// 
			// pictureBoxObject
			// 
			this.pictureBoxObject.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.pictureBoxObject.Location = new System.Drawing.Point(20, 20);
			this.pictureBoxObject.Name = "pictureBoxObject";
			this.pictureBoxObject.Size = new System.Drawing.Size(320, 240);
			this.pictureBoxObject.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.pictureBoxObject.TabIndex = 0;
			this.pictureBoxObject.TabStop = false;
			// 
			// pictureBoxScene
			// 
			this.pictureBoxScene.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.pictureBoxScene.Location = new System.Drawing.Point(360, 20);
			this.pictureBoxScene.Name = "pictureBoxScene";
			this.pictureBoxScene.Size = new System.Drawing.Size(320, 240);
			this.pictureBoxScene.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.pictureBoxScene.TabIndex = 1;
			this.pictureBoxScene.TabStop = false;
			// 
			// pictureBoxResult
			// 
			this.pictureBoxResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.pictureBoxResult.Location = new System.Drawing.Point(20, 280);
			this.pictureBoxResult.Name = "pictureBoxResult";
			this.pictureBoxResult.Size = new System.Drawing.Size(660, 280);
			this.pictureBoxResult.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.pictureBoxResult.TabIndex = 2;
			this.pictureBoxResult.TabStop = false;
			// 
			// btnLoadObject
			// 
			this.btnLoadObject.Location = new System.Drawing.Point(700, 20);
			this.btnLoadObject.Name = "btnLoadObject";
			this.btnLoadObject.Size = new System.Drawing.Size(160, 30);
			this.btnLoadObject.TabIndex = 3;
			this.btnLoadObject.Text = "Загрузить объект";
			this.btnLoadObject.UseVisualStyleBackColor = true;
			this.btnLoadObject.Click += new System.EventHandler(this.btnLoadObject_Click);
			// 
			// btnLoadScene
			// 
			this.btnLoadScene.Location = new System.Drawing.Point(700, 60);
			this.btnLoadScene.Name = "btnLoadScene";
			this.btnLoadScene.Size = new System.Drawing.Size(160, 30);
			this.btnLoadScene.TabIndex = 4;
			this.btnLoadScene.Text = "Загрузить сцену";
			this.btnLoadScene.UseVisualStyleBackColor = true;
			this.btnLoadScene.Click += new System.EventHandler(this.btnLoadScene_Click);
			// 
			// btnProcess
			// 
			this.btnProcess.Location = new System.Drawing.Point(700, 100);
			this.btnProcess.Name = "btnProcess";
			this.btnProcess.Size = new System.Drawing.Size(160, 30);
			this.btnProcess.TabIndex = 5;
			this.btnProcess.Text = "Обработать";
			this.btnProcess.UseVisualStyleBackColor = true;
			this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
			// 
			// Form2
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(880, 580);
			this.Controls.Add(this.btnProcess);
			this.Controls.Add(this.btnLoadScene);
			this.Controls.Add(this.btnLoadObject);
			this.Controls.Add(this.pictureBoxResult);
			this.Controls.Add(this.pictureBoxScene);
			this.Controls.Add(this.pictureBoxObject);
			this.Name = "Form2";
			this.Text = "Form2";
			((System.ComponentModel.ISupportInitialize)(this.pictureBoxObject)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBoxScene)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBoxResult)).EndInit();
			this.ResumeLayout(false);

        }
	}
}