using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;

namespace SteamCGUI.Controls;

public static class Hint
{
    public static readonly DependencyProperty TextProperty =
        DependencyProperty.RegisterAttached("Text", typeof(string), typeof(Hint), new PropertyMetadata("", OnTextChanged));

    private static readonly DependencyProperty AdornerProperty =
        DependencyProperty.RegisterAttached("Adorner", typeof(HintAdorner), typeof(Hint));

    public static string GetText(DependencyObject element) => (string)element.GetValue(TextProperty);

    public static void SetText(DependencyObject element, string value) => element.SetValue(TextProperty, value);

    private static void OnTextChanged(DependencyObject element, DependencyPropertyChangedEventArgs e)
    {
        var control = (Control)element;
        control.Loaded -= Control_Changed;
        control.Loaded += Control_Changed;
        switch (control)
        {
            case TextBox box:
                box.TextChanged -= Control_Changed;
                box.TextChanged += Control_Changed;
                break;
            case PasswordBox box:
                box.PasswordChanged -= Control_Changed;
                box.PasswordChanged += Control_Changed;
                break;
        }

        Update(control);
    }

    private static void Control_Changed(object sender, RoutedEventArgs e) => Update((Control)sender);

    private static void Update(Control control)
    {
        if (!control.IsLoaded)
        {
            return;
        }

        if (control.GetValue(AdornerProperty) is not HintAdorner adorner || !ReferenceEquals(VisualTreeHelper.GetParent(adorner), AdornerLayer.GetAdornerLayer(control)))
        {
            if (AdornerLayer.GetAdornerLayer(control) is not { } layer)
            {
                return;
            }

            adorner = new HintAdorner(control);
            layer.Add(adorner);
            control.SetValue(AdornerProperty, adorner);
        }

        adorner.Update(GetText(control), control switch
        {
            TextBox box => box.Text.Length == 0,
            PasswordBox box => box.SecurePassword.Length == 0,
            _ => false
        });
    }

    private sealed class HintAdorner : Adorner
    {
        private readonly TextBlock _text;

        public HintAdorner(Control control) : base(control)
        {
            IsHitTestVisible = false;
            IsClipEnabled = true;
            _text = new TextBlock { TextTrimming = TextTrimming.CharacterEllipsis, FontSize = control.FontSize };
            _text.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorTertiaryBrush");
            AddVisualChild(_text);
            SetBinding(VisibilityProperty, new Binding(nameof(IsVisible)) { Source = control, Converter = new BooleanToVisibilityConverter() });
        }

        protected override int VisualChildrenCount => 1;

        public void Update(string text, bool shown)
        {
            _text.Text = text;
            _text.Visibility = shown ? Visibility.Visible : Visibility.Hidden;
        }

        protected override Visual GetVisualChild(int index) => _text;

        protected override Size MeasureOverride(Size constraint)
        {
            _text.Measure(new Size(Math.Max(0, AdornedElement.RenderSize.Width - 24), AdornedElement.RenderSize.Height));
            return AdornedElement.RenderSize;
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            var multiline = AdornedElement is TextBox { AcceptsReturn: true };
            var top = multiline ? 8 : Math.Max(0, (finalSize.Height - _text.DesiredSize.Height) / 2);
            _text.Arrange(new Rect(new Point(12, top), new Size(Math.Max(0, finalSize.Width - 24), _text.DesiredSize.Height)));
            return finalSize;
        }
    }
}
