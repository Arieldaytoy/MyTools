namespace MyApps
{
    public partial class GetPath : Form
    {
        // 声明一个只读字段，用于存储父窗体的引用，可以为null
        private readonly CollectionOfSmallTools? parentForm;
        // 声明一个事件，当路径被复制时触发，事件处理程序接受一个字符串参数，可以为null
        public event Action<string>? PathCopied;
        /// <summary>
        /// GetPath类的构造函数
        /// </summary>
        /// <param name="parentForm">传递的父窗体实例，用于在需要时与父窗体交互</param>
        public GetPath(CollectionOfSmallTools parentForm)
        {
            InitializeComponent();
            this.parentForm = parentForm;// 将传递的父窗体实例赋值给字段，以便在类中使用
        }
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void GetPath_Load(object sender, EventArgs e)
        {
            LoadSettings();// 加载设置
        }
        /// <summary>
        /// 处理拖动进入事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FilePath_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data!=null &&e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
        }
        /// <summary>
        /// 处理拖放事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FilePath_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data != null)
            {
                if (e.Data.GetDataPresent(DataFormats.FileDrop))
                {
                    if (e.Data.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
                    {
                        FilePath.Text = files[0];
                        if (AutoCopy.Checked)
                        {
                            Clipboard.SetText(FilePath.Text);
                            if (parentForm!=null)
                            {
                                parentForm.OutTip.Text = $"已复制路径-{FilePath.Text}";
                                PathCopied?.Invoke($"已复制路径-{FilePath.Text}"); // 触发复制状态更新事件
                            }
                        }
                    }
                }
            }
        }
        /// <summary>
        /// 加载设置-自动勾选状态
        /// </summary>
        private void LoadSettings()
        {            
            AutoCopy.Checked = Properties.Settings.Default.AutoCopyChecked;
        }
        /// <summary>
        /// 保存设置-自动勾选状态
        /// </summary>
        private void SaveSettings()
        {            
           Properties.Settings.Default.AutoCopyChecked = AutoCopy.Checked;            
           Properties.Settings.Default.Save();
        }
        /// <summary>
        /// 勾选状态变化时保存状态到设置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AutoCopy_CheckedChanged(object sender, EventArgs e)
        {
            SaveSettings();
        }
    }
}
