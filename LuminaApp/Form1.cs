//namespace LuminaApp
//{
//    public partial class Form1 : Form
//    {
//        public Form1()
//        {
//            InitializeComponent();
//        }

//        private void Form1_Load(object sender, EventArgs e)
//        {

//        }
//    }
//}

using LuminaApp.DAL;

namespace LuminaApp
{
    public partial class Form1 : Form
    {
        private readonly DatabaseChecker _databaseChecker;

        public Form1(DatabaseChecker databaseChecker)
        {
            InitializeComponent();
            _databaseChecker = databaseChecker;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                bool isConnected =
                    await _databaseChecker.CheckConnectionAsync();

                if (isConnected)
                {
                    MessageBox.Show(
                        "Kết nối database LuminaDB thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Không thể kết nối database LuminaDB!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối database: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
