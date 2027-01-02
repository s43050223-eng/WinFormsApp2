namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        // --- 宣告區：放在 Form1 裡面、所有事件的外面 ---
        int[] seats;                 // 宣告整數陣列 seats，用來存放全班的座號
        Random rand = new Random();  // 宣告並建立 Random 物件 rand，之後隨機洗牌會用到

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        // --- 功能 1：產生座號按鈕（btnCreate） ---
        private void btnCreate_Click(object sender, EventArgs e)
        {
            int n = int.Parse(txtTotal.Text);  // 把文字方塊 txtTotal 的文字轉成整數 n
            seats = new int[n];                // 建立一個長度為 n 的整數陣列 seats
            各組人數和號碼.Items.Clear();      // 先清空 ListBox（各組人數和號碼）裡原本的項目

            for (int i = 0; i < n; i++)        // 用 for 迴圈跑 n 次（索引 i 從 0 到 n-1）
            {
                seats[i] = i + 1;              // 把座號 1 到 n 依序存入陣列（索引 0 放 1 號）
                各組人數和號碼.Items.Add(seats[i] + " 號");  // 把座號加上「 號」顯示在 ListBox 中
            }
        }

        // --- 功能 2 & 功能 3：隨機分組按鈕（btnGroup） ---
        private void btnGroup_Click(object sender, EventArgs e)
        {
            // --- 1. 防呆檢查（對應測試表裡的錯誤輸入） ---
            if (seats == null || seats.Length == 0)  // 如果還沒按「產生座號」，陣列是空的
            {
                MessageBox.Show("請先產生座號！");   // 跳出提示視窗
                return;                              // 提早結束，不往下執行
            }

            int size = int.Parse(txtSize.Text);      // 把每組人數轉成整數 size

            if (size <= 0)                           // 如果每組人數輸入 0 或負數
            {
                MessageBox.Show("每組人數必須大於 0！");  // 跳出提示，避免後面除法當掉
                return;                                   // 提早結束
            }

            if (size > seats.Length)                 // 如果每組人數比全班人數還多
            {
                MessageBox.Show("每組人數不能大於全班人數！");  // 跳出提示
                return;                                         // 提早結束
            }

            // --- 2. 洗牌（把 seats 陣列順序打亂） ---
            for (int i = 0; i < seats.Length; i++)   // 從第一個位置走到最後一個位置
            {
                int j = rand.Next(seats.Length);     // 隨機抽一個索引位置 j（0 到 人數-1）
                int temp = seats[i];                 // 用暫存變數 temp 先記住 seats[i]
                seats[i] = seats[j];                 // 把 seats[j] 的值搬到 seats[i]
                seats[j] = temp;                     // 把 temp 記住的值放回 seats[j]，完成交換
            }

            // --- 3. 分組並顯示在 ListBox ---
            各組人數和號碼.Items.Clear();            // 先清空 ListBox 裡原本的內容

            int groupCount = seats.Length / size;    // 用整數除法算出「完整的組數」
            int remain = seats.Length % size;        // 用餘數算出「除不盡剩下的人數」
            int totalGroups = groupCount;            // 先把總組數設成完整組數

            if (remain > 0)                          // 如果有剩下的人（除不盡）
            {
                totalGroups = groupCount + 1;        // 總組數就多加 1 組（讓剩下的人自成一組）
            }

            for (int g = 0; g < totalGroups; g++)    // 外層迴圈：每一組跑一次
            {
                int start = g * size;                // 這一組在陣列裡的起點索引
                int end = start + size;              // 這一組在陣列裡的終點索引（不包含）

                if (end > seats.Length)              // 如果是最後一組且人數不足，終點會超過陣列長度
                {
                    end = seats.Length;              // 把終點修正成陣列的長度，避免超出範圍當掉
                }

                // 【功能 3】在這一組的索引範圍內，隨機抽一個人當組長
                int leaderIndex = rand.Next(start, end);

                string line = "第 " + (g + 1) + " 組：";  // 先組好開頭文字「第 1 組：」

                for (int k = start; k < end; k++)    // 內層迴圈：把這一組的座號一個一個接上去
                {
                    if (k > start)                   // 如果不是這一組的第一個人
                    {
                        line = line + "、";          // 就在座號前面加上頓號「、」
                    }

                    line = line + seats[k];          // 把座號接到文字後面

                    // 【功能 3】如果有勾選「抽出組長」而且剛好輪到他，就在後面加上「（組長）」
                    if (chkLeader.Checked && k == leaderIndex)
                    {
                        line = line + "（組長）";
                    }
                }

                各組人數和號碼.Items.Add(line);      // 把組好的這一整行加入 ListBox 顯示
            }
        }

        private void chkLeader_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txtTotal_TextChanged(object sender, EventArgs e)
        {

        }
    }
}