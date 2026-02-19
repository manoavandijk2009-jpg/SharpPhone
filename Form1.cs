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
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(67, 64);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(73, 66);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(47, 190);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(190, 51);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(66, 291);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(274, 46);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // frmMain
            // 
            ClientSize = new Size(1110, 721);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Name = "frmMain";
            Load += frmMain_Load;
            ResumeLayout(false);

        }

        private void frmMain_Load(object sender, EventArgs e)
        {

        }
    }
}
