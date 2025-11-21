using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FaceDetectionApp
{
	public partial class Form1 : Form
	{
		private VideoCapture _capture;
		private CascadeClassifier _faceCascade;
		private CascadeClassifier _eyeCascade;
		private OpenFileDialog _openFileDialog;
		private bool _isCameraRunning = false;

		public Form1()
		{
			InitializeComponent();
			_faceCascade = new CascadeClassifier("cascades/haarcascade_frontalface_default.xml");
			_eyeCascade = new CascadeClassifier("cascades/haarcascade_eye.xml");

			_openFileDialog = new OpenFileDialog();
			_openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
		}

		private void Camera_Click(object sender, EventArgs e)
		{
			if (!_isCameraRunning)
			{
				_capture = new VideoCapture(0); // 0 для основной камеры
				_capture.SetCaptureProperty(CapProp.FrameWidth, 320);
				_capture.SetCaptureProperty(CapProp.FrameHeight, 240);

				Application.Idle += ProcessFrame;
				_isCameraRunning = true;
				Camera.Text = "Остановить камеру";
			}
			else
			{
				_isCameraRunning = false;
				Application.Idle -= ProcessFrame;
				_capture?.Dispose();
				_capture = null;
				Camera.Text = "Запустить камеру";
			}
		}


		private void ProcessFrame(object sender, EventArgs e)
		{
			if (!_isCameraRunning || _capture == null) return;

			using (Mat frame = new Mat())
			{
				_capture.Read(frame);
				if (!frame.IsEmpty)
				{
					ProcessImage(frame);
				}
			}
		}


		private void LoadImageButton_Click(object sender, EventArgs e)
		{
			if (_openFileDialog.ShowDialog() == DialogResult.OK)
			{
				using (Mat image = CvInvoke.Imread(_openFileDialog.FileName, ImreadModes.Color))
				{
					ProcessImage(image);
				}
			}

		}

		private void ProcessImage(Mat image)
		{
			using (Mat grayImage = new Mat())
			{
				CvInvoke.CvtColor(image, grayImage, ColorConversion.Bgr2Gray);
				CvInvoke.EqualizeHist(grayImage, grayImage);

				// Детекция лиц
				Rectangle[] faces = _faceCascade.DetectMultiScale(
					grayImage,
					1.1,
					3,
					new Size(50, 50));

				foreach (Rectangle face in faces)
				{
					// Рисуем прямоугольник вокруг лица
					CvInvoke.Rectangle(image, face, new MCvScalar(0, 0, 255), 2);

					// Детекция глаз в области лица
					using (Mat faceRegion = new Mat(grayImage, face))
					{
						Rectangle[] eyes = _eyeCascade.DetectMultiScale(
							faceRegion,
							1.1,
							3,
							new Size(5, 5));

						foreach (Rectangle eye in eyes)
						{
							Rectangle eyeRect = new Rectangle(
								face.X + eye.X,
								face.Y + eye.Y,
								eye.Width,
								eye.Height);

							CvInvoke.Rectangle(image, eyeRect, new MCvScalar(0, 255, 0), 2);
						}
					}
				}

				// Отображаем результат в pictureBox
				pictureBox1.Image = image.ToBitmap();
			}
		}

		protected override void OnFormClosing(FormClosingEventArgs e)
		{
			base.OnFormClosing(e);
			_isCameraRunning = false;
			Application.Idle -= ProcessFrame;
			_capture?.Dispose();
			_faceCascade?.Dispose();
			_eyeCascade?.Dispose();
		}

	}
}
