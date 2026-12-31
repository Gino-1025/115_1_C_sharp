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

        private int[] completionTimes = new int[30];
        private int count;
        private int invalidCount;

        private void openButton_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            ResetDisplay();
            count = 0;
            invalidCount = 0;

            StreamReader? reader = null;
            try
            {
                reader = File.OpenText(openFileDialog.FileName);

                while (count < completionTimes.Length && !reader.EndOfStream)
                {
                    string value = (reader.ReadLine() ?? string.Empty).Trim();
                    if (value.Length == 0 ||
                        !int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int seconds) ||
                        seconds < 600 || seconds > 7200)
                    {
                        invalidCount++;
                        continue;
                    }

                    completionTimes[count++] = seconds;
                }

                bool hasUnreadLines = count == completionTimes.Length && !reader.EndOfStream;
                reader.Close();
                reader = null;

                for (int i = 0; i < count; i++)
                {
                    resultsListBox.Items.Add(completionTimes[i]);
                }

                validCountLabel.Text = count.ToString();
                invalidCountLabel.Text = invalidCount.ToString();

                if (count > 0)
                {
                    int fastest = completionTimes[0];
                    int slowest = completionTimes[0];
                    int qualified = 0;
                    long total = 0;

                    for (int i = 0; i < count; i++)
                    {
                        int current = completionTimes[i];
                        fastest = Math.Min(fastest, current);
                        slowest = Math.Max(slowest, current);
                        total += current;
                        if (current <= 1800)
                        {
                            qualified++;
                        }
                    }

                    fastestLabel.Text = fastest.ToString();
                    slowestLabel.Text = slowest.ToString();
                    averageLabel.Text = (total / (double)count).ToString("F2");
                    qualifiedLabel.Text = qualified.ToString();
                    SetExportAvailable(true);
                }

                statusLabel.Text = count == 0
                    ? "檔案中沒有有效的完賽成績。"
                    : hasUnreadLines
                        ? $"已讀取 {Path.GetFileName(openFileDialog.FileName)}，已達 30 筆；尚有未讀資料。"
                        : $"已讀取 {Path.GetFileName(openFileDialog.FileName)}。";

                if (hasUnreadLines)
                {
                    MessageBox.Show("已存滿 30 筆有效成績，檔案中仍有未讀資料。", "讀取提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                CloseAfterError(reader);
                ResetDisplay();
                count = 0;
                invalidCount = 0;
                MessageBox.Show($"讀取成績檔時發生錯誤：{ex.Message}", "讀取失敗",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (count == 0 || saveFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            StreamWriter? writer = null;
            try
            {
                writer = File.CreateText(saveFileDialog.FileName);
                writer.WriteLine("校園路跑成績分析報表");
                writer.WriteLine($"有效筆數：{count}");
                writer.WriteLine($"無效筆數：{invalidCount}");
                writer.WriteLine($"最快完賽秒數：{fastestLabel.Text}");
                writer.WriteLine($"最慢完賽秒數：{slowestLabel.Text}");
                writer.WriteLine($"平均完賽秒數：{averageLabel.Text}");
                writer.WriteLine($"30 分鐘內完賽人數：{qualifiedLabel.Text}");
                writer.WriteLine();
                writer.WriteLine("有效完賽成績：");

                for (int i = 0; i < count; i++)
                {
                    writer.WriteLine(completionTimes[i]);
                }

                writer.Close();
                writer = null;
                statusLabel.Text = $"報表已儲存至 {Path.GetFileName(saveFileDialog.FileName)}。";
            }
            catch (Exception ex)
            {
                CloseAfterError(writer);
                MessageBox.Show($"儲存報表時發生錯誤：{ex.Message}", "儲存失敗",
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
