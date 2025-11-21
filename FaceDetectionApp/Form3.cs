using Emgu.CV;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tesseract;

namespace FaceDetectionApp
{
	public partial class Form3 : Form
	{

		private Image<Bgr, byte> _currentImage;
		private string _selectedLanguage = string.Empty;
		public Form3()
		{
			InitializeComponent();
			btnFindContours.Enabled = false;
		}

		private void btnLoad_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
			};

			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				_currentImage = new Image<Bgr, byte>(openFileDialog.FileName);
				pictureBox.Image = _currentImage.ToBitmap();
				CheckEnableFindContoursButton();
			}
		}

		// Выбор языка
		private void selectedLanguage_SelectedIndexChanged(object sender, EventArgs e)
		{
			_selectedLanguage = selectedLanguage.SelectedItem.ToString();
			CheckEnableFindContoursButton();
		}

		private void CheckEnableFindContoursButton()
		{
			if ((_currentImage != null) && !string.IsNullOrEmpty(_selectedLanguage)) btnFindContours.Enabled = true;
		}


		// Кнопка "Найти контуры"
		private void btnFindContours_Click(object sender, EventArgs e)
		{
			if (_currentImage == null)
			{
				MessageBox.Show("Загрузите изображение!");
				return;
			}

			// 1. Контурный анализ
			ProcessContours();

			// 2. Распознавание текста
			RecognizeText();
		}

		// Обработка контуров
		private void ProcessContours()
		{
			Image<Gray, byte> grayImage = _currentImage.Convert<Gray, byte>();

			// бинаризация (методом Оцу)
			Image<Gray, byte> binaryImage = grayImage.ThresholdBinary(new Gray(128), new Gray(255)); //пороговое значение, максимальное значения метода

			VectorOfVectorOfPoint contours = new VectorOfVectorOfPoint();
			Mat hierarchy = new Mat();

			CvInvoke.FindContours(
				binaryImage,
				contours,
				hierarchy,
				Emgu.CV.CvEnum.RetrType.List,
				Emgu.CV.CvEnum.ChainApproxMethod.ChainApproxSimple
			);

			// Отрисовка контуров на исходном изображении на исходном изображении
			Image<Bgr, byte> resultImage = _currentImage.Copy();
			CvInvoke.DrawContours(resultImage, contours, -1, new MCvScalar(0, 255, 0), 2); // Зеленый цвет для контуров

			pictureBox.Image = resultImage.ToBitmap();
		}



		// Распознавание текста с помощью Tesseract
		private void RecognizeText()
		{
			// Сохраняем временный файл изображения
			string tempImagePath = "temp_image.png";
			_currentImage.ToBitmap().Save(tempImagePath, System.Drawing.Imaging.ImageFormat.Png);

			// Распознаём текст с помощью Tesseract
			using (var engine = new TesseractEngine(@".\tessdata\", _selectedLanguage, EngineMode.Default))
			{
				using (var img = Pix.LoadFromFile(tempImagePath))
				{
					using (var page = engine.Process(img))
					{
						string recognizedText = page.GetText();
						textBox.Text = recognizedText;
					}
				}
			}

			// Удаляем временный файл
			System.IO.File.Delete(tempImagePath);
		}

		private void buttonClear_Click(object sender, EventArgs e)
		{
			// Очищаем textBoxResult
			textBox.Clear();

			// Возвращаем исходное изображение в pictureBox
			if (_currentImage != null)
			{
				pictureBox.Image = _currentImage.ToBitmap();
			}
		}
	}
}
