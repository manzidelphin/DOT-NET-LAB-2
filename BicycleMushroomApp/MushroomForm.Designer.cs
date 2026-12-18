namespace BicycleMushroomApp
{
    partial class MushroomForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblGills = new System.Windows.Forms.Label();
            this.lblForest = new System.Windows.Forms.Label();
            this.lblRing = new System.Windows.Forms.Label();
            this.lblConvex = new System.Windows.Forms.Label();
            this.cmbGills = new System.Windows.Forms.ComboBox();
            this.cmbForest = new System.Windows.Forms.ComboBox();
            this.cmbRing = new System.Windows.Forms.ComboBox();
            this.cmbConvex = new System.Windows.Forms.ComboBox();
            this.btnIdentify = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(28, 32);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(467, 46);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Mushroom Identification";
            // 
            // lblGills
            // 
            this.lblGills.AutoSize = true;
            this.lblGills.Location = new System.Drawing.Point(37, 102);
            this.lblGills.Name = "lblGills";
            this.lblGills.Size = new System.Drawing.Size(295, 25);
            this.lblGills.TabIndex = 1;
            this.lblGills.Text = "Does your mushroom have gills?";
            // 
            // lblForest
            // 
            this.lblForest.AutoSize = true;
            this.lblForest.Location = new System.Drawing.Point(37, 179);
            this.lblForest.Name = "lblForest";
            this.lblForest.Size = new System.Drawing.Size(345, 25);
            this.lblForest.TabIndex = 2;
            this.lblForest.Text = "Does your mushroom grow in a forest?";
            // 
            // lblRing
            // 
            this.lblRing.AutoSize = true;
            this.lblRing.Location = new System.Drawing.Point(37, 264);
            this.lblRing.Name = "lblRing";
            this.lblRing.Size = new System.Drawing.Size(310, 25);
            this.lblRing.TabIndex = 3;
            this.lblRing.Text = "Does your mushroom have a ring?";
            // 
            // lblConvex
            // 
            this.lblConvex.AutoSize = true;
            this.lblConvex.Location = new System.Drawing.Point(37, 345);
            this.lblConvex.Name = "lblConvex";
            this.lblConvex.Size = new System.Drawing.Size(378, 25);
            this.lblConvex.TabIndex = 4;
            this.lblConvex.Text = "Does your mushroom have a convex cup?";
            // 
            // cmbGills
            // 
            this.cmbGills.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGills.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbGills.FormattingEnabled = true;
            this.cmbGills.Items.AddRange(new object[] {
            "Yes",
            "No"});
            this.cmbGills.Location = new System.Drawing.Point(42, 131);
            this.cmbGills.Name = "cmbGills";
            this.cmbGills.Size = new System.Drawing.Size(521, 34);
            this.cmbGills.TabIndex = 0;
            // 
            // cmbForest
            // 
            this.cmbForest.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbForest.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbForest.FormattingEnabled = true;
            this.cmbForest.Items.AddRange(new object[] {
            "Yes",
            "No"});
            this.cmbForest.Location = new System.Drawing.Point(42, 207);
            this.cmbForest.Name = "cmbForest";
            this.cmbForest.Size = new System.Drawing.Size(521, 34);
            this.cmbForest.TabIndex = 1;
            // 
            // cmbRing
            // 
            this.cmbRing.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRing.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbRing.FormattingEnabled = true;
            this.cmbRing.Items.AddRange(new object[] {
            "Yes",
            "No"});
            this.cmbRing.Location = new System.Drawing.Point(42, 292);
            this.cmbRing.Name = "cmbRing";
            this.cmbRing.Size = new System.Drawing.Size(521, 34);
            this.cmbRing.TabIndex = 2;
            // 
            // cmbConvex
            // 
            this.cmbConvex.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbConvex.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbConvex.FormattingEnabled = true;
            this.cmbConvex.Items.AddRange(new object[] {
            "Yes",
            "No"});
            this.cmbConvex.Location = new System.Drawing.Point(42, 373);
            this.cmbConvex.Name = "cmbConvex";
            this.cmbConvex.Size = new System.Drawing.Size(521, 34);
            this.cmbConvex.TabIndex = 3;
            // 
            // btnIdentify
            // 
            this.btnIdentify.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnIdentify.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIdentify.ForeColor = System.Drawing.Color.White;
            this.btnIdentify.Location = new System.Drawing.Point(42, 432);
            this.btnIdentify.Name = "btnIdentify";
            this.btnIdentify.Size = new System.Drawing.Size(219, 37);
            this.btnIdentify.TabIndex = 4;
            this.btnIdentify.Text = "Identify";
            this.btnIdentify.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(344, 432);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(219, 37);
            this.btnClear.TabIndex = 5;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            this.btnBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.Location = new System.Drawing.Point(42, 488);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(219, 37);
            this.btnBack.TabIndex = 6;
            this.btnBack.Text = "Back to Options";
            this.btnBack.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.Location = new System.Drawing.Point(344, 488);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(219, 37);
            this.btnLogout.TabIndex = 7;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            // 
            // MushroomForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(811, 554);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnIdentify);
            this.Controls.Add(this.cmbConvex);
            this.Controls.Add(this.cmbRing);
            this.Controls.Add(this.cmbForest);
            this.Controls.Add(this.cmbGills);
            this.Controls.Add(this.lblConvex);
            this.Controls.Add(this.lblRing);
            this.Controls.Add(this.lblForest);
            this.Controls.Add(this.lblGills);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "MushroomForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mushroom Identification";
            this.Load += new System.EventHandler(this.MushroomForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblGills;
        private System.Windows.Forms.Label lblForest;
        private System.Windows.Forms.Label lblRing;
        private System.Windows.Forms.Label lblConvex;
        private System.Windows.Forms.ComboBox cmbGills;
        private System.Windows.Forms.ComboBox cmbForest;
        private System.Windows.Forms.ComboBox cmbRing;
        private System.Windows.Forms.ComboBox cmbConvex;
        private System.Windows.Forms.Button btnIdentify;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnLogout;
    }
}