using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ArithmeticWordArchiver
{
    // 1. Модели данных
    public class FrequencyTable
    {
        public Dictionary<char, int> Frequencies { get; set; } = new Dictionary<char, int>();
    }

    public class CompressionResult
    {
        public double EncodedValue { get; set; }
        public int TextLength { get; set; }
        public FrequencyTable Table { get; set; } = new FrequencyTable();
    }

    // 2. Арифметика сжатия
    public class ArithmeticCoder
    {
        public CompressionResult Compress(string text)
        {
            var result = new CompressionResult
            {
                TextLength = text.Length
            };

            foreach (char c in text)
            {
                if (result.Table.Frequencies.ContainsKey(c))
                    result.Table.Frequencies[c]++;
                else
                    result.Table.Frequencies[c] = 1;
            }

            var intervals = BuildIntervals(result.Table.Frequencies, text.Length);

            double low = 0.0;
            double high = 1.0;

            foreach (char c in text)
            {
                double range = high - low;
                var (charLow, charHigh) = intervals[c];

                high = low + range * charHigh;
                low = low + range * charLow;
            }

            result.EncodedValue = (low + high) / 2.0;
            return result;
        }

        public string Decompress(double encodedValue, int textLength, Dictionary<char, int> frequencies)
        {
            var intervals = BuildIntervals(frequencies, textLength);
            char[] restoredText = new char[textLength];

            double value = encodedValue;

            for (int i = 0; i < textLength; i++)
            {
                foreach (var kvp in intervals)
                {
                    char symbol = kvp.Key;
                    double low = kvp.Value.low;
                    double high = kvp.Value.high;

                    if (value >= low && value < high)
                    {
                        restoredText[i] = symbol;
                        value = (value - low) / (high - low);
                        break;
                    }
                }
            }

            return new string(restoredText);
        }

        private Dictionary<char, (double low, double high)> BuildIntervals(Dictionary<char, int> frequencies, int totalLength)
        {
            var intervals = new Dictionary<char, (double low, double high)>();
            double currentLow = 0.0;

            foreach (var kvp in frequencies.OrderBy(x => x.Key))
            {
                double prob = (double)kvp.Value / totalLength;
                intervals[kvp.Key] = (currentLow, currentLow + prob);
                currentLow += prob;
            }

            return intervals;
        }
    }

    // 3. Фасад для работы с Word (ручное форматирование без JSON)
    public class ArchiverFacade
    {
        private readonly ArithmeticCoder _coder = new ArithmeticCoder();

        public void ArchiveToWord(string text, string filePath)
        {
            CompressionResult result = _coder.Compress(text);

            // Формируем простую строку: EncodedValue|TextLength|code1:count1,code2:count2...
            var sb = new StringBuilder();
            sb.Append(result.EncodedValue.ToString("R")).Append("|");
            sb.Append(result.TextLength).Append("|");

            var freqList = new List<string>();
            foreach (var kvp in result.Table.Frequencies)
            {
                freqList.Add($"{(int)kvp.Key}:{kvp.Value}");
            }
            sb.Append(string.Join(",", freqList));

            using (WordprocessingDocument wordDoc = WordprocessingDocument.Create(filePath, DocumentFormat.OpenXml.WordprocessingDocumentType.Document))
            {
                MainDocumentPart mainPart = wordDoc.AddMainDocumentPart();
                mainPart.Document = new Document();
                Body body = mainPart.Document.AppendChild(new Body());

                Paragraph para = body.AppendChild(new Paragraph());
                Run run = para.AppendChild(new Run());
                run.AppendChild(new Text(sb.ToString()));
            }
        }

        public string UnarchiveFromWord(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Файл архива не найден!", filePath);

            string rawData = string.Empty;

            using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(filePath, false))
            {
                Body body = wordDoc.MainDocumentPart.Document.Body;
                rawData = body.InnerText;
            }

            // Разбираем сохраненную строку
            string[] parts = rawData.Split('|');
            if (parts.Length < 3)
                throw new FormatException("Неверный формат файла архива.");

            double encodedValue = double.Parse(parts[0]);
            int textLength = int.Parse(parts[1]);

            var frequencies = new Dictionary<char, int>();
            if (!string.IsNullOrEmpty(parts[2]))
            {
                string[] freqItems = parts[2].Split(',');
                foreach (var item in freqItems)
                {
                    string[] pair = item.Split(':');
                    char c = (char)int.Parse(pair[0]);
                    int count = int.Parse(pair[1]);
                    frequencies[c] = count;
                }
            }

            return _coder.Decompress(encodedValue, textLength, frequencies);
        }
    }
}