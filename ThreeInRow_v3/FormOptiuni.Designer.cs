
namespace ThreeInRow_v3
{
    partial class FormOptiuni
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
            this.btnSave = new System.Windows.Forms.Button();
            this.txtNume0 = new System.Windows.Forms.TextBox();
            this.txtNumeX = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(323, 219);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Save Settings";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.TextChanged += new System.EventHandler(this.btnSave_Click);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtNume0
            // 
            this.txtNume0.Location = new System.Drawing.Point(309, 184);
            this.txtNume0.Name = "txtNume0";
            this.txtNume0.Size = new System.Drawing.Size(100, 20);
            this.txtNume0.TabIndex = 1;
            // 
            // txtNumeX
            // 
            this.txtNumeX.Location = new System.Drawing.Point(309, 158);
            this.txtNumeX.Name = "txtNumeX";
            this.txtNumeX.Size = new System.Drawing.Size(100, 20);
            this.txtNumeX.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(320, 119);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Schimba Numele";
            // 
            // FormOptiuni
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtNumeX);
            this.Controls.Add(this.txtNume0);
            this.Controls.Add(this.btnSave);
            this.Name = "FormOptiuni";
            this.Text = "FormOptiuni";
            this.Load += new System.EventHandler(this.FormOptiuni_Load_1);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtNume0;
        private System.Windows.Forms.TextBox txtNumeX;
        private System.Windows.Forms.Label label1;
    }
}