using Ivi.Visa.Interop;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Remoting.Contexts;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using OscGeneratorProject.Utils;
//using Microsoft.Extensions.Logging;

namespace OscGeneratorProject.ViewModel
{
    public class MainFormViewModel : INotifyPropertyChanged
    {
        //ID RIGOL
        public static readonly string _id_RIGOL = "0x1AB1";
        private ILogger _logger;

        public event PropertyChangedEventHandler PropertyChanged;

        public MainFormViewModel(ILogger logger = null)
        {
            _logger = logger;
        }

        public string GetInfoAboutDevice(string deviceID)
        {
            Console.WriteLine($"[INFO] Опрос устройства: {deviceID}");

            Ivi.Visa.Interop.ResourceManager rm = new Ivi.Visa.Interop.ResourceManager();
            Ivi.Visa.Interop.FormattedIO488 ioobj = new Ivi.Visa.Interop.FormattedIO488();

            try
            {
                ioobj.IO = (Ivi.Visa.Interop.IMessage)rm.Open(deviceID, Ivi.Visa.Interop.AccessMode.NO_LOCK, 0, "");

                ioobj.WriteString("*IDN?", true);
                string result = ioobj.ReadString(); // результат команды 

                Console.WriteLine($"[INFO] Идентификация устройства: {result}");

                // Если это RIGOL, можно выполнить дополнительные действия
                if (deviceID.IndexOf(_id_RIGOL) != -1)
                {
                    Console.WriteLine("[INFO] Обнаружено устройство RIGOL");
                    // Дополнительные действия для RIGOL
                }

                return result;
            }
            catch (Exception ex)
            {
                string errorMessage = $"Not connected, an error occurred: {ex.Message}";
                Console.WriteLine($"[ERROR] {errorMessage}");
                return errorMessage;
            }
            finally
            {
                try { ioobj.IO.Close(); }
                catch { }

                try
                {
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(ioobj);
                }
                catch { }
                try
                {
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(rm);
                }
                catch { }
            }
        }

        /// <summary>
        /// Отправить SCPI-команду в устройство
        /// </summary>
        private string SendScpiCommand(string deviceID, string command, bool readResponse = false)
        {
            var rm = new ResourceManager();
            var io = new FormattedIO488();

            try
            {
                io.IO = (IMessage)rm.Open(deviceID, AccessMode.NO_LOCK, 2000, "");
                io.WriteString(command, true);

                if (readResponse)
                    return io.ReadString();
                else
                    return "OK";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Ошибка при отправке SCPI-команды: {ex.Message}");
                return $"ERROR: {ex.Message}";
            }
            finally
            {
                try { io.IO.Close(); } catch { }
                try { System.Runtime.InteropServices.Marshal.ReleaseComObject(io); } catch { }
                try { System.Runtime.InteropServices.Marshal.ReleaseComObject(rm); } catch { }
            }
        }

        //Метод поиска подключенных устройств
        public string[] FindDevices()
        {
            try
            {
                using (var resManager = new VisaResourceManagerWrapper())
                {
                    // Find resources connected on USB
                    string[] m_strFind = resManager.FindRsrc("USB?*");
                    return m_strFind;
                } // Автоматическое освобождение занятости COMs при выходе из using
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// Отправка команды разблокировки панели
        /// </summary>
        /// <param name="selectedDeviceID"></param>
        internal void sysLoc(string deviceID)
        {
            SendScpiCommand(deviceID, ":SYST:KLOC:STAT OFF"); // Разблокировка панели
        }

        /// <summary>
        /// Включить генерацию синусоиды на CH1
        /// </summary>
        public void StartSine(string deviceID, double freqHz, double amplitudeVpp)
        {
            var idn = GetInfoAboutDevice(deviceID); // получаем IDN строки
            if (GetDeviceType(idn) != DeviceType.Generator)
            {
                Console.WriteLine("[WARN] StartSine вызван для не-осциллографа");
                return;
            }

            Console.WriteLine($"[INFO] Запуск генерации: {freqHz} Гц, {amplitudeVpp} Вpp");

            SendScpiCommand(deviceID, ":SOUR1:FUNC SIN");
            SendScpiCommand(deviceID, $":SOUR1:FREQ {freqHz}");
            SendScpiCommand(deviceID, $":SOUR1:VOLT {amplitudeVpp}");
            SendScpiCommand(deviceID, ":OUTP1 ON", false);
            //SendScpiCommand(deviceID, ":SYSTem:LOCal", false); //
            //SendScpiCommand(deviceID, ":SYST:KLOC:ENAB"); // Разблокировка управления
            //SendScpiCommand(deviceID, ":SYSTem:LOCal"); // Разблокировка управления
            //Thread.Sleep(5000);
            SendScpiCommand(deviceID, ":SYST:KLOC:STAT OFF"); // Разблокировка панели
            Console.WriteLine("[INFO] Генерация запущена");
        }

        /// <summary>
        /// Остановить генерацию на CH1
        /// </summary>
        public void StopOutput(string deviceID)
        {
            var idn = GetInfoAboutDevice(deviceID); // получаем IDN строки
            if (GetDeviceType(idn) != DeviceType.Generator)
            {
                Console.WriteLine("[WARN] StopOutput вызван для неосциллографа");
                return;
            }
            Console.WriteLine("[INFO] Остановка генерации на CH1");
            SendScpiCommand(deviceID, ":OUTP1 OFF");
            SendScpiCommand(deviceID, ":SYST:KLOC:STAT OFF"); // Разблокировка панели
        }

        /// <summary>
        /// Проверить состояние выхода CH1
        /// </summary>
        public string QueryOutputState(string deviceID)
        {
            var idn = GetInfoAboutDevice(deviceID); // получаем IDN строки
            if (GetDeviceType(idn) != DeviceType.Generator)
            {
                Console.WriteLine("[WARN] StartSine вызван для неосциллографа");
                return String.Empty;
            }
            string result = SendScpiCommand(deviceID, ":OUTP1?", readResponse: true);
            SendScpiCommand(deviceID, ":SYST:KLOC:STAT OFF"); // Разблокировка панели
            Console.WriteLine($"[INFO] Состояние выхода CH1: {result.Trim()}");
            return result;
        }



        //: по команде измерять и отображать частоту (Гц), 
        public double MeasureFrequency(string deviceID)
        {
            //проверка соответствия устройства
            var idn = GetInfoAboutDevice(deviceID); // получаем IDN строки
            if (GetDeviceType(idn) != DeviceType.Oscilloscope)
            {
                Console.WriteLine("[WARN] MeasureFrequency вызван для не-осциллографа");
                return double.NaN;
            }
            
            //отправка команды
            string result = SendScpiCommand(deviceID, ":MEASure:FREQuency? CHAN1", readResponse: true);
            
            string cleaned = result.Trim(); // удаляем \n и пробелы
            Console.WriteLine($"[INFO] Значение частоты на CH1: {cleaned}");
            return double.Parse(cleaned, System.Globalization.CultureInfo.InvariantCulture);
        }

        //по команде измерять размах (peak-peak) сигнала.
        public double MeasurePeak(string deviceID)
        {
            var idn = GetInfoAboutDevice(deviceID); // получаем IDN строки
            if (GetDeviceType(idn) != DeviceType.Oscilloscope)
            {
                Console.WriteLine("[WARN] MeasurePeak вызван для не-осциллографа");
                return double.NaN;
            }
            string result = SendScpiCommand(deviceID,":MEASure:VPP? CHAN1", readResponse: true);
            string cleaned = result.Trim(); // удаляем \n и пробелы
            Console.WriteLine($"[INFO] Значение размаха на CH1: {cleaned}");
            return double.Parse(cleaned, System.Globalization.CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Остановить все активные измерения
        /// </summary>
        public void StopMeasurements(string deviceID)
        {
            var idn = GetInfoAboutDevice(deviceID); // получаем IDN строки
            if (GetDeviceType(idn) != DeviceType.Oscilloscope)
            {
                Console.WriteLine("[WARN] StopMeasurements вызван для неосциллографа");
                return;
            }
            SendScpiCommand(deviceID, ":MEASure:CLEar");
            SendScpiCommand(deviceID, ":STOP"); // заморозить изображение, если нужно
            Console.WriteLine("[OSC] Измерения остановлены");
        }

        /// <summary>
        /// Возобновить захват сигнала и измерения на осциллографе
        /// </summary>
        public void StartMeasurements(string deviceID)
        {
            var idn = GetInfoAboutDevice(deviceID); // получаем IDN строки
            if (GetDeviceType(idn) != DeviceType.Oscilloscope)
            {
                Console.WriteLine("[WARN] StartMeasurements вызван для неосциллографа");
                return;
            }

            SendScpiCommand(deviceID, ":RUN"); // возобновляем захват сигнала
            SendScpiCommand(deviceID, ":SYST:KLOC:STAT OFF");

            Console.WriteLine("[OSC] Измерения возобновлены");
        }


        /// <summary>
        /// Определяет тип устройства по IDN-строке
        /// </summary>
        public enum DeviceType
        {
            Unknown,
            Generator,
            Oscilloscope
        }

        public DeviceType GetDeviceType(string idnString)
        {
            if (string.IsNullOrEmpty(idnString))
                return DeviceType.Unknown;

            idnString = idnString.ToUpper();

            if (idnString.Contains("DG1022Z"))
                return DeviceType.Generator;
            if (idnString.Contains("MSO5074"))
                return DeviceType.Oscilloscope;

            return DeviceType.Unknown;
        }


        public class TestResult
        {
            //Заданная амплитуда, В
            public double SetAmplitude { get; set; }
            //Заданная частота, Гц
            public double SetFrequency { get; set; }
            //Измеренная амплитуда, В
            public double MeasuredAmplitude { get; set; }
            //Измеренная частота, Гц
            public double MeasuredFrequency { get; set; }
            //Погрешность измерения амплитуды, %  |x – x0|
            public double AmplitudeErrorPercent =>
                Math.Abs(100 * (MeasuredAmplitude - SetAmplitude) / SetAmplitude);

            //Погрешность измерения частоты, %
            public double FrequencyErrorPercent =>
                Math.Abs(100 * (MeasuredFrequency - SetFrequency) / SetFrequency);
            //Безопасный расчет погрешности
            //public double AmplitudeErrorPercent =>
            //    SetAmplitude != 0 && IsValidMeasurement(MeasuredAmplitude) && IsValidMeasurement(SetAmplitude)
            //        ? Math.Abs(100 * (MeasuredAmplitude - SetAmplitude) / SetAmplitude)
            //        : double.NaN;

            //public double FrequencyErrorPercent =>
            //    SetFrequency != 0 && IsValidMeasurement(MeasuredFrequency) && IsValidMeasurement(SetFrequency)
            //        ? Math.Abs(100 * (MeasuredFrequency - SetFrequency) / SetFrequency)
            //        : double.NaN;

        }


        public List<TestResult> StartTests(string generatorID, string oscID)
        {
            double[] testAmps = { 1, 1, 1, 1, 1, 0.01, 0.1, 0.5, 2, 5 };
            double[] testFreqs = { 1, 50, 500, 1000, 10000, 1000, 1000, 1000, 1000, 1000 };

            var results = new List<TestResult>();

            for (int i = 0; i < testAmps.Length; i++)
            {
                double amp = testAmps[i];
                double freq = testFreqs[i];

                Console.WriteLine($"[TEST] Ампл={amp} В, Частота={freq} Гц");

                // --- Настройка генератора ---
                StartSine(generatorID, freq, amp);

                // --- Подождём, чтобы сигнал стабилизировался ---
                System.Threading.Thread.Sleep(200); // 200 мс или больше, в зависимости от частоты

                // --- Осциллограф ---
                double measuredFreq = MeasureFrequency(oscID);
                
                double measuredAmp = MeasurePeak(oscID);

                results.Add(new TestResult
                {
                    SetAmplitude = amp,
                    SetFrequency = freq,
                    MeasuredAmplitude = measuredAmp,
                    MeasuredFrequency = measuredFreq
                });

                // --- Остановим генерацию ---
                StopOutput(generatorID);

                // --- Подождём перед следующим тестом ---
                System.Threading.Thread.Sleep(100);
            }

            // --- Вывод таблицы ---
            Console.WriteLine("Ампл (В)\tЧастота (Гц)\tИзм. ампл (В)\tИзм. частота (Гц)\tОшибка ампл %\tОшибка част. %");
            foreach (var r in results)
            {
                Console.WriteLine($"{r.SetAmplitude}\t{r.SetFrequency}\t{r.MeasuredAmplitude:F3}\t{r.MeasuredFrequency:F3}\t{r.AmplitudeErrorPercent:F2}\t{r.FrequencyErrorPercent:F2}");
            }

            return results;

            //цикл по данным
            //запрос по COM генератора
            //запуск генерации с данными текущей итерации
            //поиск osc
            //запуск считывания показаний
            //вычисление разницы: Измеренная амплитуда, В	Измеренная частота, Гц	Погрешность измерения амплитуды, %	Погрешность измерения частоты, %
            //конец цикла по данным
            //формирование результата
        }

        //TO DO: сделать скейлинг масштаба по сетке
        public double ChangeScale(double value)
        {
            throw new NotImplementedException();
        }

    }
}
