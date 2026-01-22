namespace MyApps
{
    public partial class ReName : Form
    {
        // 声明一个只读字段，用于存储父窗体的引用，可以为null
        private readonly CollectionOfSmallTools? parentForm;
        public ReName(CollectionOfSmallTools parentForm)
        {
            InitializeComponent();
            this.parentForm = parentForm;// 将传递的父窗体实例赋值给字段，以便在类中使用
        }

        private void ReName_Load(object sender, EventArgs e)
        {

        }
    }
}
