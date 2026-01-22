using System.Text.RegularExpressions;
namespace MyApps
{
    public partial class CaseAbbreviation : Form
    {
        // 声明一个只读字段，用于存储父窗体的引用，可以为null
        private readonly CollectionOfSmallTools? parentForm;
        // 声明一个事件，当路径被复制时触发，事件处理程序接受一个字符串参数，可以为null
        public event Action<string>? PathCopied;
        /// <summary>
        /// GetPath类的构造函数
        /// </summary>
        /// <param name="parentForm">传递的父窗体实例，用于在需要时与父窗体交互</param>
        public CaseAbbreviation(CollectionOfSmallTools parentForm)
        {
            InitializeComponent();
            this.parentForm = parentForm;// 将传递的父窗体实例赋值给字段，以便在类中使用
        }
        private void CaseAbbreviation_Load(object sender, EventArgs e)
        {

        }
        /// <summary>
        /// 按下Enter键时，转换内容的大/小写
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BeforeConversion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CaseText();
            }
        }
        private void Conversion_Changed(object sender, EventArgs e)
        {
            CaseText();
        }
        private void CaseText()
        {
            string beforeText = BeforeConversion.Text;
            if (!string.IsNullOrEmpty(beforeText))
            {
                if (UpperCase.Checked || LowerCase.Checked)
                {
                    AfterConversion.Text = LowerCase.Checked ? beforeText.ToLower() : beforeText.ToUpper();
                }
                else if (FirstUpperCase.Checked)
                {
                    string pattern = LinkText.Text;
                    //string pattern = @"(?<=\b|\s)[a-z]";
                    try
                    {
                        Regex regex = new(pattern);
                        AfterConversion.Text = regex.Replace(beforeText, match => match.Value.ToUpper());
                    }
                    catch (ArgumentException ex)
                    {
                        // 正则表达式无效，处理错误（例如显示错误消息）
                        MessageBox.Show("无效的正则表达式: " + ex.Message);
                        PathCopied?.Invoke($"无效的正则表达式: " + ex.Message);
                    }
                }
            }
        }
    }
}
