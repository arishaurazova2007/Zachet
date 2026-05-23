using System;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace Zachet
{
    public partial class Form1 : Form
    {
        private Budget data = new Budget();
        private string dataFile = "expenses.json";
        private string logFile = "budget_log.txt";
        public Form1()
        {
            InitializeComponent();
            Log("Приложение запущено");
        }
        private void LoadData()
        {
            try
            {
                if (File.Exists(dataFile))
                {
                    string json = File.ReadAllText(dataFile);

                    data = JsonSerializer.Deserialize<Budget>(json);

                    if (data == null)
                    {
                        data = new Budget();
                    }

                    Log("Данные загружены из файла");
                }
                else
                {
                    //Файла нет создаем новый пустой бюджет
                    data = new Budget();
                    Log("Файл не найден. Создан новый бюджет.");
                }
                nudMonthlyLimit.Value = data.MonthlyLimit;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
                Log("Ошибка загрузки: " + ex.Message);
            }

        }
        private void SaveData()
        {
            try
            {
                string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(dataFile, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
                Log("Ошибка сохранения: " + ex.Message);
            }
        }
        private void Log(string message)
        {
            string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " - " + message + "\n";
            File.AppendAllText(logFile, line);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            
        }
        private void btnClearMonth_Click(object sender, EventArgs e)
        {
            
        }
    }
}
