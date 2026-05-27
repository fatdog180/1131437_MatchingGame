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

        int timeLeft = 60;

        // 記錄玩家點擊的標籤
        Label firstClicked = null;
        Label secondClicked = null;
        public Form1()
        {
            InitializeComponent();
            // 呼叫設定雙重緩衝的方法，消除 TableLayoutPanel 的閃爍
            EnableDoubleBuffering(tableLayoutPanel1);
            AssignIconsToSquares();

            // 【新增這行】將音量調小
            bgmPlayer.Volume = 0.2;
            bgmPlayer.Open(new Uri("Green Greens - Kirby Super Star OST.mp3", UriKind.Relative));
            bgmPlayer.Play();
        }

        // 定義一個方法來透過「反射」開啟隱藏的 DoubleBuffered 屬性
        private void EnableDoubleBuffering(Control control)
        {
            typeof(Control).InvokeMember("DoubleBuffered",
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                null, control, new object[] { true });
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
            // 檢查每一個格子裡的標籤
            foreach (Control control in tableLayoutPanel1.Controls)
            {
                Label iconLabel = control as Label;
                if (iconLabel != null)
                {
                    // 如果還有任何一個標籤的 前景色 等於 背景色 (代表還是蓋著的)
                    // 就直接 return 結束這個方法，代表還沒過關
                    if (iconLabel.ForeColor == iconLabel.BackColor)
                        return;
                }
            }

            // 如果迴圈順利跑完都沒有 return，代表所有牌都翻開了！

            // 【新增這行】：停止背景音樂
            bgmPlayer.Stop();
            gameTimer.Stop(); // 順便把倒數計時器也停下來，免得過關了還在倒數

            // 播放過關音效 (這裡的 win_sound 請替換成你在資源檔裡的名稱)
            System.Media.SoundPlayer player = new System.Media.SoundPlayer(Properties.Resources.win_sound);
            player.Play();

            // 跳出過關訊息
            MessageBox.Show("恭喜你！找出了所有的配對！", "遊戲結束");

            // 過關後關閉遊戲 (或者你也可以嘗試寫一個重製遊戲的邏輯)
            Close();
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
