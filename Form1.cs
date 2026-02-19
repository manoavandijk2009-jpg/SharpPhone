namespace SharpPhone
{
    public partial class frmMain : Form
    {
        //public frmMain()
        //{
        //    InitializeComponent();
        //}

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;

        private void InitializeComponent()
        {
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            this.lblStock = new Label();
            lsbstock = new ListBox();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(66, 575);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(73, 66);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(150, 575);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(190, 66);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(66, 663);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(274, 46);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Location = new Point(379, 9);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new Size(95, 32);
            this.lblStock.TabIndex = 3;
            this.lblStock.Text = "Storage";
            this.lblStock.Click += this.label1_Click;
            // 
            // lsbstock
            // 
            lsbstock.FormattingEnabled = true;
            lsbstock.Location = new Point(379, 44);
            lsbstock.Name = "lsbstock";
            lsbstock.Size = new Size(622, 516);
            lsbstock.TabIndex = 4;
            // 
            // frmMain
            // 
            ClientSize = new Size(1110, 721);
            Controls.Add(lsbstock);
            Controls.Add(this.lblStock);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Name = "frmMain";
            Load += frmMain_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        private void frmMain_Load(object sender, EventArgs e)
        {

        }

        private Label label1;
        private ListBox lsbstock;

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
