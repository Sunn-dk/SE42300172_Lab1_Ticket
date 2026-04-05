using System;
using System.Drawing;
using System.Windows.Forms;
// Đảm bảo bạn đã có thư mục Controllers và class TicketController nhé
using TVM_System.Controllers;

namespace WindowsFormsApp1
{
    // ĐÃ SỬA: Tên class phải là Form1
    public partial class Form1 : Form
    {
        private TicketController _controller;
        private int _timeLeft;
        private Guid _currentTransactionId;

        public Form1()
        {
            InitializeComponent();
            _controller = new TicketController();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var stations = _controller.GetStations();

            cmbFrom.DataSource = new BindingSource(stations, null);
            cmbFrom.DisplayMember = "StationName";
            cmbFrom.ValueMember = "StationID";

            cmbTo.DataSource = new BindingSource(stations, null);
            cmbTo.DisplayMember = "StationName";
            cmbTo.ValueMember = "StationID";

            lblTimer.Visible = false;
        }

        private void cmbTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedValue is int depID && cmbTo.SelectedValue is int destID)
            {
                decimal price = _controller.CalculateFare(depID, destID);
                lblPrice.Text = $"{price:#,##0} VNĐ";
            }
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            string priceText = lblPrice.Text.Replace(" VNĐ", "").Replace(",", "");
            if (decimal.TryParse(priceText, out decimal amount) && amount > 0)
            {
                _currentTransactionId = _controller.CreateTransaction(amount, "Ví Điện Tử QR");

                picQRCode.Visible = true;
                btnPay.Enabled = false;

                _timeLeft = 15;
                lblTimer.Text = $"Chờ thanh toán: {_timeLeft}s";
                lblTimer.Visible = true;
                lblTimer.ForeColor = Color.Red;
                timerTimeout.Start();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn tuyến đường hợp lệ!");
            }
        }

        private void timerTimeout_Tick(object sender, EventArgs e)
        {
            _timeLeft--;
            lblTimer.Text = $"Chờ thanh toán: {_timeLeft}s";

            if (_timeLeft <= 0)
            {
                timerTimeout.Stop();
                picQRCode.Visible = false;
                lblTimer.Text = "Hết giờ (Timeout)";
                btnPay.Enabled = true;

                _controller.UpdateTransactionStatus(_currentTransactionId, "Timeout", "Quá 15 giây không thanh toán");

                MessageBox.Show("Giao dịch đã bị huỷ vì quá 15 giây không nhận được thanh toán từ Ví điện tử.", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                lblPrice.Text = "0 VNĐ";
            }
        }

        private void cmbTo_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}