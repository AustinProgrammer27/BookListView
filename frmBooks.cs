using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BookListView
{
    public partial class frmBooks : Form
    {
        // 書名、作者、類別：依照投影片 6.2 圖書管理程式設定
        private readonly string[] b_name =
        {
            "三國演義", "西遊記", "唐詩三百首", "楚辭",
            "西廂記", "水滸傳", "紅樓夢", "牡丹亭"
        };

        private readonly string[] author =
        {
            "羅貫中", "吳承恩", "孫洙", "劉向",
            "王實甫", "施耐庵", "曹雪芹", "湯顯祖"
        };

        private readonly string[] kind =
        {
            "章回小說", "章回小說", "詩選", "詩歌",
            "戲曲", "章回小說", "章回小說", "戲曲"
        };

        public frmBooks()
        {
            InitializeComponent();
        }

        private void frmBooks_Load(object sender, EventArgs e)
        {
            LoadBookImages();
            InitializeViewComboBox();
            InitializeBookColumns();
            LoadBookItems();
        }

        private void InitializeViewComboBox()
        {
            cmbView.Items.Clear();
            cmbView.Items.Add("大圖示");
            cmbView.Items.Add("詳細資料");
            cmbView.Items.Add("小圖示");
            cmbView.Items.Add("清單");
            cmbView.Items.Add("大圖示加詳細資料");
            cmbView.SelectedIndex = 0;   // 預設選取第一個項目
        }

        private void InitializeBookColumns()
        {
            lvwBooks.Columns.Clear();
            lvwBooks.Columns.Add("書名", 120);
            lvwBooks.Columns.Add("作者", 90);
            lvwBooks.Columns.Add("類別", 100);
        }

        private void LoadBookItems()
        {
            lvwBooks.Items.Clear();
            lvwBooks.BeginUpdate();

            for (int i = 0; i < b_name.Length; i++)
            {
                ListViewItem lvi = new ListViewItem(b_name[i]);
                lvi.SubItems.Add(author[i]);
                lvi.SubItems.Add(kind[i]);
                lvi.ImageIndex = i;
                lvwBooks.Items.Add(lvi);
            }

            lvwBooks.EndUpdate();
        }

        private void LoadBookImages()
        {
            imgL.Images.Clear();
            imgS.Images.Clear();

            for (int i = 0; i < b_name.Length; i++)
            {
                string imagePath = Path.Combine(Application.StartupPath, "Images", $"Book{i + 1}.bmp");

                if (File.Exists(imagePath))
                {
                    using (Image original = Image.FromFile(imagePath))
                    {
                        // 使用 new Bitmap 複製圖片，避免檔案被 Image.FromFile 鎖住
                        imgL.Images.Add(new Bitmap(original));
                        imgS.Images.Add(new Bitmap(original));
                    }
                }
                else
                {
                    Bitmap fallback = CreateFallbackCover(b_name[i]);
                    imgL.Images.Add(fallback);
                    imgS.Images.Add(new Bitmap(fallback));
                }
            }
        }

        private Bitmap CreateFallbackCover(string bookName)
        {
            Bitmap bmp = new Bitmap(90, 120);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Font font = new Font("Microsoft JhengHei UI", 10, FontStyle.Bold))
            using (Brush background = new SolidBrush(Color.Gray))
            using (Brush textBrush = new SolidBrush(Color.Yellow))
            {
                g.FillRectangle(background, 0, 0, bmp.Width, bmp.Height);

                int y = 8;
                foreach (char c in bookName)
                {
                    g.DrawString(c.ToString(), font, textBrush, 35, y);
                    y += 16;
                    if (y > 100) break;
                }
            }
            return bmp;
        }

        private void cmbView_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 根據 cmbView 的 SelectedIndex 屬性值，設定 ListView 檢視方式
            switch (cmbView.SelectedIndex)
            {
                case 0:     // 大圖示
                    lvwBooks.View = View.LargeIcon;
                    break;
                case 1:     // 詳細資料
                    lvwBooks.View = View.Details;
                    break;
                case 2:     // 小圖示
                    lvwBooks.View = View.SmallIcon;
                    break;
                case 3:     // 清單
                    lvwBooks.View = View.List;
                    break;
                case 4:     // 大圖示加詳細資料
                    lvwBooks.View = View.Tile;
                    break;
            }
        }

        private void lvwBooks_ItemActivate(object sender, EventArgs e)
        {
            if (lvwBooks.SelectedItems.Count == 0)
            {
                return;
            }

            string strBookname = lvwBooks.SelectedItems[0].Text;
            bool exist = lstBorrow.Items.Contains(strBookname);

            if (!exist)
            {
                DialogResult dr = MessageBox.Show(
                    "確定要借閱嗎?",
                    strBookname,
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    lstBorrow.Items.Add(strBookname);
                }
            }
            else
            {
                MessageBox.Show(
                    "此書已在借書清單中。",
                    strBookname,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void lstBorrow_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
