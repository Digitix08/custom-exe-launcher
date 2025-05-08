
namespace custom_exe_launcher
{
    partial class SelApp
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
            this.components = new System.ComponentModel.Container();
            this.MainText = new System.Windows.Forms.TextBox();
            this.cancelButton = new System.Windows.Forms.Button();
            this.startButton = new System.Windows.Forms.Button();
            this.addButton = new System.Windows.Forms.Button();
            this.textName = new System.Windows.Forms.TextBox();
            this.command = new System.Windows.Forms.Label();
            this.name = new System.Windows.Forms.Label();
            this.textComm = new System.Windows.Forms.TextBox();
            this.Action = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.listView1 = new System.Windows.Forms.ListView();
            this.nameCol = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.keyCol = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // MainText
            // 
            this.MainText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainText.Location = new System.Drawing.Point(0, 0);
            this.MainText.Multiline = true;
            this.MainText.Name = "MainText";
            this.MainText.Size = new System.Drawing.Size(489, 450);
            this.MainText.TabIndex = 1;
            // 
            // cancelButton
            // 
            this.cancelButton.Location = new System.Drawing.Point(293, 428);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(75, 19);
            this.cancelButton.TabIndex = 8;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // startButton
            // 
            this.startButton.Location = new System.Drawing.Point(218, 428);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(69, 19);
            this.startButton.TabIndex = 7;
            this.startButton.Text = "Test";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += new System.EventHandler(this.startButton_Click);
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(143, 428);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(69, 19);
            this.addButton.TabIndex = 6;
            this.addButton.Text = "Add";
            this.addButton.UseVisualStyleBackColor = true;
            // 
            // textName
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.textName, 3);
            this.textName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textName.Location = new System.Drawing.Point(143, 378);
            this.textName.Name = "textName";
            this.textName.Size = new System.Drawing.Size(343, 20);
            this.textName.TabIndex = 3;
            this.textName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textName_KeyDown);
            // 
            // command
            // 
            this.command.AutoSize = true;
            this.command.Dock = System.Windows.Forms.DockStyle.Fill;
            this.command.Location = new System.Drawing.Point(3, 400);
            this.command.Name = "command";
            this.command.Size = new System.Drawing.Size(134, 25);
            this.command.TabIndex = 2;
            this.command.Text = "Application Command";
            this.command.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // name
            // 
            this.name.AutoSize = true;
            this.name.Dock = System.Windows.Forms.DockStyle.Fill;
            this.name.Location = new System.Drawing.Point(3, 375);
            this.name.Name = "name";
            this.name.Size = new System.Drawing.Size(134, 25);
            this.name.TabIndex = 1;
            this.name.Text = "Application Name (search)";
            this.name.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // textComm
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.textComm, 3);
            this.textComm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textComm.Location = new System.Drawing.Point(143, 403);
            this.textComm.Name = "textComm";
            this.textComm.Size = new System.Drawing.Size(343, 20);
            this.textComm.TabIndex = 4;
            // 
            // Action
            // 
            this.Action.AutoSize = true;
            this.Action.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Action.Location = new System.Drawing.Point(3, 425);
            this.Action.Name = "Action";
            this.Action.Size = new System.Drawing.Size(134, 25);
            this.Action.TabIndex = 5;
            this.Action.Text = "Action";
            this.Action.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.listView1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.Action, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.textComm, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.name, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.command, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.textName, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.addButton, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.startButton, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this.cancelButton, 3, 3);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(489, 450);
            this.tableLayoutPanel1.TabIndex = 2;
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.nameCol,
            this.keyCol});
            this.tableLayoutPanel1.SetColumnSpan(this.listView1, 4);
            this.listView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listView1.FullRowSelect = true;
            this.listView1.HideSelection = false;
            this.listView1.LabelEdit = true;
            this.listView1.Location = new System.Drawing.Point(3, 3);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(483, 369);
            this.listView1.TabIndex = 10;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            this.listView1.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.listView1_ColumnClick);
            this.listView1.Click += new System.EventHandler(this.listView1_Click);
            this.listView1.DoubleClick += new System.EventHandler(this.listView1_DoubleClick);
            this.listView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listView1_KeyDown);
            this.listView1.KeyUp += new System.Windows.Forms.KeyEventHandler(this.listView1_KeyUp);
            // 
            // nameCol
            // 
            this.nameCol.Text = "Name";
            this.nameCol.Width = 162;
            // 
            // keyCol
            // 
            this.keyCol.Text = "Start Key";
            this.keyCol.Width = 317;
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // SelApp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(489, 450);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.MainText);
            this.Name = "SelApp";
            this.Text = "Select App";
            this.Load += new System.EventHandler(this.SelApp_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox MainText;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.TextBox textName;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label Action;
        private System.Windows.Forms.TextBox textComm;
        private System.Windows.Forms.Label name;
        private System.Windows.Forms.Label command;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader nameCol;
        private System.Windows.Forms.ColumnHeader keyCol;
        private System.Windows.Forms.ImageList imageList1;
    }
}