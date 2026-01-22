namespace MyApps
{
    public partial class To_do : Form
    {
        // 声明一个只读字段，用于存储父窗体的引用，可以为null
        private readonly CollectionOfSmallTools? parentForm;
        // 声明一个事件，当路径被复制时触发，事件处理程序接受一个字符串参数，可以为null
        //public event Action<string>? PathCopied;
        public To_do(CollectionOfSmallTools parentForm)
        {
            InitializeComponent();
            this.parentForm = parentForm;// 将传递的父窗体实例赋值给字段，以便在类中使用
        }
        private void To_do_Load(object sender, EventArgs e)
        {
            // 初始化ListView
            ListViewTasks.View = View.Details;
            ListViewTasks.Columns.Add("待办内容", 100);
            ListViewTasks.Columns.Add("创建于", 150);
            ListViewTasks.Columns.Add("状态", 80);

        }
        private void AddTask(string taskId, string creationTime, string status)
        {
            ListViewItem item = new(taskId);
            item.SubItems.Add(creationTime);
            item.SubItems.Add(status);
            ListViewTasks.Items.Add(item);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox2.Text=="") { return; }
            // 添加一些示例数据
            AddTask(textBox2.Text, DateTime.Now.ToString(), "待完成");
            textBox2.Text="";
        }
    }
}
