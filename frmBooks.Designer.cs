namespace BookListView
{
    partial class frmBooks
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListView lvwBooks;
        private System.Windows.Forms.Panel pnlTools;
        private System.Windows.Forms.GroupBox grpView;
        private System.Windows.Forms.ComboBox cmbView;
        private System.Windows.Forms.GroupBox grpBorrow;
        private System.Windows.Forms.ListBox lstBorrow;
        private System.Windows.Forms.Label lblView;
        private System.Windows.Forms.Label lblBorrow;
        private System.Windows.Forms.ImageList imgL;
        private System.Windows.Forms.ImageList imgS;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lvwBooks = new System.Windows.Forms.ListView();
            this.imgL = new System.Windows.Forms.ImageList(this.components);
            this.imgS = new System.Windows.Forms.ImageList(this.components);
            this.pnlTools = new System.Windows.Forms.Panel();
            this.grpBorrow = new System.Windows.Forms.GroupBox();
            this.lstBorrow = new System.Windows.Forms.ListBox();
            this.lblBorrow = new System.Windows.Forms.Label();
            this.grpView = new System.Windows.Forms.GroupBox();
            this.cmbView = new System.Windows.Forms.ComboBox();
            this.lblView = new System.Windows.Forms.Label();
            this.pnlTools.SuspendLayout();
            this.grpBorrow.SuspendLayout();
            this.grpView.SuspendLayout();
            this.SuspendLayout();
            // 
            // lvwBooks
            // 
            this.lvwBooks.Activation = System.Windows.Forms.ItemActivation.TwoClick;
            this.lvwBooks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwBooks.FullRowSelect = true;
            this.lvwBooks.GridLines = true;
            this.lvwBooks.HideSelection = false;
            this.lvwBooks.LargeImageList = this.imgL;
            this.lvwBooks.Location = new System.Drawing.Point(0, 0);
            this.lvwBooks.MultiSelect = false;
            this.lvwBooks.Name = "lvwBooks";
            this.lvwBooks.Size = new System.Drawing.Size(600, 520);
            this.lvwBooks.SmallImageList = this.imgS;
            this.lvwBooks.TabIndex = 0;
            this.lvwBooks.TileSize = new System.Drawing.Size(220, 130);
            this.lvwBooks.UseCompatibleStateImageBehavior = false;
            this.lvwBooks.ItemActivate += new System.EventHandler(this.lvwBooks_ItemActivate);
            // 
            // imgL
            // 
            this.imgL.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.imgL.ImageSize = new System.Drawing.Size(90, 120);
            this.imgL.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // imgS
            // 
            this.imgS.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.imgS.ImageSize = new System.Drawing.Size(15, 20);
            this.imgS.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // pnlTools
            // 
            this.pnlTools.Controls.Add(this.grpBorrow);
            this.pnlTools.Controls.Add(this.grpView);
            this.pnlTools.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlTools.Location = new System.Drawing.Point(600, 0);
            this.pnlTools.Name = "pnlTools";
            this.pnlTools.Padding = new System.Windows.Forms.Padding(8);
            this.pnlTools.Size = new System.Drawing.Size(240, 520);
            this.pnlTools.TabIndex = 1;
            // 
            // grpBorrow
            // 
            this.grpBorrow.Controls.Add(this.lstBorrow);
            this.grpBorrow.Controls.Add(this.lblBorrow);
            this.grpBorrow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpBorrow.Location = new System.Drawing.Point(8, 88);
            this.grpBorrow.Name = "grpBorrow";
            this.grpBorrow.Padding = new System.Windows.Forms.Padding(8);
            this.grpBorrow.Size = new System.Drawing.Size(224, 424);
            this.grpBorrow.TabIndex = 1;
            this.grpBorrow.TabStop = false;
            this.grpBorrow.Text = "借書資訊";
            // 
            // lstBorrow
            // 
            this.lstBorrow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstBorrow.FormattingEnabled = true;
            this.lstBorrow.ItemHeight = 19;
            this.lstBorrow.Location = new System.Drawing.Point(8, 52);
            this.lstBorrow.Name = "lstBorrow";
            this.lstBorrow.Size = new System.Drawing.Size(208, 364);
            this.lstBorrow.TabIndex = 1;
            this.lstBorrow.SelectedIndexChanged += new System.EventHandler(this.lstBorrow_SelectedIndexChanged);
            // 
            // lblBorrow
            // 
            this.lblBorrow.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBorrow.Location = new System.Drawing.Point(8, 28);
            this.lblBorrow.Name = "lblBorrow";
            this.lblBorrow.Size = new System.Drawing.Size(208, 24);
            this.lblBorrow.TabIndex = 0;
            this.lblBorrow.Text = "借書清單：";
            this.lblBorrow.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpView
            // 
            this.grpView.Controls.Add(this.cmbView);
            this.grpView.Controls.Add(this.lblView);
            this.grpView.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpView.Location = new System.Drawing.Point(8, 8);
            this.grpView.Name = "grpView";
            this.grpView.Padding = new System.Windows.Forms.Padding(8);
            this.grpView.Size = new System.Drawing.Size(224, 80);
            this.grpView.TabIndex = 0;
            this.grpView.TabStop = false;
            this.grpView.Text = "檢視設定";
            // 
            // cmbView
            // 
            this.cmbView.Dock = System.Windows.Forms.DockStyle.Top;
            this.cmbView.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbView.FormattingEnabled = true;
            this.cmbView.Location = new System.Drawing.Point(8, 52);
            this.cmbView.Name = "cmbView";
            this.cmbView.Size = new System.Drawing.Size(208, 27);
            this.cmbView.TabIndex = 1;
            this.cmbView.SelectedIndexChanged += new System.EventHandler(this.cmbView_SelectedIndexChanged);
            // 
            // lblView
            // 
            this.lblView.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblView.Location = new System.Drawing.Point(8, 28);
            this.lblView.Name = "lblView";
            this.lblView.Size = new System.Drawing.Size(208, 24);
            this.lblView.TabIndex = 0;
            this.lblView.Text = "檢視方式：";
            this.lblView.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // frmBooks
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(840, 520);
            this.Controls.Add(this.lvwBooks);
            this.Controls.Add(this.pnlTools);
            this.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.MinimumSize = new System.Drawing.Size(760, 480);
            this.Name = "frmBooks";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "圖書管理";
            this.Load += new System.EventHandler(this.frmBooks_Load);
            this.pnlTools.ResumeLayout(false);
            this.grpBorrow.ResumeLayout(false);
            this.grpView.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
