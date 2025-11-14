namespace App1
{
	using System;
	using System.Numerics;
	using CommunityToolkit.WinUI.Helpers;
	using Microsoft.Graphics.Canvas.Brushes;
	using Microsoft.Graphics.Canvas.Geometry;
	using Microsoft.Graphics.Canvas.UI.Xaml;
	using Microsoft.UI.Xaml;
	using Microsoft.UI.Xaml.Controls;
	using Windows.Foundation;
	using Windows.UI;

	/// <summary>
	/// Пользовательский элемент управления для отображения прогресса в виде дуги окружности.
	/// </summary>
	public sealed class ArcProgressBar : UserControl
	{ 
		/// <summary>
		/// Идентифицирует свойство зависимости Value.
		/// </summary>
		public static readonly DependencyProperty ValueProperty =
			DependencyProperty.Register(nameof(Value), typeof(double), typeof(ArcProgressBar),
				new PropertyMetadata(0d, OnValueChanged));

		/// <summary>
		/// Идентифицирует свойство зависимости StartAngle.
		/// </summary>
		public static readonly DependencyProperty StartAngleProperty =
			DependencyProperty.Register(nameof(StartAngle), typeof(double), typeof(ArcProgressBar),
				new PropertyMetadata(0d, OnAngleChanged));

		/// <summary>
		/// Идентифицирует свойство зависимости EndAngle.
		/// </summary>
		public static readonly DependencyProperty EndAngleProperty =
			DependencyProperty.Register(nameof(EndAngle), typeof(double), typeof(ArcProgressBar),
				new PropertyMetadata(270d, OnAngleChanged));

		/// <summary>
		/// Идентифицирует свойство зависимости StrokeThickness.
		/// </summary>
		public static readonly DependencyProperty StrokeThicknessProperty =
			DependencyProperty.Register(nameof(StrokeThickness), typeof(double), typeof(ArcProgressBar),
				new PropertyMetadata(12d, Invalidate));

		/// <summary>
		/// Идентифицирует свойство зависимости ArcForeground.
		/// </summary>
		public static readonly DependencyProperty ArcForegroundProperty =
			DependencyProperty.Register(nameof(ArcForeground), typeof(Color), typeof(ArcProgressBar),
				new PropertyMetadata("#00f".ToColor(), Invalidate));

		/// <summary>
		/// Идентифицирует свойство зависимости ArcBackground.
		/// </summary>
		public static readonly DependencyProperty ArcBackgroundProperty =
			DependencyProperty.Register(nameof(ArcBackground), typeof(Color), typeof(ArcProgressBar),
				new PropertyMetadata("#dff".ToColor(), Invalidate));

		/// <summary>
		/// Идентифицирует свойство зависимости ArcForegroundBrush.
		/// </summary>
		public static readonly DependencyProperty ArcForegroundBrushProperty =
			DependencyProperty.Register(nameof(ArcForegroundBrush), typeof(ICanvasBrush), typeof(ArcProgressBar),
				new PropertyMetadata(null, Invalidate));

		/// <summary>
		/// Идентифицирует свойство зависимости ArcBackgroundBrush.
		/// </summary>
		public static readonly DependencyProperty ArcBackgroundBrushProperty =
			DependencyProperty.Register(nameof(ArcBackgroundBrush), typeof(ICanvasBrush), typeof(ArcProgressBar),
				new PropertyMetadata(null, Invalidate));

		/// <summary>
		/// Получает или задает кисть для отрисовки переднего плана дуги прогресса.
		/// </summary>
		public ICanvasBrush ArcForegroundBrush
		{
			get => (ICanvasBrush)GetValue(ArcForegroundBrushProperty);
			set => SetValue(ArcForegroundBrushProperty, value);
		}

		/// <summary>
		/// Получает или задает кисть для отрисовки фона дуги прогресса.
		/// </summary>
		public ICanvasBrush ArcBackgroundBrush
		{
			get => (ICanvasBrush)GetValue(ArcBackgroundBrushProperty);
			set => SetValue(ArcBackgroundBrushProperty, value);
		}

		/// <summary>
		/// Идентифицирует свойство зависимости IsClockwise.
		/// </summary>
		public static readonly DependencyProperty IsClockwiseProperty =
			DependencyProperty.Register(nameof(IsClockwise), typeof(bool), typeof(ArcProgressBar),
				new PropertyMetadata(true, Invalidate));

		/// <summary>
		/// Получает или задает значение, указывающее, отрисовывается ли дуга по часовой стрелке.
		/// </summary>
		public bool IsClockwise
		{
			get => (bool)GetValue(IsClockwiseProperty);
			set => SetValue(IsClockwiseProperty, value);
		}

		// --------------------------------------------------------------------
		// CLR wrappers
		// --------------------------------------------------------------------
		/// <summary>
		/// Получает или задает текущее значение прогресса (от 0 до 100).
		/// </summary>
		public double Value
		{
			get => (double)GetValue(ValueProperty);
			set => SetValue(ValueProperty, value);
		}

		/// <summary>
		/// Получает или задает начальный угол дуги в градусах.
		/// </summary>
		public double StartAngle
		{
			get => (double)GetValue(StartAngleProperty);
			set => SetValue(StartAngleProperty, value);
		}

		/// <summary>
		/// Получает или задает конечный угол дуги в градусах.
		/// </summary>
		public double EndAngle
		{
			get => (double)GetValue(EndAngleProperty);
			set => SetValue(EndAngleProperty, value);
		}

		/// <summary>
		/// Получает или задает толщину обводки дуги.
		/// </summary>
		public double StrokeThickness
		{
			get => (double)GetValue(StrokeThicknessProperty);
			set => SetValue(StrokeThicknessProperty, value);
		}

		/// <summary>
		/// Получает или задает цвет переднего плана дуги прогресса.
		/// </summary>
		public Color ArcForeground
		{
			get => (Color)GetValue(ArcForegroundProperty);
			set => SetValue(ArcForegroundProperty, value);
		}

		/// <summary>
		/// Получает или задает цвет фона дуги прогресса.
		/// </summary>
		public Color ArcBackground
		{
			get => (Color)GetValue(ArcBackgroundProperty);
			set => SetValue(ArcBackgroundProperty, value);
		}

		/// <summary>
		/// Идентифицирует свойство зависимости InnerRadiusRatio.
		/// </summary>
		public static readonly DependencyProperty InnerRadiusRatioProperty =
			DependencyProperty.Register(nameof(InnerRadiusRatio), typeof(double), typeof(ArcProgressBar),
				new PropertyMetadata(1.0, Invalidate));

		/// <summary>
		/// Получает или задает коэффициент внутреннего радиуса дуги.
		/// </summary>
		public double InnerRadiusRatio
		{
			get => (double)GetValue(InnerRadiusRatioProperty);
			set => SetValue(InnerRadiusRatioProperty, value);
		}

		// --------------------------------------------------------------------
		// Win2D canvas
		// --------------------------------------------------------------------
		/// <summary>
		/// Элемент управления Canvas для отрисовки дуги.
		/// </summary>
		private readonly CanvasControl _canvas;

		/// <summary>
		/// Инициализирует новый экземпляр класса ArcProgressBar.
		/// </summary>
		public ArcProgressBar()
		{
			this.DefaultStyleKey = typeof(ArcProgressBar);

			_canvas = new CanvasControl
			{
				// Stretch to fill the control
				HorizontalAlignment = HorizontalAlignment.Stretch,
				VerticalAlignment = VerticalAlignment.Stretch
			};
			Loaded += OnLoaded;
			_canvas.Draw += OnDraw;

			Content = _canvas;
		}

		/// <summary>
		/// Обработчик события загрузки элемента управления.
		/// </summary>
		/// <param name="sender">Источник события.</param>
		/// <param name="e">Данные события.</param>
		private async void OnLoaded(object sender, RoutedEventArgs e)
		{
		}

		// --------------------------------------------------------------------
		// Invalidate helpers
		// --------------------------------------------------------------------
		/// <summary>
		/// Обработчик изменения свойства Value.
		/// </summary>
		/// <param name="d">Объект зависимости.</param>
		/// <param name="e">Данные события изменения свойства.</param>
		private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
			=> ((ArcProgressBar)d).Invalidate();

		/// <summary>
		/// Обработчик изменения свойств углов StartAngle или EndAngle.
		/// </summary>
		/// <param name="d">Объект зависимости.</param>
		/// <param name="e">Данные события изменения свойства.</param>
		private static void OnAngleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			var control = (ArcProgressBar)d;
			control.CoerceAngles();
			control.Invalidate();
		}

		/// <summary>
		/// Нормализует и ограничивает значения углов в допустимом диапазоне.
		/// </summary>
		private void CoerceAngles()
		{
			double start = ((StartAngle % 360) + 360) % 360;
			double end = ((EndAngle % 360) + 360) % 360;

			double sweep = end - start;
			if (sweep <= 0) sweep += 360;

			// Enforce max sweep
			if (sweep > 360)
				EndAngle = start + 360;  // re-coerce property
		}

		/// <summary>
		/// Обработчик изменения свойства зависимости, вызывающий перерисовку.
		/// </summary>
		/// <param name="d">Объект зависимости.</param>
		/// <param name="e">Данные события изменения свойства.</param>
		private static void Invalidate(DependencyObject d, DependencyPropertyChangedEventArgs e)
			=> ((ArcProgressBar)d).Invalidate();

		/// <summary>
		/// Вызывает перерисовку элемента управления Canvas.
		/// </summary>
		private void Invalidate()
			=> _canvas?.Invalidate();

		// --------------------------------------------------------------------
		// Drawing (UPDATED: Using CanvasGeometry for arcs)
		// --------------------------------------------------------------------
		/// <summary>
		/// Обработчик события отрисовки элемента управления Canvas.
		/// </summary>
		/// <param name="sender">Источник события.</param>
		/// <param name="args">Данные события отрисовки.</param>
		private void OnDraw(CanvasControl sender, CanvasDrawEventArgs args)
		{
			var ds = args.DrawingSession;

			var size = new Size(sender.ActualWidth, sender.ActualHeight);
			if (size.Width <= 0 || size.Height <= 0) return;

			// Center & radius (keep a small padding for stroke)
			float pad = (float)StrokeThickness / 2;
			float radius = (float)Math.Min(size.Width, size.Height) / 2 - pad;
			var center = new Windows.Foundation.Point(size.Width / 2, size.Height / 2);

			// Clamp angles (normalize to 0-360)
			double startDeg = ((StartAngle % 360) + 360) % 360;
			double endDeg = ((EndAngle % 360) + 360) % 360;

			double sweepDeg = endDeg - startDeg;
			if (sweepDeg <= 0) sweepDeg += 360;

			// Create shared stroke style (round caps for smooth ends)
			using var strokeStyle = new CanvasStrokeStyle
			{
				StartCap = CanvasCapStyle.Round,
				EndCap = CanvasCapStyle.Round,
				LineJoin = CanvasLineJoin.Round
			};
			var bgBrush = ArcBackgroundBrush ?? new CanvasSolidColorBrush(ds, ArcBackground);
			var fgBrush = ArcForegroundBrush ?? new CanvasSolidColorBrush(ds, ArcForeground);

			// ----- 1. ArcBackground arc (unfilled track) -----

			var bgGeometry = CreateArcGeometry(center, radius, startDeg, sweepDeg);
			ds.DrawGeometry(bgGeometry, bgBrush, (float)StrokeThickness, strokeStyle);

			// ----- 2. ArcForeground arc (filled progress) -----
			if (Value > 0)
			{
				double progress = Math.Clamp(Value, 0, 100) / 100.0;
				double progressSweepDeg = sweepDeg * progress;

				var fgGeometry = CreateArcGeometry(center, radius, startDeg, progressSweepDeg);
				ds.DrawGeometry(fgGeometry, fgBrush, (float)StrokeThickness, strokeStyle);
			}
		}

		/// <summary>
		/// Создает геометрию дуги для отрисовки.
		/// </summary>
		/// <param name="center">Центр дуги.</param>
		/// <param name="radius">Радиус дуги.</param>
		/// <param name="startDeg">Начальный угол в градусах.</param>
		/// <param name="sweepDeg">Угол развертки в градусах.</param>
		/// <returns>Геометрия дуги.</returns>
		private CanvasGeometry CreateArcGeometry(
			Point center,
			float radius,
			double startDeg,
			double sweepDeg)
		{
			float startRad = (float)DegToRad(startDeg);
			float endRad = (float)DegToRad(startDeg + sweepDeg);

			// Start and end points
			var startPt = new Vector2(
				(float)(center.X + radius * Math.Cos(startRad)),
				(float)(center.Y + radius * Math.Sin(startRad)));

			var endPt = new Vector2(
				(float)(center.X + radius * Math.Cos(endRad)),
				(float)(center.Y + radius * Math.Sin(endRad)));

			using var builder = new CanvasPathBuilder(_canvas.Device);
			builder.BeginFigure(startPt);
			var sweepDir = IsClockwise
				? CanvasSweepDirection.Clockwise
				: CanvasSweepDirection.CounterClockwise;

			// Win2D arc conditions
			bool isLargeArc = sweepDeg > 180.0;

			builder.AddArc(
				endPt,
				radius, radius,           // x / y radii (same for circle)
				0,                        // rotation
				sweepDir,
				isLargeArc ? CanvasArcSize.Large : CanvasArcSize.Small
			);

			builder.EndFigure(CanvasFigureLoop.Open);
			return CanvasGeometry.CreatePath(builder);
		}
 
		/// <summary>
		/// Преобразует угол из градусов в радианы.
		/// </summary>
		/// <param name="deg">Угол в градусах.</param>
		/// <returns>Угол в радианах.</returns>
		private static float DegToRad(float deg) => deg * (float)Math.PI / 180.0f;
 
		/// <summary>
		/// Преобразует угол из градусов в радианы.
		/// </summary>
		/// <param name="deg">Угол в градусах.</param>
		/// <returns>Угол в радианах.</returns>
		private static double DegToRad(double deg) => deg * Math.PI / 180.0;

		/// <summary>
		/// Вызывается для упорядочивания дочерних элементов и определения размера элемента управления.
		/// </summary>
		/// <param name="finalSize">Финальный размер области, выделенной родительским элементом для дочернего элемента.</param>
		/// <returns>Фактический размер элемента управления.</returns>
		protected override Size ArrangeOverride(Size finalSize)
		{
			_canvas.Arrange(new Rect(0, 0, finalSize.Width, finalSize.Height));
			return finalSize;
		}
	}
}