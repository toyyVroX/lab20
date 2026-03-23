namespace lab20
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtAReal;
        private System.Windows.Forms.TextBox txtAImag;
        private System.Windows.Forms.TextBox txtBReal;
        private System.Windows.Forms.TextBox txtBImag;
        private System.Windows.Forms.Button btnDivide;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.Label lblB;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtAReal = new System.Windows.Forms.TextBox();
            this.txtAImag = new System.Windows.Forms.TextBox();
            this.txtBReal = new System.Windows.Forms.TextBox();
            this.txtBImag = new System.Windows.Forms.TextBox();
            this.btnDivide = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblA = new System.Windows.Forms.Label();
            this.lblB = new System.Windows.Forms.Label();

            this.SuspendLayout();

            this.lblA.AutoSize = true;
            this.lblA.Location = new System.Drawing.Point(30, 10);
            this.lblA.Text = "A:";

            this.txtAReal.Location = new System.Drawing.Point(30, 30);
            this.txtAReal.Size = new System.Drawing.Size(100, 23);

            this.txtAImag.Location = new System.Drawing.Point(150, 30);
            this.txtAImag.Size = new System.Drawing.Size(100, 23);

            this.lblB.AutoSize = true;
            this.lblB.Location = new System.Drawing.Point(30, 60);
            this.lblB.Text = "B:";

            this.txtBReal.Location = new System.Drawing.Point(30, 80);
            this.txtBReal.Size = new System.Drawing.Size(100, 23);

            this.txtBImag.Location = new System.Drawing.Point(150, 80);
            this.txtBImag.Size = new System.Drawing.Size(100, 23);

            this.btnDivide.Location = new System.Drawing.Point(30, 120);
            this.btnDivide.Size = new System.Drawing.Size(220, 30);
            this.btnDivide.Text = "Поділити";
            this.btnDivide.Click += new System.EventHandler(this.btnDivide_Click);

            this.lblResult.Location = new System.Drawing.Point(30, 170);
            this.lblResult.Size = new System.Drawing.Size(300, 30);
            this.lblResult.Text = "Результат:";

            this.ClientSize = new System.Drawing.Size(300, 230);
            this.Controls.Add(this.lblA);
            this.Controls.Add(this.lblB);
            this.Controls.Add(this.txtAReal);
            this.Controls.Add(this.txtAImag);
            this.Controls.Add(this.txtBReal);
            this.Controls.Add(this.txtBImag);
            this.Controls.Add(this.btnDivide);
            this.Controls.Add(this.lblResult);
            this.Text = "Ділення комплексних чисел";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}