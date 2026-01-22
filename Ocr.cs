using MyApps.MyOCR;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using Sdcb.PaddleInference;
using Sdcb.PaddleOCR;
using Sdcb.PaddleOCR.Models;
using Sdcb.PaddleOCR.Models.Local;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using Point = OpenCvSharp.Point;

namespace MyApps
{
    public partial class Ocr : Form
    {
        // 声明一个只读字段，用于存储父窗体的引用，可以为null
        private readonly CollectionOfSmallTools? parentForm;
        [LibraryImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static partial bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

        private FullOcrModel model = LocalFullModels.ChineseV3;
        // 定义模型名称与枚举的映射（Key 为小写形式）

        public readonly Dictionary<string, FullOcrModel> modelMap =
            new(StringComparer.OrdinalIgnoreCase)
            {
                // 模型名称统一为小写（键不区分大小写）
                { "ChineseV3", LocalFullModels.ChineseV3 },
                { "EnglishV3", LocalFullModels.EnglishV3 },
                { "JapanV3", LocalFullModels.JapanV3 },
                { "KoreanV3", LocalFullModels.KoreanV3 },
                { "TraditionalChineseV3", LocalFullModels.TraditionalChineseV3 },
                { "ArabicV3", LocalFullModels.ArabicV3 },
                { "CyrillicV3", LocalFullModels.CyrillicV3 },
                { "DevanagariV3", LocalFullModels.DevanagariV3 },
                { "KannadaV3", LocalFullModels.KannadaV3 },
                { "LatinV3", LocalFullModels.LatinV3 },
                { "TeluguV3", LocalFullModels.TeluguV3 },
                { "TamilV3", LocalFullModels.TamilV3 },
                { "ChineseV4", LocalFullModels.ChineseV4 },
                { "EnglishV4", LocalFullModels.EnglishV4 },
                { "JapanV4", LocalFullModels.JapanV4 },
                { "KoreanV4", LocalFullModels.KoreanV4 },
                { "ArabicV4", LocalFullModels.ArabicV4 },
                { "DevanagariV4", LocalFullModels.DevanagariV4 },
                { "KannadaV4", LocalFullModels.KannadaV4},
                { "TeluguV4", LocalFullModels.TeluguV4 },
                { "TamilV4", LocalFullModels.TamilV4 }
            };
        string selectedPicture = "";
        private Mat? processedMat = null; // 存储处理后的图像矩阵
        private readonly List<(Rect Rect, int Index)> ocrRegions = []; // 存储识别区域坐标与序号
        /// <summary>
        /// GetPath类的构造函数
        /// </summary>
        /// <param name="parentForm">传递的父窗体实例，用于在需要时与父窗体交互</param>
        public Ocr(CollectionOfSmallTools parentForm)
        {
            InitializeComponent();
            // 设置父窗体引用，需要进行类型转换
            this.parentForm = parentForm;
            Dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.True;// 可换行
            Dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells; // 性能优化
            Dgv.DefaultCellStyle.SelectionBackColor = Color.LightBlue; // 选中行高亮
            // 初始化列
            Dgv.Columns.Clear();
            Dgv.Columns.Add("colIndex", "序号");
            Dgv.Columns.Add("colText", "识别内容");
            // 遍历所有列，禁止排序  
            for (int i = 0; i < Dgv.Columns.Count; i++)
            {
                Dgv.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            LoadOcrModels();
        }
        /// <summary>
        /// 加载识别模型
        /// </summary>
        private void LoadOcrModels()
        {
            OCRModel.Items.Clear();
            // 添加原始键或格式化后的名称
            var displayNames = modelMap.Keys.ToArray();
            OCRModel.Items.AddRange(displayNames);
            OCRModel.SelectedIndex = 0;
        }
        /// <summary>
        /// 选择OCR模型
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OCRModel_SelectedIndexChanged(object sender, EventArgs e)
        {
            string ocrmodel = OCRModel.Text;
            OCRTip.Text=$"选择了模型{ocrmodel}";
            if (modelMap.TryGetValue(ocrmodel, out FullOcrModel? selectedModel))
            {
                model = selectedModel;
            }
            else
            {
                model = LocalFullModels.ChineseV3;
                OCRTip.Text=$"未识别的模型: {ocrmodel}，已重置为默认值 ChineseV3。";
            }
        }
        /// <summary>
        /// 点击按钮-选择图片
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SelectImg_Click(object sender, EventArgs e)
        {
            using OpenFileDialog openFileDialog = new()
            {
                Filter = "Image Files(*.BMP;*.JPG;*.GIF;*.PNG)|*.BMP;*.JPG;*.GIF;*.PNG|All files (*.*)|*.*",
                FilterIndex = 1,
                Multiselect = false
            };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                selectedPicture = openFileDialog.FileName;
                using Mat src = Cv2.ImRead(selectedPicture);
                Img.Image = src.ToBitmap(); // 直接显示原始图片
                Dgv.CellMouseMove -=Dgv_CellMouseMove;
            }
            else
            {
                OCRTip.Text=$"未选择图片！";
            }
        }
        /// <summary>
        /// 点击按钮-截图-快捷键：Alt+X
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ScreenCapture_Click(object? sender, EventArgs? e)
        {
            // 最小化当前窗体  
            this.WindowState = FormWindowState.Minimized;
            Application.DoEvents(); // 立即刷新窗体状态
            try
            {
                // 创建区域选择窗体（需自定义实现）  
                using var regionSelector = new RegionSelectorForm();
                if (regionSelector.ShowDialog() == DialogResult.OK)
                {
                    // 获取用户选择的区域  
                    Rectangle selectedRegion = regionSelector.SelectedRegion;
                    // 创建位图并截图  
                    using Bitmap screenshot = new(selectedRegion.Width, selectedRegion.Height);
                    using (Graphics g = Graphics.FromImage(screenshot))
                    {
                        g.CopyFromScreen(selectedRegion.X, selectedRegion.Y, 0, 0, selectedRegion.Size);
                    }
                    // 更新PictureBox显示  
                    Img.Image?.Dispose();
                    Img.Image = (Bitmap)screenshot.Clone();
                    Img.SizeMode = PictureBoxSizeMode.Zoom;
                    // 保存到临时路径  
                    string tempDir = Path.Combine(Path.GetTempPath(), "Screenshots");
                    Directory.CreateDirectory(tempDir);
                    string tempFile = Path.Combine(tempDir, $"screenshot_{Guid.NewGuid()}.png");
                    screenshot.Save(tempFile, ImageFormat.Png);
                    selectedPicture = tempFile;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"操作失败: {ex.Message}");
            }
            finally
            {
                // 恢复窗体状态  
                this.WindowState = FormWindowState.Normal;
            }
        }
        /// <summary>
        /// 点击按钮-识别
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void OCRImg_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedPicture))
            {
                OCRTip.Text = "请先选择图片！";
                OCRTip.ForeColor = Color.Red;
                return;
            }
            OCRTip.ForeColor = Color.Black;
            Mat src = Cv2.ImRead(selectedPicture);
            processedMat = src.Clone();
            ocrRegions.Clear();
            var stopwatch = Stopwatch.StartNew();
            PaddleOcrResult? result = null;
            OCRTip.Text = $"(ง •_•)ง 正在努力识别中......";
            // 异步执行OCR
            await Task.Run(() =>
            {
                using PaddleOcrAll ocr = new(model, PaddleDevice.Mkldnn());
                ocr.AllowRotateDetection = true;
                ocr.Enable180Classification = false;
                result = ocr.Run(src);
            });
            Dgv.Rows.Clear();
            // 处理结果
            if (result != null)
            {
                int index = 1;
                foreach (var region in result.Regions)
                {
                    Rect rect = region.Rect.BoundingRect();
                    Cv2.Rectangle(processedMat, rect, new Scalar(0, 0, 255), 1);
                    ocrRegions.Add((rect, index));
                    Dgv.Rows.Add(index, region.Text);
                    index++;
                }
            }
            Img.Image = processedMat.ToBitmap();
            stopwatch.Stop();
            TimeSpan ts = stopwatch.Elapsed;
            string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}", ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);
            OCRTip.Text =$"识别完成啦   ~~`(*>﹏<*)′~~  (用时: {elapsedTime})";
            Dgv.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Dgv.CellMouseMove +=Dgv_CellMouseMove;
        }
        protected override void OnLoad(EventArgs e)
        {
            RegisterHotKey(this.Handle, 1, 0x0001 /*ALT*/, (int)Keys.X); // 注册Alt+X
            base.OnLoad(e);
        }
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0312)
            {
                ScreenCapture_Click(null, null);
            }
            base.WndProc(ref m);
        }
        /// <summary>
        /// 获得鼠标位置
        /// </summary>
        /// <param name="mousePos"></param>
        /// <returns></returns>
        private Point TranslateMousePosition(Point mousePos)
        {
            if (Img.Image == null) return new Point(0, 0); // 返回一个新的点代替 Point.Empty
            // 计算缩放比例（适应 PictureBox 的 SizeMode=Zoom 模式）
            float scaleX = (float)Img.Image.Width / Img.Width;
            float scaleY = (float)Img.Image.Height / Img.Height;
            return new Point(
                (int)(mousePos.X * scaleX),
                (int)(mousePos.Y * scaleY)
            );
        }
        /// <summary>
        /// 鼠标在图片移动-高亮对应行
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Img_MouseMove(object sender, MouseEventArgs e)
        {
            if (processedMat == null) return;

            Point imagePos = TranslateMousePosition(new Point(e.X, e.Y));
            bool found = false;

            using Mat displayMat = processedMat.Clone();

            foreach (var (rect, index) in ocrRegions)
            {
                if (rect.Contains(imagePos))
                {
                    // 高亮 DataGridView 行
                    Dgv.ClearSelection();
                    Dgv.Rows[index - 1].DefaultCellStyle.BackColor = Color.LightBlue;
                    // 绘制蓝色框
                    Cv2.Rectangle(displayMat, rect, new Scalar(232, 162, 0), //蓝-绿-红
                        2); // 加粗
                    // 添加序号
                    Cv2.PutText(
                        displayMat,
                        index.ToString(),
                        new Point(rect.X, rect.Y + 15),
                        HersheyFonts.HersheySimplex,
                        0.6,
                        new Scalar(0, 0, 255), //蓝-绿-红
                        2);
                    found = true;
                    break;
                }
            }
            // 更新图片显示
            Img.Image = displayMat.ToBitmap();
            // 离开区域时恢复 DataGridView 颜色
            if (!found)
            {
                foreach (DataGridViewRow row in Dgv.Rows)
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                }
            }
        }

        /// <summary>
        /// 鼠标移动到识别内容列时-高亮图片对应框
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Dgv_CellMouseMove(object? sender, DataGridViewCellMouseEventArgs e)
        {
            // 检查是否在第二列且不在列头上
            if (e.ColumnIndex == 1 && e.RowIndex >= 0 && processedMat != null)
            {
                using Mat displayMat = processedMat.Clone(); // 克隆避免污染原图
                int selectedIndex = (int)Dgv.Rows[e.RowIndex].Cells["colIndex"].Value;
                var region = ocrRegions.FirstOrDefault(r => r.Index == selectedIndex);
                if (region.Rect.Width > 0 && region.Rect.Height > 0)
                {
                    // 绘制高亮框
                    Cv2.Rectangle(displayMat, region.Rect,
                        new Scalar(232, 162, 0), //蓝-绿-红
                        2); // 加粗
                    // 动态添加序号文本
                    Point textPos = new(region.Rect.X, region.Rect.Y + 5);
                    //设置序号
                    Cv2.PutText(displayMat,
                        region.Index.ToString(),
                        textPos,
                        HersheyFonts.HersheySimplex,
                        0.6,
                        new Scalar(0, 0, 255), //蓝-绿-红
                        2); // 
                }
                Img.Image = displayMat.ToBitmap(); // 更新显示
            }
        }
    }
}
