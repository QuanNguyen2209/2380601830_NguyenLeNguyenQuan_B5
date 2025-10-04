using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace _2380601830_NguyenLeNguyenQuan_TH3
{
    public partial class Form1 : Form
    {
        private string currentFile = null;

        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Nạp font hệ thống vào toolStripComboBox1
            InstalledFontCollection fonts = new InstalledFontCollection();
            foreach (FontFamily font in fonts.Families)
                toolStripComboBox1.Items.Add(font.Name);
            toolStripComboBox1.SelectedItem = "Tahoma";

            // Nạp size vào toolStripComboBox2
            for (int i = 8; i <= 72; i++)
                toolStripComboBox2.Items.Add(i);
            toolStripComboBox2.SelectedItem = 14;

            // Đặt font mặc định cho RichTextBox
            richTextBox1.Font = new Font("Tahoma", 14);

            // Gán sự kiện thay đổi font/size
            toolStripComboBox1.SelectedIndexChanged += ToolStripComboBoxFontOrSize_Changed;
            toolStripComboBox2.SelectedIndexChanged += ToolStripComboBoxFontOrSize_Changed;

            // Gán sự kiện cho các nút định dạng
            btnBold.Click += BtnBold_Click;
            BtnItalic.Click += BtnItalic_Click;
            btnUnderLine.Click += BtnUnderLine_Click;

            // Gán sự kiện cho menu
            tạoVănBảnMớiToolStripMenuItem.Click += TạoVănBảnMớiToolStripMenuItem_Click;
            mởTậpTinToolStripMenuItem.Click += MởTậpTinToolStripMenuItem_Click;
            lưuNộiDungVănBảnToolStripMenuItem.Click += LưuNộiDungVănBảnToolStripMenuItem_Click;

            // Gán sự kiện cho nút mở/lưu trên ToolStrip nếu muốn
            btnOpen.Click += MởTậpTinToolStripMenuItem_Click;
            btnSave.Click += LưuNộiDungVănBảnToolStripMenuItem_Click;
        }

        private void ToolStripComboBoxFontOrSize_Changed(object sender, EventArgs e)
        {
            if (toolStripComboBox1.SelectedItem == null || toolStripComboBox2.SelectedItem == null)
                return;
            string fontName = toolStripComboBox1.SelectedItem.ToString();
            float fontSize = float.Parse(toolStripComboBox2.SelectedItem.ToString());
            FontStyle style = richTextBox1.SelectionFont?.Style ?? FontStyle.Regular;
            if (richTextBox1.SelectionLength > 0)
                richTextBox1.SelectionFont = new Font(fontName, fontSize, style);
            else
                richTextBox1.Font = new Font(fontName, fontSize, style);
        }

        private void TạoVănBảnMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            toolStripComboBox1.SelectedItem = "Tahoma";
            toolStripComboBox2.SelectedItem = 14;
            richTextBox1.Font = new Font("Tahoma", 14);
            currentFile = null;
        }

        private void MởTậpTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Rich Text Files (*.rtf)|*.rtf|Text Files (*.txt)|*.txt";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                if (ofd.FileName.EndsWith(".rtf"))
                    richTextBox1.LoadFile(ofd.FileName, RichTextBoxStreamType.RichText);
                else
                    richTextBox1.LoadFile(ofd.FileName, RichTextBoxStreamType.PlainText);
                currentFile = ofd.FileName;
            }
        }

        private void LưuNộiDungVănBảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFile))
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Rich Text Files (*.rtf)|*.rtf";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    richTextBox1.SaveFile(sfd.FileName, RichTextBoxStreamType.RichText);
                    currentFile = sfd.FileName;
                    MessageBox.Show("Lưu file thành công.");
                }
            }
            else
            {
                richTextBox1.SaveFile(currentFile, RichTextBoxStreamType.RichText);
                MessageBox.Show("Lưu file thành công.");
            }
        }

        private void địnhDạngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowHelp = true;
            fontDlg.Font = richTextBox1.SelectionFont ?? richTextBox1.Font;
            fontDlg.Color = richTextBox1.SelectionColor;

            if (fontDlg.ShowDialog() == DialogResult.OK)
            {
                if (richTextBox1.SelectionLength > 0)
                {
                    richTextBox1.SelectionFont = fontDlg.Font;
                    richTextBox1.SelectionColor = fontDlg.Color;
                }
                else
                {
                    richTextBox1.Font = fontDlg.Font;
                    richTextBox1.ForeColor = fontDlg.Color;
                }
            }
        }

        private void BtnBold_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Bold);
        }

        private void BtnItalic_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Italic);
        }

        private void BtnUnderLine_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Underline);
        }

        private void ToggleFontStyle(FontStyle style)
        {
            if (richTextBox1.SelectionFont != null)
            {
                Font currentFont = richTextBox1.SelectionFont;
                FontStyle newStyle = currentFont.Style ^ style;
                richTextBox1.SelectionFont = new Font(currentFont, newStyle);
            }
            else
            {
                Font currentFont = richTextBox1.Font;
                FontStyle newStyle = currentFont.Style ^ style;
                richTextBox1.Font = new Font(currentFont, newStyle);
            }
        }
    }
}