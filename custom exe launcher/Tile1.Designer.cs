
namespace custom_exe_launcher
{
    partial class Tile1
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.run = new System.Windows.Forms.Button();
            this.setup = new System.Windows.Forms.Button();
            this.appname = new System.Windows.Forms.Label();
            this.exepath = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // run
            // 
            this.run.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.run.Location = new System.Drawing.Point(384, 3);
            this.run.Name = "run";
            this.run.Size = new System.Drawing.Size(74, 49);
            this.run.TabIndex = 3;
            this.run.Text = "Start";
            this.run.UseVisualStyleBackColor = true;
            this.run.Click += new System.EventHandler(this.run_Click);
            // 
            // setup
            // 
            this.setup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.setup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.setup.Location = new System.Drawing.Point(344, 3);
            this.setup.Name = "setup";
            this.setup.Size = new System.Drawing.Size(34, 49);
            this.setup.TabIndex = 4;
            this.setup.Text = "...";
            this.setup.UseVisualStyleBackColor = true;
            this.setup.Click += new System.EventHandler(this.button1_Click);
            // 
            // appname
            // 
            this.appname.AutoSize = true;
            this.appname.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.appname.Location = new System.Drawing.Point(58, 0);
            this.appname.Name = "appname";
            this.appname.Size = new System.Drawing.Size(102, 25);
            this.appname.TabIndex = 1;
            this.appname.Text = "App name";
            // 
            // exepath
            // 
            this.exepath.AutoSize = true;
            this.tableLayoutPanel2.SetColumnSpan(this.exepath, 4);
            this.exepath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.exepath.Location = new System.Drawing.Point(3, 55);
            this.exepath.Name = "exepath";
            this.exepath.Size = new System.Drawing.Size(455, 27);
            this.exepath.TabIndex = 2;
            this.exepath.Text = "Executable path";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::custom_exe_launcher.Properties.Resources.exe;
            this.pictureBox1.Location = new System.Drawing.Point(3, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(49, 49);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 4;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel2.Controls.Add(this.exepath, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.appname, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.run, 3, 0);
            this.tableLayoutPanel2.Controls.Add(this.setup, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.pictureBox1, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(461, 82);
            this.tableLayoutPanel2.TabIndex = 6;
            // 
            // UserControl1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel2);
            this.Name = "UserControl1";
            this.Size = new System.Drawing.Size(461, 82);
            this.Load += new System.EventHandler(this.UserControl1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button run;
        private System.Windows.Forms.Button setup;
        private System.Windows.Forms.Label appname;
        private System.Windows.Forms.Label exepath;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
