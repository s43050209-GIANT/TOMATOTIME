namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        // 宣告變數，用來登記總秒數（一開始 25 分鐘 = 1500 秒）
        int totalSeconds = 1500;
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // 停止計時（totalSeconds 停在目前的秒數）
            timer1.Stop();

            // 顯示已暫停
            label2.Text = "已暫停";
            this.BackColor = Color.Red;//暫停顏色改變
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // 剩下的總秒數減 1 秒
            totalSeconds = totalSeconds - 1;

            // 用整數除法算出「分鐘」（例如 1499 / 60 = 24）
            int min = totalSeconds / 60;

            // 用餘數算出「秒」（例如 1499 % 60 = 59）
            int sec = totalSeconds % 60;

            // 把分鐘數字轉成文字，方便後面補零
            string minText = min.ToString();

            // 把秒數數字轉成文字，方便後面補零
            string secText = sec.ToString();

            // 如果分鐘小於 10，就在文字前面補一個 "0"
            if (min < 10)
            {
                minText = "0" + minText;
            }

            // 如果秒數小於 10，就在文字前面補一個 "0"
            if (sec < 10)
            {
                secText = "0" + secText;
            }

            // 把「分:秒」組合起來顯示在 label2 上
            label2.Text = minText + ":" + secText;

            // 如果倒數到 0 秒（或小於 0）
            if (totalSeconds <= 0)
            {
                // 停止計時器
                timer1.Stop();

                // 在 lblMsg 顯示時間到的提醒文字
                label2.Text = "時間到，休息一下！";
            }
            // 如果倒數到 0 秒（或小於 0）

            if (totalSeconds <= 0)
            {
                // 停止計時器
                timer1.Stop();

                // 判斷使用者有沒有勾選「時間到自動關機」
                if (checkBox1.Checked == true)
                {
                    // 呼叫 Windows 指令，設定 60 秒後關機（/s 是關機，/t 60 是等 60 秒）
                    System.Diagnostics.Process.Start("shutdown", "/s /t 60");

                    // 顯示倒數關機提示
                    label2.Text = "時間到！60 秒後即將關機";
                }
                else
                {
                    // 沒有勾選的話，就顯示原本的休息提示
                    label2.Text = "時間到，休息一下！";
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            // 停止計時器
            timer1.Stop();

            // 把剩下的總秒數重設回 25 分鐘（1500 秒）
            totalSeconds = 1500;

            // 畫面恢復顯示 25:00（如果你顯示時間的是 label1，這裡就改 label1）
            label2.Text = "25:00";
            this.BackColor = SystemColors.Control;//背景顏色重新恢復
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 清空訊息欄原本的文字
            label2.Text = "";

            // 啟動計時器（使用你目前的名稱 timer1）
            timer1.Start();
            this.BackColor = SystemColors.Control;//背景顏色重新恢復
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // 呼叫 Windows 指令取消關機（/a 是中止關機）
            System.Diagnostics.Process.Start("shutdown", "/a");

            // 顯示已取消的訊息
            label2.Text = "已取消自動關機";
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
