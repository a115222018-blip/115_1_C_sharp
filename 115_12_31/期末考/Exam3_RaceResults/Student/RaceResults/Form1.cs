using System;
using System;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace RaceResults
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private readonly int[] results = new int[30];
        private int count;
        private int invalidCount;
        private bool hasUnreadData;

        private void openButton_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            int[] newResults = new int[results.Length];
            int newCount = 0;
            int newInvalidCount = 0;
            bool newHasUnreadData = false;
            StreamReader reader = null;

            try
            {
                reader = File.OpenText(openFileDialog.FileName);
                while (newCount < newResults.Length && !reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    int seconds;

                    if (!string.IsNullOrWhiteSpace(line)
                        && int.TryParse(line, out seconds)
                        && seconds >= 600
                        && seconds <= 7200)
                    {
                        newResults[newCount] = seconds;
                        newCount++;
                    }
                    else
                    {
                        newInvalidCount++;
                    }
                }

                if (newCount == newResults.Length && !reader.EndOfStream)
                {
                    newHasUnreadData = true;
                }

                reader.Close();
                reader = null;

                Array.Copy(newResults, results, newResults.Length);
                count = newCount;
                invalidCount = newInvalidCount;
                hasUnreadData = newHasUnreadData;
                ResetDisplay();

                for (int i = 0; i < count; i++)
                {
                    resultsListBox.Items.Add(results[i]);
                }

                validCountLabel.Text = count.ToString();
                invalidCountLabel.Text = invalidCount.ToString();

                if (count == 0)
                {
                    statusLabel.Text = "沒有有效的成績資料。";
                    return;
                }

                int fastest = results[0];
                int slowest = results[0];
                int total = 0;
                int qualified = 0;

                for (int i = 0; i < count; i++)
                {
                    if (results[i] < fastest)
                    {
                        fastest = results[i];
                    }

                    if (results[i] > slowest)
                    {
                        slowest = results[i];
                    }

                    total += results[i];
                    if (results[i] <= 1800)
                    {
                        qualified++;
                    }
                }

                fastestLabel.Text = fastest.ToString();
                slowestLabel.Text = slowest.ToString();
                averageLabel.Text = ((double)total / count).ToString("F2", CultureInfo.InvariantCulture);
                qualifiedLabel.Text = qualified.ToString();
                statusLabel.Text = hasUnreadData
                    ? "已讀取 30 筆有效成績，檔案仍有未讀資料。"
                    : "成績檔讀取完成。";
                SetExportAvailable(true);
            }
            catch (Exception ex)
            {
                CloseAfterError(reader);
                MessageBox.Show("讀取檔案失敗：" + ex.Message, "讀取錯誤",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (saveFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            StreamWriter writer = null;
            try
            {
                int fastest = results[0];
                int slowest = results[0];
                int total = 0;
                int qualified = 0;

                for (int i = 0; i < count; i++)
                {
                    if (results[i] < fastest)
                    {
                        fastest = results[i];
                    }

                    if (results[i] > slowest)
                    {
                        slowest = results[i];
                    }

                    total += results[i];
                    if (results[i] <= 1800)
                    {
                        qualified++;
                    }
                }

                writer = File.CreateText(saveFileDialog.FileName);
                writer.WriteLine("校園路跑成績報表");
                writer.WriteLine("有效筆數：" + count);
                writer.WriteLine("無效筆數：" + invalidCount);
                writer.WriteLine("尚有未讀資料：" + (hasUnreadData ? "是" : "否"));
                writer.WriteLine("最快完賽秒數：" + fastest);
                writer.WriteLine("最慢完賽秒數：" + slowest);
                writer.WriteLine("平均完賽秒數：" + ((double)total / count).ToString("F2", CultureInfo.InvariantCulture));
                writer.WriteLine("30 分鐘內完賽人數：" + qualified);
                writer.WriteLine();
                writer.WriteLine("序號,完賽秒數,達標狀態");

                for (int i = 0; i < count; i++)
                {
                    writer.WriteLine((i + 1) + "," + results[i] + "," +
                        (results[i] <= 1800 ? "達標" : "未達標"));
                }

                writer.Close();
                writer = null;
                statusLabel.Text = "報表儲存完成。";
            }
            catch (Exception ex)
            {
                CloseAfterError(writer);
                MessageBox.Show("儲存報表失敗：" + ex.Message, "儲存錯誤",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 已提供，供讀取新檔案時重設畫面。
        private void ResetDisplay()
        {
            resultsListBox.Items.Clear();
            validCountLabel.Text = "—";
            invalidCountLabel.Text = "—";
            fastestLabel.Text = "—";
            slowestLabel.Text = "—";
            averageLabel.Text = "—";
            qualifiedLabel.Text = "—";
            statusLabel.Text = "";
            SetExportAvailable(false);
        }

        // 已提供，供有效筆數改變後切換儲存按鈕的狀態。
        private void SetExportAvailable(bool available)
        {
            saveButton.Enabled = available;
        }

        // 已提供。讀寫途中發生例外時，可呼叫本方法收尾。
        private void CloseAfterError(IDisposable file)
        {
            if (file != null)
            {
                try
                {
                    file.Dispose();
                }
                catch (Exception)
                {
                    // 保留原本的讀寫錯誤，由呼叫端顯示。
                }
            }
        }
    }
}
