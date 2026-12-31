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
            PlayTurn(1);
        }

        private void challengeButton_Click(object sender, EventArgs e)
        {
            PlayTurn(2);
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
            if (route == 2)
            {
                roll = random.Next(1, 7);
            }

            int reward = GetReward(route, wasCharged, roll);
            ApplyTurn(cost, reward, ref energy, ref crystals);

            if (route == 1)
            {
                scannerCharged = true;
                readyPictureBox.Visible = false;
                safePictureBox.Visible = true;
                challengePictureBox.Visible = false;
                messageLabel.Text = $"走安全路線，消耗 {cost} 點能量，獲得 {reward} 顆水晶。";
            }
            else
            {
                scannerCharged = false;
                readyPictureBox.Visible = false;
                safePictureBox.Visible = false;
                challengePictureBox.Visible = true;
                messageLabel.Text = $"挑戰路線擲出 {roll} 點，消耗 {cost} 點能量，獲得 {reward} 顆水晶。";
            }

            UpdateStatus();

            if (crystals >= Goal)
            {
                messageLabel.Text += " 過關！";
                SetRouteButtonsEnabled(false);
            }
            else if (energy < 2)
            {
                messageLabel.Text += " 能量不足以再走任何路線，挑戰失敗。";
                SetRouteButtonsEnabled(false);
            }
        }

        private int GetReward(int route, bool wasCharged, int roll)
        {
            if (route == 1)
            {
                return 4;
            }

            int baseReward = wasCharged ? 18 : 9;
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

        private void ApplyTurn(int cost, int reward, ref int energy, ref int crystals)
        {
            energy -= cost;
            crystals += reward;
        }

        // 專案提供這個方法來顯示目前的能量、水晶及掃描器狀態。
        private void UpdateStatus()
        {
            energyLabel.Text = energy.ToString();
            crystalsLabel.Text = crystals.ToString();
            if (scannerCharged)
            {
                scannerLabel.Text = "掃描器：已充能";
            }
            else
            {
                scannerLabel.Text = "掃描器：未充能";
            }
        }

        // 專案提供這個方法來切換兩個路線按鈕的可用狀態。
        private void SetRouteButtonsEnabled(bool enabled)
        {
            safeButton.Enabled = enabled;
            challengeButton.Enabled = enabled;
        }

        private void restartButton_Click(object sender, EventArgs e)
        {
            energy = 12;
            crystals = 0;
            scannerCharged = false;
            readyPictureBox.Visible = true;
            safePictureBox.Visible = false;
            challengePictureBox.Visible = false;
            messageLabel.Text = "請選擇一條路線開始探索。";
            UpdateStatus();
            SetRouteButtonsEnabled(true);
        }
    }
}
