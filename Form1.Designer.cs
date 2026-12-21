namespace ToolStrip
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            toolStrip1 = new System.Windows.Forms.ToolStrip();
            tsbLimpiar = new ToolStripButton();
            tsbRojo = new ToolStripButton();
            textBox1 = new TextBox();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { tsbLimpiar, tsbRojo });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 25);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // tsbLimpiar
            // 
            tsbLimpiar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbLimpiar.Image = (Image)resources.GetObject("tsbLimpiar.Image");
            tsbLimpiar.ImageTransparentColor = Color.Magenta;
            tsbLimpiar.Name = "tsbLimpiar";
            tsbLimpiar.Size = new Size(51, 22);
            tsbLimpiar.Text = "Limpiar";
            tsbLimpiar.Click += tsbLimpiar_Click;
            // 
            // tsbRojo
            // 
            tsbRojo.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbRojo.Image = (Image)resources.GetObject("tsbRojo.Image");
            tsbRojo.ImageTransparentColor = Color.Magenta;
            tsbRojo.Name = "tsbRojo";
            tsbRojo.Size = new Size(35, 22);
            tsbRojo.Text = "Rojo";
            tsbRojo.Click += tsbRojo_Click;
            // 
            // textBox1
            // 
            textBox1.Dock = DockStyle.Fill;
            textBox1.Location = new Point(0, 25);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(800, 425);
            textBox1.TabIndex = 1;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBox1);
            Controls.Add(toolStrip1);
            Name = "Form1";
            Text = "Form1";
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private TextBox textBox1;
        private ToolStripButton tsbLimpiar;
        private ToolStripButton tsbRojo;
    }
}
