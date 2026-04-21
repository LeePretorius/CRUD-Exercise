namespace CRUD_App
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
            label1 = new Label();
            txtId = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            label2 = new Label();
            txtName = new TextBox();
            lstProducts = new ListBox();
            label3 = new Label();
            txtPrice = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(180, 43);
            label1.Name = "label1";
            label1.Size = new Size(66, 15);
            label1.TabIndex = 0;
            label1.Text = "Product ID:";
            label1.Click += label1_Click;
            // 
            // txtId
            // 
            txtId.Location = new Point(252, 35);
            txtId.Name = "txtId";
            txtId.Size = new Size(136, 23);
            txtId.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(232, 173);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(313, 173);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(270, 202);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(159, 82);
            label2.Name = "label2";
            label2.Size = new Size(87, 15);
            label2.TabIndex = 5;
            label2.Text = "Product Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(252, 79);
            txtName.Name = "txtName";
            txtName.Size = new Size(136, 23);
            txtName.TabIndex = 7;
            // 
            // lstProducts
            // 
            lstProducts.BackColor = SystemColors.InactiveCaption;
            lstProducts.BorderStyle = BorderStyle.FixedSingle;
            lstProducts.Font = new Font("SimSun", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lstProducts.ForeColor = Color.IndianRed;
            lstProducts.FormattingEnabled = true;
            lstProducts.Location = new Point(504, 12);
            lstProducts.Name = "lstProducts";
            lstProducts.Size = new Size(195, 158);
            lstProducts.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(207, 121);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 9;
            label3.Text = "Price: ";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(252, 118);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(136, 23);
            txtPrice.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._00ab38b9af71e36ea7f3fc43225e40bf;
            ClientSize = new Size(711, 361);
            Controls.Add(txtPrice);
            Controls.Add(label3);
            Controls.Add(lstProducts);
            Controls.Add(txtName);
            Controls.Add(label2);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtId);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtId;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Label label2;
        private TextBox txtName;
        private ListBox lstProducts;
        private Label label3;
        private TextBox txtPrice;
    }
}
