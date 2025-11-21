using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;
using Emgu.CV.Features2D;
using Emgu.CV.Util;
using Emgu.CV.CvEnum;

namespace FaceDetectionApp
{
	public partial class Form2 : Form
	{
		private Image<Bgr, byte> imgObject;      // Изображение объекта, который ищем
		private Image<Bgr, byte> imgScene;       // Изображение сцены, где ищем объект
		private VectorOfKeyPoint keyPointsObj;   // Ключевые точки объекта
		private VectorOfKeyPoint keyPointsScene; // Ключевые точки сцены
		private Mat descriptorsObj;              // Дескрипторы объекта (числовые характеристики точек)
		private Mat descriptorsScene;            // Дескрипторы сцены
		private Feature2D detector;              // Детектор ключевых точек
		private BFMatcher matcher;               // Сопоставитель для сравнения дескрипторов

		// Конструктор формы
		public Form2()
		{
			InitializeComponent();
			InitializeORB();       // Инициализация ORB детектора и матчера
		}

		// Инициализация ORB детектора и матчера
		private void InitializeORB()
		{
			detector = CreateORBDetector(); // Создание ORB детектора
			matcher = new BFMatcher(DistanceType.Hamming); // Создание матчера с расстоянием Хэмминга
		}

		private Feature2D CreateORBDetector()
		{
			try
			{
				return new ORBDetector(1000);                        // Создание ORB детектора с 1000 ключевых точек
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка создания ORB детектора: " + ex.Message);
				return null;
			}
		}

		private void btnLoadObject_Click(object sender, EventArgs e)
		{
			using (OpenFileDialog ofd = new OpenFileDialog())
			{
				ofd.Filter = "Изображения|*.jpg;*.png;*.bmp";
				if (ofd.ShowDialog() == DialogResult.OK)
				{
					imgObject = new Image<Bgr, byte>(ofd.FileName);
					pictureBoxObject.Image = imgObject.ToBitmap();
				}
			}
		}

		private void btnLoadScene_Click(object sender, EventArgs e)
		{
			using (OpenFileDialog ofd = new OpenFileDialog())
			{
				ofd.Filter = "Изображения|*.jpg;*.png;*.bmp";
				if (ofd.ShowDialog() == DialogResult.OK)
				{
					imgScene = new Image<Bgr, byte>(ofd.FileName);
					pictureBoxScene.Image = imgScene.ToBitmap();
				}
			}
		}


		// Основной метод обработки изображений
		private void btnProcess_Click(object sender, EventArgs e)
		{
			// Проверка загрузки обоих изображений
			if (imgObject == null || imgScene == null)
			{
				MessageBox.Show("Пожалуйста, загрузите оба изображения!");
				return;
			}

			try
			{
				keyPointsObj = new VectorOfKeyPoint();
				keyPointsScene = new VectorOfKeyPoint();
				descriptorsObj = new Mat();
				descriptorsScene = new Mat();

				// Поиск ключевых точек и вычисление дескрипторов для объекта и сцены
				detector.DetectAndCompute(imgObject.Convert<Gray, byte>(), null, keyPointsObj, descriptorsObj, false);
				detector.DetectAndCompute(imgScene.Convert<Gray, byte>(), null, keyPointsScene, descriptorsScene, false);

				// Проверка успешности поиска ключевых точек
				if (descriptorsObj == null || descriptorsObj.Size.Height == 0 || descriptorsScene == null || descriptorsScene.Size.Height == 0)
				{
					MessageBox.Show("Не удалось найти ключевые точки.");
					return;
				}

				// Сопоставление дескрипторов методом k-NN (k=2)
				var matches = new VectorOfVectorOfDMatch();
				matcher.KnnMatch(descriptorsObj, descriptorsScene, matches, 2);

				// Фильтрация хороших совпадений по соотношению расстояний
				var goodMatches = new List<MDMatch>();
				for (int i = 0; i < matches.Size; i++)
				{
					if (matches[i].Size >= 2)
					{
						var m = matches[i][0];
						var n = matches[i][1];
						if (m.Distance < 0.7 * n.Distance) goodMatches.Add(m); //если первое совпадение лучше второго, то оно 
					}
				}

				// Проверка минимального количества совпадений для гомографии
				if (goodMatches.Count < 4)
				{
					MessageBox.Show("Недостаточно совпадений для нахождения объекта.");
					return;
				}

				// Нахождение матрицы гомографии и отображение результатов
				Mat homography = FindHomography(goodMatches);
				DisplayResults(homography, goodMatches);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка обработки: " + ex.Message);
			}
		}

		// Метод для нахождения матрицы гомографии
		private Mat FindHomography(List<MDMatch> goodMatches)
		{
			try
			{
				// Временные векторы для хранения координат точек
				using (VectorOfPointF ptsObj = new VectorOfPointF())
				using (VectorOfPointF ptsScene = new VectorOfPointF())
				{
					// Заполнение векторов координатами соответствующих точек
					foreach (var match in goodMatches)
					{
						ptsObj.Push(new[] { keyPointsObj[match.QueryIdx].Point });     // Точка объекта
						ptsScene.Push(new[] { keyPointsScene[match.TrainIdx].Point }); // Соответствующая точка сцены
					}

					// Проверка минимального количества точек для гомографии
					if (ptsObj.Size < 4 || ptsScene.Size < 4)
						return null;

					// Вычисление матрицы гомографии методом RANSAC
					return CvInvoke.FindHomography(ptsObj, ptsScene, RobustEstimationAlgorithm.Ransac, 5.0);
				}
			}
			catch
			{
				return null;
			}
		}

		// Метод для отображения результатов сопоставления
		private void DisplayResults(Mat homography, List<MDMatch> goodMatches)
		{
			try
			{
				if (imgObject == null || imgScene == null)
				{
					MessageBox.Show("Изображения не загружены.");
					return;
				}

				if (goodMatches == null || goodMatches.Count == 0)
				{
					MessageBox.Show("Нет хороших совпадений.");
					pictureBoxResult.Image = imgScene.ToBitmap();
					return;
				}

				// Создание изображения с визуализацией совпадений
				using (Mat result = new Mat())
				{
					// Конвертация списка совпадений в вектор
					var matchesVec = new VectorOfDMatch(goodMatches.ToArray());

					// Отрисовка совпадений между изображениями
					Features2DToolbox.DrawMatches(
						imgObject, keyPointsObj,                    // Изображение объекта и его точки
						imgScene, keyPointsScene,                   // Изображение сцены и его точки
						matchesVec,                                 // Вектор совпадений
						result,                                     // Результирующее изображение
						new MCvScalar(255, 0, 0),                  // Цвет точек объекта (синий)
						new MCvScalar(0, 255, 0),                  // Цвет точек сцены (зеленый)
						null,                                       // Маска совпадений (не используется)
						Features2DToolbox.KeypointDrawType.Default); // Тип отрисовки ключевых точек

					pictureBoxResult.Image = result.ToImage<Bgr, byte>().ToBitmap();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка отображения результатов: " + ex.Message);
			}
		}
	}
}