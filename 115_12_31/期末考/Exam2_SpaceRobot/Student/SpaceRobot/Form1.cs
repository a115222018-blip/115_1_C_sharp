using System;
using System.Windows.Forms;

namespace SpaceRobot
{
    public partial class Form1 : Form
    {
        private int energy = 12;
        private int crystals = 0;
        private bool scannerCharged = false;
        private Random random = new Random();

        private const int Goal = 44;

        public Form1()
        {
            InitializeComponent();
            UpdateStatus();
        }

        private void safeButton_Click(object sender, EventArgs e)
        {
            PlayTurn(1);// 1代表安全路線
        }

        private void challengeButton_Click(object sender, EventArgs e)
        {
            PlayTurn(2);// 2代表挑戰路線
        }

        private void PlayTurn(int route)
        {
            bool wasCharged = scannerCharged;
            int cost = route == 1 ? 2 : wasCharged ? 3 : 4;

            if (energy < cost)
            {
                messageLabel.Text = $"能量不足，無法執行此路線（需要 {cost} 點能量）。";
                return;
            }

            int roll = 0;
            if (route == 2)// 只有挑戰路線才需要擲骰子
            {
                roll = random.Next(1, 7);
            }

            int reward = GetReward(route, wasCharged, roll);// 計算獎勵水晶數量
            ApplyTurn(cost, reward, ref energy, ref crystals);// 更新能量和水晶數量

            if (route == 1)
            {
                scannerCharged = true;// 走安全路線會充能掃描器
                readyPictureBox.Visible = false;// 隱藏準備狀態圖片
                safePictureBox.Visible = true;// 顯示安全路線圖片
                challengePictureBox.Visible = false;//隱藏挑戰路線圖片
                messageLabel.Text = $"走安全路線，消耗 {cost} 點能量，獲得 {reward} 顆水晶。";
            }
            else
            {
                scannerCharged = false;// 走挑戰路線會消耗掃描器能量
                readyPictureBox.Visible = false;   // 隱藏準備狀態圖片
                safePictureBox.Visible = false;    // 隱藏安全路線圖片
                challengePictureBox.Visible = true;// 顯示挑戰路線圖片
                messageLabel.Text = $"挑戰路線擲出 {roll} 點，消耗 {cost} 點能量，獲得 {reward} 顆水晶。";
            }

            UpdateStatus();

            if (crystals >= Goal)
            {
                messageLabel.Text += " 過關！";
                SetRouteButtonsEnabled(false);// 禁用路線按鈕
            }
            else if (energy < 2)
            {
                messageLabel.Text += " 能量不足以再走任何路線，挑戰失敗。";
                SetRouteButtonsEnabled(false);// 禁用路線按鈕
            }
        }

        private int GetReward(int route, bool wasCharged, int roll)// 計算獎勵水晶數量
        {
            if (route == 1)
            {
                return 4;
            }

            int baseReward;

            if (wasCharged)
            {
                baseReward = 18;
            }
            else
            {
                baseReward = 9;
            }
            if (roll <= 2)
            {
                return baseReward - 3;
            }

            if (roll == 6)
            {
                return baseReward + 4;
            }

            return baseReward;
        }

        private void ApplyTurn(int cost, int reward, ref int energy, ref int crystals)// 更新能量和水晶數量
        {
            energy -= cost;
            crystals += reward;
        }

        
        private void UpdateStatus()
        {
            energyLabel.Text = energy.ToString();      //顯示剩餘能量
            crystalsLabel.Text = crystals.ToString();  //顯示已獲得水晶數量
            if (scannerCharged)
            {
                scannerLabel.Text = "掃描器：已充能";
            }
            else
            {
                scannerLabel.Text = "掃描器：未充能";
            }
        }

        private void SetRouteButtonsEnabled(bool enabled)
        {
            safeButton.Enabled = enabled;//啟用或禁用安全路線按鈕
            challengeButton.Enabled = enabled;// 啟用或禁用路線按鈕
        }

        private void restartButton_Click(object sender, EventArgs e)// 重新開始遊戲
        {
            energy = 12;
            crystals = 0;
            scannerCharged = false;// 重置掃描器狀態
            readyPictureBox.Visible = true;// 顯示準備狀態圖片
            safePictureBox.Visible = false;// 隱藏安全路線圖片
            challengePictureBox.Visible = false;// 隱藏挑戰路線圖片
            messageLabel.Text = "請選擇一條路線開始探索。";
            UpdateStatus();
            SetRouteButtonsEnabled(true);// 重新啟用路線按鈕
        }
    }
}
