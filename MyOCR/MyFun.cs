namespace MyApps.MyOCR
{
    public partial class RegionSelectorForm : Form
    {
        private Point _startPoint;
        private Rectangle _selectedRect;
        private bool _isDrawing = false;
        public Rectangle SelectedRegion => _selectedRect;

        public RegionSelectorForm()
        {
            // 设置全屏半透明背景  
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            TopMost = true;
            Opacity = 0.2;
            DoubleBuffered = true; // 防止绘图闪烁
        }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _startPoint = e.Location;
                _isDrawing = true;
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (_isDrawing)
            {
                // 计算选区范围  
                int x = Math.Min(_startPoint.X, e.X);
                int y = Math.Min(_startPoint.Y, e.Y);
                int width = Math.Abs(e.X - _startPoint.X);
                int height = Math.Abs(e.Y - _startPoint.Y);
                _selectedRect = new Rectangle(x, y, width, height);

                // 强制重绘窗体  
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && _selectedRect.Width > 0 && _selectedRect.Height > 0)
            {
                _isDrawing = false;
                DialogResult = DialogResult.OK;
                Close();
            }
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (_isDrawing)
            {
                // 绘制半透明选区框  
                using Pen pen = new(Color.Red, 2);
                using SolidBrush brush = new(Color.FromArgb(50, 255, 0, 0));
                e.Graphics.DrawRectangle(pen, _selectedRect);
                e.Graphics.FillRectangle(brush, _selectedRect);
            }
        }

        // 按ESC键取消选区  
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
            base.OnKeyDown(e);
        }
    }
}
