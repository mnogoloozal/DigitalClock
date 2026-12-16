namespace DigitalClock;

public partial class MainPage : ContentPage
{
    private ClockPainter _painter;
    private IDispatcherTimer _timer;

    public MainPage()
    {
        InitializeComponent();

        _painter = new ClockPainter();
        ClockCanvas.Drawable = _painter;

        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += (s, e) => ClockCanvas.Invalidate();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _timer.Start();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _timer.Stop();
    }
}