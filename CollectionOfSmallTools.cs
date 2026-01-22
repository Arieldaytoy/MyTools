namespace MyApps
{
    public partial class CollectionOfSmallTools : Form
    {
        public readonly Dictionary<string, Form> tools = [];
        public CollectionOfSmallTools()
        {
            InitializeComponent();
            // 初始化工具窗体并添加到字典
            tools.Add("getPath", new GetPath(this));
            tools.Add("caseAbbreviation", new CaseAbbreviation(this));
            tools.Add("ocr", new Ocr(this));
            tools.Add("tran", new Tran(this));
            tools.Add("to_do", new To_do(this));
            tools.Add("rename", new ReName(this));
            // 订阅事件
            ((GetPath)tools["getPath"]).PathCopied += OnPathCopied;
        }
        /// <summary>
        /// 事件处理方法，用于更新OutTip标签
        /// </summary>
        /// <param name="message"></param>
        private void OnPathCopied(string message) { OutTip.Text = message; }
        /// <summary>
        /// 工具按钮点击事件处理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Tools_GetPath_Click(object sender, EventArgs e) => ShowToolForm("getPath");
        private void Tools_CaseAbbreviation_Click(object sender, EventArgs e) => ShowToolForm("caseAbbreviation");
        private void Tools_OCR_Click(object sender, EventArgs e) => ShowToolForm("ocr");
        private void Tools_Tran_Click(object sender, EventArgs e) => ShowToolForm("tran");
        private void Tools_To_do_Click(object sender, EventArgs e) => ShowToolForm("to_do");
        private void Tools_ReName_Click(object sender, EventArgs e) => ShowToolForm("rename");
        /// <summary>
        /// 创建工具窗体实例
        /// </summary>
        /// <param name="toolName"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private Form CreateToolForm(string toolName)
        {
            return toolName switch
            {
                "getPath" => new GetPath(this),
                "caseAbbreviation" => new CaseAbbreviation(this),
                "ocr" => new Ocr(this),
                "tran" => new Tran(this),
                "to_do" => new To_do(this),
                "rename" => new ReName(this),
                _ => throw new NotImplementedException($"Tool '{toolName}' not implemented."),
            };
        }
        /// <summary>
        /// 通用方法来显示工具窗体
        /// </summary>
        /// <param name="toolName"></param>
        void ShowToolForm(string toolName)
        {
            if (tools[toolName] == null || tools[toolName].IsDisposed)
            {
                tools[toolName] = CreateToolForm(toolName);
            }
            tools[toolName].Show();
        }

    }
}
