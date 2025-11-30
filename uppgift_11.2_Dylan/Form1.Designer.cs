namespace uppgift_11._2_Dylan
{
    partial class Form1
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
            this.tbx_Kund = new System.Windows.Forms.TextBox();
            this.tbx_Dest = new System.Windows.Forms.TextBox();
            this.tbx_Dagar = new System.Windows.Forms.TextBox();
            this.btn_Boka = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Lst_Info = new System.Windows.Forms.ListBox();
            this.label4 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.tbx_kundSök = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // tbx_Kund
            // 
            this.tbx_Kund.Location = new System.Drawing.Point(87, 12);
            this.tbx_Kund.Name = "tbx_Kund";
            this.tbx_Kund.Size = new System.Drawing.Size(82, 20);
            this.tbx_Kund.TabIndex = 0;
            // 
            // tbx_Dest
            // 
            this.tbx_Dest.Location = new System.Drawing.Point(87, 38);
            this.tbx_Dest.Name = "tbx_Dest";
            this.tbx_Dest.Size = new System.Drawing.Size(82, 20);
            this.tbx_Dest.TabIndex = 1;
            // 
            // tbx_Dagar
            // 
            this.tbx_Dagar.Location = new System.Drawing.Point(87, 64);
            this.tbx_Dagar.Name = "tbx_Dagar";
            this.tbx_Dagar.Size = new System.Drawing.Size(82, 20);
            this.tbx_Dagar.TabIndex = 2;
            // 
            // btn_Boka
            // 
            this.btn_Boka.Location = new System.Drawing.Point(175, 62);
            this.btn_Boka.Name = "btn_Boka";
            this.btn_Boka.Size = new System.Drawing.Size(51, 23);
            this.btn_Boka.TabIndex = 3;
            this.btn_Boka.Text = "Boka";
            this.btn_Boka.UseVisualStyleBackColor = true;
            this.btn_Boka.Click += new System.EventHandler(this.btn_Boka_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Kund:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Destination:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(21, 67);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Antal dagar:";
            // 
            // Lst_Info
            // 
            this.Lst_Info.FormattingEnabled = true;
            this.Lst_Info.Location = new System.Drawing.Point(24, 164);
            this.Lst_Info.Name = "Lst_Info";
            this.Lst_Info.Size = new System.Drawing.Size(202, 95);
            this.Lst_Info.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(94, 114);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Sök kund";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(175, 135);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(37, 23);
            this.button1.TabIndex = 9;
            this.button1.Text = "Sök";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(39, 140);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(38, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Namn:";
            // 
            // tbx_kundSök
            // 
            this.tbx_kundSök.Location = new System.Drawing.Point(87, 137);
            this.tbx_kundSök.Name = "tbx_kundSök";
            this.tbx_kundSök.Size = new System.Drawing.Size(82, 20);
            this.tbx_kundSök.TabIndex = 11;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(253, 283);
            this.Controls.Add(this.tbx_kundSök);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.Lst_Info);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_Boka);
            this.Controls.Add(this.tbx_Dagar);
            this.Controls.Add(this.tbx_Dest);
            this.Controls.Add(this.tbx_Kund);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbx_Kund;
        private System.Windows.Forms.TextBox tbx_Dest;
        private System.Windows.Forms.TextBox tbx_Dagar;
        private System.Windows.Forms.Button btn_Boka;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox Lst_Info;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbx_kundSök;
    }
}

