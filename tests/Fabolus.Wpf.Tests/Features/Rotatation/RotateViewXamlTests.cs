using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CommunityToolkit.Mvvm.Messaging;
using Fabolus.Core.Features.Orientation;
using Fabolus.Wpf.Common;
using Fabolus.Wpf.Features.Rotatation;
using Moq;
using Xunit;

namespace Fabolus.Wpf.Tests.Features.Rotatation;

/// <summary>
/// Loads the rotation panel for real, with suggestions in it.
/// </summary>
/// <remarks>
/// The table of suggestions is built from a template, an item style and a list with its own
/// control template, none of which is parsed until there is a row to show. A missing resource key
/// in any of them would otherwise surface the first time someone pressed Suggest.
/// </remarks>
public class RotateViewXamlTests
{
    private static readonly IGeometryEngine Engine = global::GeometryEngine.BspGeometryEngine.Create();

    [Fact]
    public void ThePanelLoads_AndShowsARowForEachOrientation() => XamlHost.Run(() =>
    {
        var vm = new RotateViewModel(new StrongReferenceMessenger(), Mock.Of<IAlertDialog>(), Engine);
        var view = new RotateView { DataContext = vm };
        Lay(view);

        Assert.Empty(Descendants<ListBoxItem>(view));

        vm.Suggestions.Add(OrientationChoice.Current(Scored(Vector3.UnitZ, islands: 1, block: 163_400)));
        vm.Suggestions.Add(OrientationChoice.Suggested(1, Scored(Vector3.UnitX, islands: 0, block: 202_700)));
        vm.Suggestions.Add(OrientationChoice.Suggested(2, Scored(Vector3.UnitY, islands: 0, block: 225_200)));
        vm.HasSuggestions = true;
        Lay(view);

        var rows = Descendants<ListBoxItem>(view).ToList();
        Assert.Equal(3, rows.Count);

        // Each row has made it all the way to text on screen, the block in cubic centimetres.
        var figures = rows.Select(row => Descendants<TextBlock>(row).Select(text => text.Text).ToList()).ToList();
        Assert.Equal("Now", figures[0][0]);
        Assert.Contains("163", figures[0]);
        Assert.Equal("1", figures[1][0]);
        Assert.Contains("203", figures[1]);
    });

    [Fact]
    public void TheTableAndItsButtons_AreWiredToTheViewModel() => XamlHost.Run(() =>
    {
        // A binding to a name that does not exist fails without a sound, so each one the
        // suggestions rely on is followed from the control back to the view model.
        var vm = new RotateViewModel(new StrongReferenceMessenger(), Mock.Of<IAlertDialog>(), Engine);
        var view = new RotateView { DataContext = vm };

        var now = OrientationChoice.Current(Scored(Vector3.UnitZ, islands: 1, block: 163_400));
        var first = OrientationChoice.Suggested(1, Scored(Vector3.UnitX, islands: 0, block: 202_700));
        vm.Suggestions.Add(now);
        vm.Suggestions.Add(first);
        vm.HasSuggestions = true;
        Lay(view);

        var buttons = Descendants<Button>(view).ToDictionary(button => (string)button.Content);
        Assert.Same(vm.SuggestOrientationsCommand, buttons["Suggest orientation"].Command);
        Assert.Same(vm.ApplySuggestionCommand, buttons["Apply"].Command);
        Assert.Same(vm.ClearRotationsCommand, buttons["Reset"].Command);

        // Nothing is selected yet, so there is nothing to apply.
        Assert.False(buttons["Apply"].IsEnabled);

        // The table is shown by the flag, not merely present in the tree.
        var list = Descendants<ListBox>(view).Single();
        var table = (FrameworkElement)VisualTreeHelper.GetParent(list);
        Assert.Equal(Visibility.Visible, table.Visibility);

        // Choosing a row in the list reaches the view model, and the other way about.
        list.SelectedItem = first;
        Assert.Same(first, vm.SelectedSuggestion);
        Assert.True(buttons["Apply"].IsEnabled);

        // The selected row is filled with the soft accent, which is pale in the dark theme too.
        // Its text has to change with it: left at the theme's text colour it was white on
        // near-white there, and the row being previewed was the one row that could not be read.
        var selected = Descendants<ListBoxItem>(view).Single(row => row.IsSelected);
        Assert.All(
            Descendants<TextBlock>(selected),
            text => Assert.Same(view.FindResource("Brush.Accent.Pressed"), text.Foreground));

        vm.SelectedSuggestion = now;
        Assert.Same(now, list.SelectedItem);
        Assert.False(buttons["Apply"].IsEnabled);

        vm.HasSuggestions = false;
        Assert.Equal(Visibility.Collapsed, table.Visibility);
    });

    private static OrientationCandidate Scored(Vector3 up, int islands, double block) =>
        new(up, new OrientationScore(
            Islands: islands,
            DeepestIsland: islands > 0 ? 1.2 : 0,
            CriticalOverhangArea: 2280,
            WarningOverhangArea: 1320,
            OverhangSeverity: 2930,
            AirPockets: 1,
            Height: 100,
            FootprintArea: block / 100));

    // The rail is 252 wide in the main window; the height is whatever the content asks for.
    private static void Lay(FrameworkElement view)
    {
        view.Measure(new Size(252, double.PositiveInfinity));
        view.Arrange(new Rect(view.DesiredSize));
        view.UpdateLayout();
    }

    private static IEnumerable<T> Descendants<T>(DependencyObject root) where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is T match)
            {
                yield return match;
            }

            foreach (var descendant in Descendants<T>(child))
            {
                yield return descendant;
            }
        }
    }
}
