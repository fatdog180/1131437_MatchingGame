using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Reflection;// 記得加上這一行來使用反射

namespace MatchingGame
{
    public partial class Form1 : Form
    {

        System.Windows.Media.MediaPlayer bgmPlayer = new System.Windows.Media.MediaPlayer();

        // 使用 Webdings 字型的字元，這些字元會顯示為圖形（例如腳踏車、蜘蛛等）
        // 這裡準備了 8 對，共 16 個字元
        List<string> icons = new List<string>()
        { 
            "!", "!", "N", "N", ",", ",", "k", "k",
            "b", "b", "v", "v", "w", "w", "z", "z"
        };

        // 新增這兩個變數來控制關卡
        int currentLevel = 1; // 目前關卡
        int maxLevel = 3;     // 總關卡數

        int timeLeft;         // 移除原本的 "= 60"，改由程式動態給予

        // 記錄玩家點擊的標籤
        Label firstClicked = null;
        Label secondClicked = null;
        public Form1()
        {
            InitializeComponent();
            // 呼叫設定雙重緩衝的方法，消除 TableLayoutPanel 的閃爍
            EnableDoubleBuffering(tableLayoutPanel1);
            SetupNextLevel();

            // 【新增這行】將音量調小
            bgmPlayer.Volume = 0.2;
            bgmPlayer.Open(new Uri("Green Greens - Kirby Super Star OST.mp3", UriKind.Relative));
            bgmPlayer.MediaEnded += (sender, e) =>
            {
                bgmPlayer.Stop();
                bgmPlayer.Play();
            };
            bgmPlayer.Play();
        }

        // 定義一個方法來透過「反射」開啟隱藏的 DoubleBuffered 屬性
        private void EnableDoubleBuffering(Control control)
        {
            typeof(Control).InvokeMember("DoubleBuffered",
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                null, control, new object[] { true });
        }

        private void SetupNextLevel()
        {
            // 依據目前關卡設定挑戰時間 (難度遞增)
            if (currentLevel == 1) timeLeft = 60;
            else if (currentLevel == 2) timeLeft = 45;
            else if (currentLevel == 3) timeLeft = 30;

            lblTime.Text = "剩餘時間: " + timeLeft + " 秒";

            bgmPlayer.Stop();
            bgmPlayer.Play();

            // 1. 將所有卡牌重新蓋上 (恢復藍色背景與隱藏前景色)
            foreach (Control control in tableLayoutPanel1.Controls)
            {
                Label iconLabel = control as Label;
                if (iconLabel != null)
                {
                    iconLabel.BackColor = Color.CornflowerBlue;
                    iconLabel.ForeColor = iconLabel.BackColor; // 讓字體顏色等於背景色以隱藏圖案
                }
            }

            // 2. 清除點擊狀態
            firstClicked = null;
            secondClicked = null;

            // 3. 重新洗牌並分發圖案
            AssignIconsToSquares();

            // (注意：你的 AssignIconsToSquares() 裡面如果原本就有 gameTimer.Start()，這裡就不需要再寫一次；如果沒有，請在這裡補上 gameTimer.Start();)
        }

        private void AssignIconsToSquares()
        {
            Random random = new Random();

            // 實作 Fisher-Yates 洗牌演算法 (O(N) 時間複雜度)
            int n = icons.Count;
            while (n > 1)
            {
                n--;
                int k = random.Next(n + 1); // 隨機挑選一個位置
                                            // 交換位置 k 與 n 的元素
                string value = icons[k];
                icons[k] = icons[n];
                icons[n] = value;
            }

            // 將洗牌後的圖案分發給每一個 Label
            int index = 0;
            foreach (Control control in tableLayoutPanel1.Controls)
            {
                Label iconLabel = control as Label;
                if (iconLabel != null)
                {
                    iconLabel.Text = icons[index]; // 設定隱藏的圖案
                    index++;
                }
            }

            gameTimer.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // 停止計時器
            timer1.Stop();

            // 把兩張牌蓋回去 (將前景色改回跟背景色一樣)
            // 蓋回第一張
            firstClicked.BackColor = Color.CornflowerBlue;
            firstClicked.ForeColor = firstClicked.BackColor;
            // 蓋回第二張
            secondClicked.BackColor = Color.CornflowerBlue;
            secondClicked.ForeColor = secondClicked.BackColor;

            // 重置狀態，準備迎接下一次翻牌
            firstClicked = null;
            secondClicked = null;
        }

        private void label_Click(object sender, EventArgs e)
        {
            // 【防禦性程式設計】如果計時器還在跑(正在等待蓋牌)，忽略所有新的點擊
            if (timer1.Enabled == true)
                return;

            Label clickedLabel = sender as Label;

            if (clickedLabel != null)
            {
                // 如果這個標籤已經是翻開的狀態 (前景色是黑色)，則忽略點擊
                if (clickedLabel.ForeColor == Color.Black)
                    return;

                // 【狀態 1：第一次翻牌】
                if (firstClicked == null)
                {
                    firstClicked = clickedLabel;
                    firstClicked.BackColor = Color.White; // 翻開的背景色
                    firstClicked.ForeColor = Color.Black; // 顯示圖案 (假設你想要的圖案顏色是黑色)
                    return;
                }

                // 【狀態 2：第二次翻牌】
                secondClicked = clickedLabel;
                secondClicked.BackColor = Color.White; // 翻開的背景色
                secondClicked.ForeColor = Color.Black; // 顯示第二張圖案

                // 檢查是否配對成功
                if (firstClicked.Text == secondClicked.Text)
                {

                    // 播放配對成功的音效 (match_sound 請替換成你在資源檔裡的名稱)
                    System.Media.SoundPlayer player = new System.Media.SoundPlayer(Properties.Resources.match_success);
                    player.Play();

                    // 配對成功：狀態重置，但不需要蓋牌
                    firstClicked = null;
                    secondClicked = null;

                    // 檢查是否 16 張牌都翻開了 (是否過關)
                    CheckForWinner();

                    return;
                }

                // --- 新增配對失敗的音效 ---
                // (注意：確認資源檔裡的名稱是否為 match_fail)
                System.Media.SoundPlayer failPlayer = new System.Media.SoundPlayer(Properties.Resources.match_fail);
                failPlayer.Play();

                // 配對失敗：啟動計時器，準備蓋牌
                timer1.Start();
            }
        }

        private void CheckForWinner()
        {
            // 檢查每一個格子裡的標籤，看是否還有蓋著的牌
            foreach (Control control in tableLayoutPanel1.Controls)
            {
                Label iconLabel = control as Label;
                if (iconLabel != null)
                {
                    // 若前景色等於背景色，代表還有牌沒翻開，直接 return 繼續遊戲
                    if (iconLabel.ForeColor == iconLabel.BackColor)
                        return;
                }
            }

            // --- 執行到這裡，代表這關的 16 張牌都配對成功了 ---

            gameTimer.Stop(); // 先暫停計時器

            if (currentLevel < maxLevel)
            {
                // 【情況 A：完成當前關卡，準備進入下一關】
                System.Media.SoundPlayer player = new System.Media.SoundPlayer(Properties.Resources.win_sound);
                player.Play(); // 可以播放過關音效

                MessageBox.Show($"恭喜通過第 {currentLevel} 關！\n準備好迎接下一關了嗎？", "進入下一關");

                currentLevel++;       // 關卡 +1
                SetupNextLevel();     // 重置牌面與時間，開始下一關
            }
            else
            {
                // 【情況 B：完成第 3 關，真正通關！】
                bgmPlayer.Stop(); // 關閉背景音樂

                // 播放最終通關音效 (這裡也可以另外準備一個超級破關的音效)
                System.Media.SoundPlayer player = new System.Media.SoundPlayer(Properties.Resources.win_sound);
                player.Play();

                MessageBox.Show("太神啦！你成功突破了所有關卡！", "完全通關");
                Close(); // 關閉遊戲
            }
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            timeLeft--;
            lblTime.Text = "剩餘時間: " + timeLeft + " 秒";

            // 觸發「時間快到了」音效 (剩餘 10 秒時)
            if (timeLeft == 10)
            {
                System.Media.SoundPlayer player = new System.Media.SoundPlayer(Properties.Resources.Time_is_almost_up);
                player.Play();
            }

            // 觸發 Game Over (時間歸零)
            if (timeLeft <= 0)
            {
                gameTimer.Stop(); // 停止倒數

                // 【新增這行】：停止背景音樂
                bgmPlayer.Stop();

                // 播放失敗音效
                System.Media.SoundPlayer player = new System.Media.SoundPlayer(Properties.Resources.GAMEOVER);
                player.Play();

                MessageBox.Show("時間到！挑戰失敗！", "Game Over");

                // 鎖定所有卡牌不讓玩家繼續點
                tableLayoutPanel1.Enabled = false;
            }
        }
    }
}
