using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OscGeneratorProject.Utils;
using OscGeneratorProject.ViewModel;

namespace OscGeneratorProject
{
    public partial class MainForm : Form
    {
        private readonly MainFormViewModel viewModel;
        private string selectedDeviceID;
        private string selectedDeviceInfo;
        public bool IsGeneratorSelected { get; set; } //выбран ли генератор
        public bool IsOscSelected { get; set; } //выбран ли osc

        public MainForm()
        {
            viewModel = new MainFormViewModel();
            InitializeComponent();
            //SetupConsole();
        }
        

        /// <summary>
        /// Идентификатор RIGOL
        /// </summary>
        public static readonly string _id_RIGOL = "0x1AB1";
        /// <summary>
        /// Идентификатор TEKTRONIX
        /// </summary>
        public static readonly string _id_TEKTRONIX = "0x0699";
        /// <summary>
        /// Идентификатор серии RIGOL MSO5000
        /// </summary>
        public static readonly string _id_RIGOL_MSO5 = "MS5";

        // Поиск устройств
        private void m_btnFind_Click(object sender, EventArgs e)
        {
            try
            {
                string[] strings = viewModel.FindDevices();
                

                // Clear ListBox Items
                while (m_lbFind.Items.Count != 0)
                {
                    m_lbFind.Items.Remove(m_lbFind.Items[0]);
                }

                foreach (string str in strings)
                {
                    m_lbFind.Items.Add(str);
                }

            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
            return;
        }

        
        // обработка изменения выбранного в списке элемента. Его опрос и вывод идентификационной строки
        private void m_lbFind_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (m_lbFind.SelectedIndex != -1)
            {
                try
                {
                    selectedDeviceID = m_lbFind.SelectedItem.ToString();

                    // Вызываем метод ViewModel и получаем результат
                    string deviceInfo = viewModel.GetInfoAboutDevice(selectedDeviceID);
                    m_tbIdentify.Text = deviceInfo;
                    selectedDeviceInfo = deviceInfo;


                }
                catch (Exception ex)
                {
                    m_tbIdentify.Text = $"Ошибка: {ex.Message}";
                }
            }
            else
            {
                m_tbIdentify.Text = "";
            }
        }  

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
        }

        /// <summary>
        /// Обработка нажатия кнопки запуска генерации sin CH1
        /// </summary>
        private async void btnStartSinGeneration_Click(object sender, EventArgs e)
        {
            //if (!IsGeneratorSelected)
            //    return;

            try
            {
                btnStartSinGeneration.Enabled = false;
                double freq = double.Parse(tbFreq.Text);
                double amp = double.Parse(tbAmp.Text);

                // Запуск генерации
                viewModel.StartSine(selectedDeviceID, freqHz: freq, amplitudeVpp: amp);

                //// Подождать 5 секунд (асинхронно, не блокируя UI)
                //await Task.Delay(5000);

                //// Проверить состояние выхода
                //viewModel.QueryOutputState(selectedDeviceID);

                //await Task.Delay(5000);

                //// Остановить генерацию
                //viewModel.StopOutput(selectedDeviceID);
                //viewModel.QueryOutputState(selectedDeviceID);
                //btnStartSinGeneration.Enabled = true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }


        /// <summary>
        /// Остановка генерации sin на CH1
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btnStopSinGeneration_Click(object sender, EventArgs e)
        {
            try
            {
                viewModel.StopOutput(selectedDeviceID);
                // Проверяем состояние выхода
                string state = viewModel.QueryOutputState(selectedDeviceID);
                Debug.WriteLine($"Состояние выхода после остановки: {state}");
                btnStartSinGeneration.Enabled = true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при остановке генерации: {ex.Message}");
            }
        }

        /// <summary>
        /// Нажатие кнопки "Измерить значение частоты"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btnMeasureFreq_Click(object sender, EventArgs e)
        {
            try
            {
                var freqValue = viewModel.MeasureFrequency(selectedDeviceID);

                labelFreqValue.Text = freqValue.ToString();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.Message}");
            }
        }
        /// <summary>
        /// Нажатие кнопки "Измерить значение размаха"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btnPeakMeasure_Click(object sender, EventArgs e)
        {
            try
            {
                var peakValue = viewModel.MeasurePeak(selectedDeviceID);
                labelPeakValue.Text = peakValue.ToString();
            }
            catch(Exception ex)
            {
                Debug.WriteLine($"{ex.Message}");
            }
        }

        //нажатие "Остановить все активные измерения CH1"
        private async void btnCancelMeasurements_Click(object sender, EventArgs e)
        {
            try
            {
                viewModel.StopMeasurements(selectedDeviceID);
            }
            catch( Exception ex)
            {
                Debug.WriteLine($"{ex.Message}");
            }
        }

        //нажатие "продолжить измерения CH1"
        private async void btnResumeMeasurements_Click(object sender, EventArgs e)
        {
            try
            {
                viewModel.StartMeasurements(selectedDeviceID);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.Message}");
            }
        }

        private async void btnSysLoc_Click(object sender, EventArgs e)
        {
            try
            {
                viewModel.sysLoc(selectedDeviceID);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.Message}");
            }
        }

        //нажатие кнопки Тестовых сигналов
        private void btnStartTests_Click(object sender, EventArgs e)
        {
            //получить данные тестов
            var results = viewModel
                .StartTests(
                    generatorID: "USB0::0x1AB1::0x0642::DG1ZA251000735::INSTR",
                    oscID: "USB0::0x1AB1::0x0515::MS5A253705590::INSTR"
                    );
        }
    }
}
